using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using DispatcherQueue = Microsoft.UI.Dispatching.DispatcherQueue;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Services;
using SFW.Settings;
using Windows.Graphics;
using Windows.System;
using Windows.UI.Core;
using WinRT.Interop;

namespace SFW.Terminal;

public sealed partial class TerminalWindow : Window, ITailscaleSSHHandler
{
    private const double DefaultWidthDips = 960;
    private const double DefaultHeightDips = 640;
    private const double MinimumWidthDips = 480;
    private const double MinimumHeightDips = 320;

    private enum SessionPhase
    {
        Connecting,
        Running,
        Finished,
    }

    private readonly HashSet<string> _messages = [];
    private readonly DispatcherQueue _queue = DispatcherQueue.GetForCurrentThread();
    private readonly CancellationTokenSource _shutdown = new();
    private readonly record struct Command(byte[]? Input, int Columns = 0, int Rows = 0, int Width = 0, int Height = 0);
    private readonly Channel<Command> _commands = Channel.CreateUnbounded<Command>(new UnboundedChannelOptions { SingleReader = true });
    private readonly SshTarget _target;
    private readonly Preferences _preferences;
    private readonly Func<SshTarget, IEnumerable<SshTarget>> _quickTargets;
    private readonly Action<SshTarget> _open;
    private SessionPhase _phase = SessionPhase.Connecting;
    private string _remoteTitle = "";
    private bool _ready;
    private bool _closed;

    public event Action<string, string>? Notification;

