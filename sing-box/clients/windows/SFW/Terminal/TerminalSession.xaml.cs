using System.Text.RegularExpressions;
using System.Threading.Channels;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SagerNet.Ghostty;
using SFW.Settings;
using Launcher = Windows.System.Launcher;

namespace SFW.Terminal;

public sealed partial class TerminalSession : UserControl, ITailscaleSSHHandler, ITerminalUiHandler, IDisposable
{
    private enum SessionPhase
    {
        Connecting,
        Running,
        Finished,
    }

    private readonly HashSet<string> _messages = [];
    private readonly DispatcherQueue _queue;
    private readonly CancellationTokenSource _shutdown = new();
    private readonly record struct Command(byte[]? Input, int Columns = 0, int Rows = 0, int Width = 0, int Height = 0);
    private readonly Channel<Command> _commands = Channel.CreateUnbounded<Command>(new UnboundedChannelOptions { SingleReader = true });
    private readonly Preferences _preferences;
    private SessionPhase _phase = SessionPhase.Connecting;
    private string _remoteTitle = "";
    private bool _disposed;

    internal SshTarget Target { get; }
    internal string Title { get; private set; }
    internal event Action? TitleChanged;
    internal event Action? CloseRequested;
    internal event Action<string, string>? Notification;

    internal TerminalSession(SshTarget target, Preferences preferences)
    {
        Target = target;
        Title = target.Title;
        _preferences = preferences;
        _queue = DispatcherQueue;
        InitializeComponent();

        Terminal.UiHandler = this;
        Terminal.Input += bytes =>
        {
            if (_phase == SessionPhase.Running) _commands.Writer.TryWrite(new Command(bytes));
        };
        Terminal.Resized += (columns, rows) =>
            _commands.Writer.TryWrite(new Command(null, columns, rows, Terminal.WidthPixels, Terminal.HeightPixels));
        Terminal.TitleChanged += ShowTitle;
        Terminal.Notification += (title, message) => Notification?.Invoke(title.Length > 0 ? $"{Target.Name} · {title}" : Target.Name, message);
        Terminal.LinkRequested += async link => await Launcher.LaunchUriAsync(link);
        Terminal.ActualThemeChanged += OnThemeChanged;
        Terminal.Loaded += Start;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Terminal.Loaded -= Start;
        Terminal.ActualThemeChanged -= OnThemeChanged;
        _ = EndSessionAsync();
        Terminal.Dispose();
        TitleChanged = null;
        CloseRequested = null;
        Notification = null;
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => CloseRequested?.Invoke();

    private void ShowTitle(string title)
    {
        _remoteTitle = title.Trim();
        UpdateTitle();
    }

    private void UpdateTitle()
    {
        var title = _phase != SessionPhase.Connecting && _remoteTitle.Length > 0 ? _remoteTitle : Target.Title;
        if (title == Title) return;
        Title = title;
        TitleChanged?.Invoke();
    }

    internal void FocusTerminal()
    {
        if (!_disposed && Terminal.IsLoaded) Terminal.Focus(FocusState.Programmatic);
    }

    internal void Zoom(int delta)
    {
        Terminal.FontSize = delta == 0
            ? TerminalAppearance.FontSize(_preferences, Terminal.ActualTheme == ElementTheme.Dark)
            : Math.Clamp(Terminal.FontSize + delta, TerminalAppearance.MinFontSize, TerminalAppearance.MaxFontSize);
    }

    private void OnThemeChanged(FrameworkElement sender, object args) => ApplyAppearance();

    internal void ApplyAppearance()
    {
        if (_disposed) return;
        TerminalAppearance.Apply(Terminal, _preferences);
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

    private async void Start(object sender, RoutedEventArgs args)
    {
        Terminal.Loaded -= Start;
        if (_disposed) return;
        ApplyAppearance();
        try
        {
            var options = new TailscaleSSHOptions(
                EndpointTag: Target.Endpoint,
                PeerAddress: Target.Peer.TailscaleIPs.FirstOrDefault(ip => !ip.Contains(':'))
                    ?? Target.Peer.TailscaleIPs.FirstOrDefault()
                    ?? Target.Peer.DNSName,
                Username: Target.Username,
                TerminalType: Target.TerminalType,
                Columns: Terminal.Columns,
                Rows: Terminal.Rows,
                WidthPixels: Terminal.WidthPixels,
                HeightPixels: Terminal.HeightPixels,
                HostKeys: Target.Peer.SSHHostKeys,
                ForwardAgent: false);
            var token = _shutdown.Token;
            await Task.Run(async () =>
            {
                using var client = Target.CreateClient();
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

    private async Task EndSessionAsync()
    {
        if (!_commands.Writer.TryComplete()) return;
        await _shutdown.CancelAsync().ConfigureAwait(false);
        _shutdown.Dispose();
    }

    public void OnReady() => _queue.TryEnqueue(() =>
    {
        if (_disposed || _phase != SessionPhase.Connecting) return;
        _phase = SessionPhase.Running;
        ClearAuthBanner();
        UpdatePhaseUI();
        UpdateTitle();
    });

    public void OnOutput(byte[] data) => Terminal.Write(data);

    public async Task<bool> ConfirmUnsafePasteAsync(TerminalView view)
    {
        var confirmed = false;
        await DialogQueue.ShowAlertAsync(new AlertState(
            Title: "Paste into terminal?",
            Message: "The clipboard contains line breaks or control characters that can run commands immediately.",
            Actions:
            [
                new AlertAction("Paste", IsDefault: true, Perform: () => confirmed = true),
                new AlertAction("Cancel", AlertRole.Cancel),
            ]), XamlRoot);
        return confirmed;
    }

    public void ShowError(TerminalView view, Exception error) => _ = ErrorDialog.ShowAsync(XamlRoot, "Error", error);

    [GeneratedRegex(@"https?://[^\s<>""']+")]
    private static partial Regex LinkPattern();

    public void OnAuthBanner(string message) => _queue.TryEnqueue(() =>
    {
        message = message.Trim();
        if (_disposed || message.Length == 0 || !_messages.Add(message)) return;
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
            _queue.TryEnqueue(() => { if (!_disposed) CloseRequested?.Invoke(); });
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
        if (_disposed || _phase == SessionPhase.Finished) return;
        _phase = SessionPhase.Finished;
        _ = EndSessionAsync();
        StatusText.Text = message;
        UpdatePhaseUI();
    });
}