    internal TerminalWindow(SshTarget target, Preferences preferences, ElementTheme theme,
        Func<SshTarget, IEnumerable<SshTarget>> quickTargets, Action<SshTarget> open)
    {
        _target = target;
        _preferences = preferences;
        _quickTargets = quickTargets;
        _open = open;
        InitializeComponent();

        AppTheme.SetTitleBar(this, WindowTitleBar);
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "icon.ico"));
        var scale = DpiScale();
        AppWindow.Resize(new SizeInt32((int)Math.Round(DefaultWidthDips * scale), (int)Math.Round(DefaultHeightDips * scale)));
        WindowPlacement.SetMinimumSize(this, MinimumWidthDips, MinimumHeightDips);

        UpdateTitle();
        ApplyAppearance(theme);
        Root.Loaded += (_, _) => AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Root.ActualTheme);
        Root.ActualThemeChanged += (_, _) =>
        {
            if (_closed) return;
            AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Root.ActualTheme);
            TerminalAppearance.Apply(Terminal, _preferences);
            UpdateOverlayTheme();
        };
        Terminal.Input += bytes =>
        {
            if (_ready) _commands.Writer.TryWrite(new Command(bytes));
        };
        Terminal.Resized += (columns, rows) =>
        {
            if (!_shutdown.IsCancellationRequested)
                _commands.Writer.TryWrite(new Command(null, columns, rows, Terminal.WidthPixels, Terminal.HeightPixels));
        };
        Terminal.TitleChanged += ShowTitle;
        Terminal.Notification += (title, message) => Notification?.Invoke(title.Length > 0 ? $"{_target.Name} · {title}" : _target.Name, message);
        Terminal.LinkRequested += async link => await Launcher.LaunchUriAsync(link);
        Terminal.Loaded += Start;
        Closed += (_, _) =>
        {
            _closed = true;
            EndSession();
            Terminal.Dispose();
        };
    }

    private double DpiScale()
    {
        var hwnd = WindowNative.GetWindowHandle(this);
        var dpi = hwnd == 0 ? 0u : GetDpiForWindow(hwnd);
        return dpi > 0 ? dpi / 96.0 : 1.0;
    }

    [LibraryImport("user32.dll")]
    private static partial uint GetDpiForWindow(nint hwnd);

    private void OnNewWindowClick(object sender, RoutedEventArgs e)
    {
        var peers = _quickTargets(_target).ToArray();
        if (peers.Length == 0)
        {
            _open(_target);
            return;
        }
        var menu = new MenuFlyout();
        var duplicate = new MenuFlyoutItem
        {
            Text = _target.Name,
            Icon = AppIcons.Create(AppIcons.Copy),
            KeyboardAcceleratorTextOverride = "Ctrl+Shift+N",
        };
        duplicate.Click += (_, _) => _open(_target);
        menu.Items.Add(duplicate);
        menu.Items.Add(new MenuFlyoutSeparator());
        foreach (var peer in peers)
        {
            var item = new MenuFlyoutItem
            {
                Text = peer.Name,
                Icon = AppIcons.Create(AppIcons.WindowConsole),
            };
            item.Click += (_, _) => _open(peer);
            menu.Items.Add(item);
        }
        menu.ShowAt(NewWindowButton);
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();

    private void ShowTitle(string title)
    {
        _remoteTitle = title.Trim();
        UpdateTitle();
    }

    private void UpdateTitle()
    {
        bool hasRemote = _phase != SessionPhase.Connecting && _remoteTitle.Length > 0;
        Title = WindowTitleBar.Title = hasRemote ? _remoteTitle : _target.Name;
    }

    internal void ApplyAppearance(ElementTheme theme)
    {
        if (_closed) return;
        Root.RequestedTheme = theme;
        AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Root.ActualTheme);
        TerminalAppearance.Apply(Terminal, _preferences);
        UpdateOverlayTheme();
    }

    private void UpdateOverlayTheme()
    {
        var active = Terminal.ActualTheme == ElementTheme.Dark ? Terminal.DarkTheme : Terminal.LightTheme;
        Stage.Background = new SolidColorBrush(active.Background);
        var overlayTheme = active.IsDark ? ElementTheme.Dark : ElementTheme.Light;
        ConnectingOverlay.RequestedTheme = overlayTheme;
        FinishedOverlay.RequestedTheme = overlayTheme;
    }

    private void UpdatePhaseUI()
    {
        bool hasAuth = AuthText.Inlines.Count > 0;
        ConnectingOverlay.Visibility = _phase == SessionPhase.Connecting ? Visibility.Visible : Visibility.Collapsed;
        ConnectingRing.IsActive = _phase == SessionPhase.Connecting;
        FinishedOverlay.Visibility = _phase == SessionPhase.Finished ? Visibility.Visible : Visibility.Collapsed;
        AuthCard.Visibility = hasAuth && _phase != SessionPhase.Running ? Visibility.Visible : Visibility.Collapsed;

        if (!hasAuth) return;
        if (_phase == SessionPhase.Connecting)
            AttachAuthCard(ConnectingOverlay, ConnectingOverlay.Children.Count);
        else if (_phase == SessionPhase.Finished)
            AttachAuthCard(FinishedOverlay, 0);
    }

    private void AttachAuthCard(Panel target, int index)
    {
        if (ReferenceEquals(AuthCard.Parent, target)) return;
        if (AuthCard.Parent is Panel current) current.Children.Remove(AuthCard);
        target.Children.Insert(Math.Clamp(index, 0, target.Children.Count), AuthCard);
    }

    private void ClearAuthBanner()
    {
        _messages.Clear();
        AuthText.Inlines.Clear();
    }

    private void OnRootPreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        static bool Held(VirtualKey key) => (InputKeyboardSource.GetKeyStateForCurrentThread(key) & CoreVirtualKeyStates.Down) != 0;
        if (!Held(VirtualKey.Control) || Held(VirtualKey.Menu)) return;
        switch (e.Key)
        {
            case VirtualKey.N when Held(VirtualKey.Shift): _open(_target); break;
            case VirtualKey.W when Held(VirtualKey.Shift): Close(); break;
            case VirtualKey.Add or (VirtualKey)0xBB:
                Terminal.FontSize = Math.Min(TerminalAppearance.MaxFontSize, Terminal.FontSize + 1);
                break;
            case VirtualKey.Subtract or (VirtualKey)0xBD:
                Terminal.FontSize = Math.Max(TerminalAppearance.MinFontSize, Terminal.FontSize - 1);
                break;
            case VirtualKey.Number0 or VirtualKey.NumberPad0:
                Terminal.FontSize = TerminalAppearance.FontSize(_preferences, Terminal.ActualTheme == ElementTheme.Dark);
                break;
            default: return;
        }
        e.Handled = true;
    }

    private async void Start(object sender, RoutedEventArgs args)
    {
        Terminal.Loaded -= Start;
        TerminalAppearance.Apply(Terminal, _preferences);
        UpdateOverlayTheme();
        Terminal.Focus(FocusState.Programmatic);
        try
        {
            using var options = Libbox.NewTailscaleSSHOptions();
            options.EndpointTag = _target.Endpoint;
            options.PeerAddress = _target.Peer.TailscaleIPs.FirstOrDefault(ip => !ip.Contains(':'))
                ?? _target.Peer.TailscaleIPs.FirstOrDefault()
                ?? _target.Peer.DNSName;
            options.HostKeys = _target.Peer.SSHHostKeys;
            options.Username = _target.Username;
            options.TerminalType = _target.TerminalType;
            options.Columns = Terminal.Columns;
            options.Rows = Terminal.Rows;
            options.WidthPixels = Terminal.WidthPixels;
            options.HeightPixels = Terminal.HeightPixels;
            var token = _shutdown.Token;
            await Task.Run(async () =>
            {
                using var client = _target.CreateClient();
                using var cancellation = token.Register(client.Disconnect);
                using var session = client.StartTailscaleSSHSession(options, this)!;
                try
                {
                    await foreach (var command in _commands.Reader.ReadAllAsync(token))
                    {
                        if (command.Input != null) session.SendInput(command.Input);
                        else session.SendResize(command.Columns, command.Rows, command.Width, command.Height);
                    }
                }
                finally { session.Close(); }
            }, token);
        }
        catch (OperationCanceledException) when (_shutdown.IsCancellationRequested) { }
        catch (Exception error)
        {
            if (!_shutdown.IsCancellationRequested) OnError(error.Message);
        }
    }

    private void EndSession()
    {
        _ready = false;
        _commands.Writer.TryComplete();
        _ = _shutdown.CancelAsync();
    }

    public void OnReady() => _queue.TryEnqueue(() =>
    {
        if (_closed || _phase != SessionPhase.Connecting) return;
        _phase = SessionPhase.Running;
        _ready = true;
        ClearAuthBanner();
        UpdatePhaseUI();
        UpdateTitle();
        Terminal.Focus(FocusState.Programmatic);
    });

    public void OnOutput(byte[] data) => _queue.TryEnqueue(() =>
    {
        if (!_closed && _phase != SessionPhase.Finished) Terminal.Write(data);
    });

    [GeneratedRegex(@"https?://[^\s<>""']+")]
    private static partial Regex LinkPattern();

    public void OnAuthBanner(string message) => _queue.TryEnqueue(() =>
    {
        message = message.Trim();
        if (_closed || message.Length == 0 || !_messages.Add(message)) return;
        if (AuthText.Inlines.Count > 0)
        {
            AuthText.Inlines.Add(new LineBreak());
            AuthText.Inlines.Add(new LineBreak());
        }
        int offset = 0;
        foreach (Match match in LinkPattern().Matches(message))
        {
            string text = match.Value.TrimEnd('.', ',', ')', ';', ':', ']', '>');
            if (!Uri.TryCreate(text, UriKind.Absolute, out var link)) continue;
            if (match.Index > offset) AuthText.Inlines.Add(new Run { Text = message[offset..match.Index] });
            AuthText.Inlines.Add(new Hyperlink { NavigateUri = link, Inlines = { new Run { Text = text } } });
            offset = match.Index + text.Length;
        }
        if (offset < message.Length) AuthText.Inlines.Add(new Run { Text = message[offset..] });
        UpdatePhaseUI();
    });

    public void OnExit(int exitCode, string signal, string errorMessage)
    {
        if (exitCode == 0 && signal.Length == 0 && errorMessage.Length == 0)
        {
            _queue.TryEnqueue(() => { if (!_closed) Close(); });
            return;
        }
        string message = errorMessage.Length > 0
            ? errorMessage
            : signal.Length > 0
                ? exitCode != 0 ? $"Session ended (exit {exitCode}, signal {signal})." : $"Session ended (signal {signal})."
                : $"Session ended (exit {exitCode}).";
        Finish(message);
    }

    public void OnError(string message) =>
        Finish(string.IsNullOrWhiteSpace(message) ? "Connection failed." : $"Connection failed: {message.Trim()}");

    private void Finish(string message) => _queue.TryEnqueue(() =>
    {
        if (_closed || _phase == SessionPhase.Finished) return;
        _phase = SessionPhase.Finished;
        EndSession();
        StatusText.Text = message;
        UpdatePhaseUI();
    });
}
