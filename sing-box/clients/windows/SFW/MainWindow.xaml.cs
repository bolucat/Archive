using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Activity;
using SFW.Dashboard;
using SFW.Profiles;
using SFW.Services;
using SFW.Settings;
using SFW.Terminal;
using SFW.Tools;
using SFW.Tray;
using SFW.Updates;
using System.ComponentModel;

namespace SFW;

public sealed record PageBreadcrumb(string Title, string StatusText = "", Brush? StatusBrush = null) : INotifyPropertyChanged
{
    private const double OverflowButtonAndChevronWidth = 72;

    public double MaxWidth { get; private set; } = double.PositiveInfinity;
    public bool HasStatus => StatusText.Length > 0;
    public bool ShowStatusText => HasStatus && MaxWidth >= 180;
    public TextLineBounds TitleBounds => HasStatus ? TextLineBounds.Tight : TextLineBounds.Full;
    public override string ToString() => Title;

    public event PropertyChangedEventHandler? PropertyChanged;

    internal void Resize(double availableWidth)
    {
        MaxWidth = Math.Max(0, availableWidth - OverflowButtonAndChevronWidth);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MaxWidth)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowStatusText)));
    }
}

public sealed partial class MainWindow : Window
{
    private readonly Preferences _preferences = new();
    private readonly ProfileStore _profiles;
    private readonly RuntimeController _runtime;
    private readonly DashboardPage _dashboard;
    private readonly ProfileController _profileController;
    private readonly ToolsPage _tools;
    private readonly GroupsPage _groups;
    private readonly ConnectionsPage _connections;
    private readonly LogsPage _logs;
    private readonly SettingsPage _settings;
    private readonly TrayIcon _tray;
    private readonly WindowPlacement _placement;
    private readonly HashSet<TerminalWindow> _terminals = [];
    private readonly Queue<string> _imports = [];
    private readonly List<Action> _pendingUntilLoaded = [];
    private PageBreadcrumb? _statusBreadcrumb;
    private bool _importing;
    private bool _isLoaded;
    private bool _quitting;
    private int _deprecationGeneration;
    private bool KeepInBackground => _tray.IsVisible && _preferences.Read("tray_in_background", "true") == "true";

    public MainWindow()
    {
        InitializeComponent();
        Title = "sing-box";
        AppTheme.SetTitleBar(this, AppTitle);
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "icon.ico"));
        _placement = new WindowPlacement(this, _preferences);
        Root.ActualThemeChanged += (_, _) => UpdateCaptionButtonColors();
        ApplyTheme();
        _profiles = new ProfileStore(_preferences);
        _runtime = new RuntimeController(_profiles, _preferences);
        _profileController = new ProfileController(_profiles, this);
        _tools = new ToolsPage(this, _preferences, _runtime);
        _dashboard = new DashboardPage(_runtime, _profiles, _preferences, _profileController);
        _groups = new GroupsPage(_runtime);
        _connections = new ConnectionsPage(_runtime, _preferences);
        _connections.NavigationChanged += () => { if (Navigation.SelectedItem as NavigationViewItem == Connections) UpdateHeader(); };
        _logs = new LogsPage(this, _runtime);
        var updates = new UpdateSection(_preferences, _runtime, Root, Quit, RunWhenLoaded, PresentAsync);
        _settings = new SettingsPage(_preferences, _runtime, updates);
        _settings.NavigationChanged += () => { if (Navigation.SelectedItem as NavigationViewItem == SettingsItem) UpdateHeader(); };
        _settings.ThemeChanged += ApplyTheme;
        _settings.ServersChanged += UpdateServers;
        _settings.DeprecationPreferenceChanged += () => ShowDeprecations(_runtime.Client);
        _runtime.ServerChanged += () =>
        {
            UpdateServers();
            _tools.SetClient(_runtime.Client, _runtime.Remote == null);
            UpdateContent();
        };
        _settings.Error += ShowError;
        _tray = new TrayIcon(this, _runtime, _profiles, _preferences, () => Open(null), () => ToggleLocal(ShowTrayError), SelectServer, Quit, () => Root.RequestedTheme);
        _tray.SetEnabled(_preferences.Read("tray_enabled", "true") == "true");
        _settings.TrayVisibilityChanged += _tray.SetEnabled;
        _profiles.Changed += UpdateServiceAction;
        _profileController.EditorClosed += QuitIfUnattended;
        _runtime.Changed += UpdateNavigation;
        _runtime.StatusUpdated += UpdateUptime;
        _runtime.GroupsUpdated += UpdateNavigation;
        _runtime.Error += ShowError;
        _runtime.Notification += _tray.Notify;
        _runtime.NotificationCancelled += _tray.CancelNotification;
        _tray.NotificationOpened += OpenNotification;
        _runtime.ClientChanged += client => _tools.SetClient(client, _runtime.Remote == null);
        _runtime.ClientChanged += ShowDeprecations;
        _tools.NavigationChanged += () => { if (Navigation.SelectedItem as NavigationViewItem == ToolsItem) UpdateHeader(); };
        _tools.SshRequested += OpenTerminalOptions;
        _tools.QuickConnectRequested += QuickConnectTerminal;
        _settings.TerminalAppearanceChanged += RefreshTerminals;
        _tools.BadgeChanged += count => ToolsItem.InfoBadge = count > 0 ? new InfoBadge { Value = count } : null;
        Navigation.SelectionChanged += Navigate;
        Navigation.SelectedItem = Home;
        UpdateServers();
        UpdateNavigation();
        Root.Loaded += async (_, _) =>
        {
            _isLoaded = true;
            UpdateCaptionButtonColors();
            var pending = _pendingUntilLoaded.ToArray();
            _pendingUntilLoaded.Clear();
            foreach (var action in pending) action();
            await ProcessImportsAsync();
        };
        AppWindow.Closing += (_, e) =>
        {
            if (!_quitting && (KeepInBackground || _terminals.Count > 0 || _profileController.HasEditors))
            {
                e.Cancel = true;
                AppWindow.Hide();
                return;
            }
            if (_profileController.HasEditors)
            {
                e.Cancel = true;
                DispatcherQueue.TryEnqueue(Quit);
            }
        };
        var exitRequest = new EventWaitHandle(false, EventResetMode.AutoReset, $@"Local\SagerNet.SFW.Quit.{Environment.ProcessId}");
        var exitWait = ThreadPool.RegisterWaitForSingleObject(exitRequest, (_, _) => DispatcherQueue.TryEnqueue(Quit),
            null, Timeout.Infinite, false);
        Closed += (_, _) =>
        {
            _quitting = true;
            _pendingUntilLoaded.Clear();
            exitWait.Unregister(null);
            exitRequest.Dispose();
            _placement.Dispose();
            foreach (var terminal in _terminals.ToArray()) terminal.Close();
            _tray.Dispose();
            _runtime.Dispose();
            _tools.Dispose();
            _profiles.Dispose();
            updates.Dispose();
            _settings.FlushPendingChanges();
            _preferences.Dispose();
        };
        _tools.SetClient(null, _runtime.Remote == null);
        _runtime.Reconnect();
        DispatcherQueue.TryEnqueue(() =>
        {
            if (!_quitting) _ = updates.StartupAsync();
        });
    }

    private void UpdateCaptionButtonColors() =>
        AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Root.ActualTheme);

    private void ApplyTheme()
    {
        Root.RequestedTheme = _preferences.Read("theme") switch
        {
            "light" => ElementTheme.Light,
            "dark" => ElementTheme.Dark,
            _ => ElementTheme.Default,
        };
        UpdateCaptionButtonColors();
        RefreshTerminals();
    }

    private void QuitIfUnattended()
    {
        if (!_quitting && _terminals.Count == 0 && !_profileController.HasEditors && !AppWindow.IsVisible && !KeepInBackground) Quit();
    }

    private async void Quit()
    {
        if (_quitting) return;
        _quitting = true;
        if (!await _profileController.CloseEditorsAsync())
        {
            _quitting = false;
            if (EventWaitHandle.TryOpenExisting($@"Local\SagerNet.SFW.CancelQuit.{Environment.ProcessId}", out var cancelled))
            {
                using (cancelled) cancelled.Set();
            }
            return;
        }
        Close();
    }

    internal void HandleActivation(LaunchRequest request)
    {
        if (request.Login && request.Profile == null && request.Files is not { Length: > 0 } && KeepInBackground) return;
        if (_runtime.Remote != null && (request.Profile != null || request.Files is { Length: > 0 })) _runtime.Select(null);
        Open(request.Profile);
        if (request.Files is { Length: > 0 } paths)
        {
            Navigation.SelectedItem = ToolsItem;
            _tools.SendFiles(paths);
        }
    }

    private void Open(string? path)
    {
        if (!AppWindow.IsVisible) AppWindow.Show();
        if (AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized } presenter)
            presenter.Restore();
        Activate();
        _placement.OnShown();
        if (path == null) return;
        _imports.Enqueue(path);
        _ = ProcessImportsAsync();
    }

    private async void OpenNotification(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            if (uri.Scheme is "https" or "http")
            {
                try { await Windows.System.Launcher.LaunchUriAsync(uri); }
                catch (Exception error) { ShowError(error.Message); }
                return;
            }
            if (uri.Scheme == "sing-box" && uri.Host == "taildrop" && uri.Query.Length > 1)
            {
                var endpoint = new Windows.Foundation.WwwFormUrlDecoder(uri.Query[1..]).FirstOrDefault(p => p.Name == "endpoint")?.Value;
                if (!string.IsNullOrEmpty(endpoint))
                {
                    Open(null);
                    if (_runtime.Remote != null) _runtime.Select(null);
                    Navigation.SelectedItem = ToolsItem;
                    _tools.OpenTaildrop(endpoint);
                    return;
                }
            }
        }
        Open(null);
    }

    private async Task ProcessImportsAsync()
    {
        if (!Root.IsLoaded || _importing) return;
        _importing = true;
        try
        {
            while (_imports.TryDequeue(out var path))
            {
                if (_runtime.Remote != null) _runtime.Select(null);
                Navigation.SelectedItem = Home;
                await _profileController.ImportAsync(path);
            }
        }
        finally { _importing = false; }
    }

    internal void RunWhenLoaded(Action action)
    {
        if (_quitting) return;
        if (_isLoaded && Root.XamlRoot is not null)
        {
            action();
            return;
        }
        _pendingUntilLoaded.Add(action);
    }

    private Task PresentAsync(Func<Task> show)
    {
        var shown = new TaskCompletionSource();
        Open(null);
        RunWhenLoaded(async () =>
        {
            try
            {
                await show();
                shown.SetResult();
            }
            catch (Exception error) { shown.SetException(error); }
        });
        return shown.Task;
    }

    private async void ShowDeprecations(CommandClient? client)
    {
        var generation = ++_deprecationGeneration;
        if (client == null || _preferences.Read("disable-deprecated-warnings") == "true") return;
        DeprecatedNote[] notes;
        try { notes = await Task.Run(client.GetDeprecatedNotes); }
        catch (Exception) { return; }
        if (_quitting || generation != _deprecationGeneration || client != _runtime.Client ||
            _preferences.Read("disable-deprecated-warnings") == "true" || notes.Length == 0 || !AppWindow.IsVisible)
            return;
        RunWhenLoaded(() => _ = ShowDeprecationChainAsync(generation, client, notes));
    }

    private async Task ShowDeprecationChainAsync(int generation, CommandClient client, DeprecatedNote[] notes)
    {
        foreach (var note in notes)
        {
            if (_quitting || generation != _deprecationGeneration || client != _runtime.Client ||
                _preferences.Read("disable-deprecated-warnings") == "true") return;
            List<AlertAction> actions = [];
            if (Uri.TryCreate(note.MigrationLink, UriKind.Absolute, out var link) && link.Scheme is "http" or "https")
            {
                actions.Add(new AlertAction("Documentation", IsDefault: true, Perform: () => _ = Windows.System.Launcher.LaunchUriAsync(link)));
                actions.Add(new AlertAction("OK", AlertRole.Cancel));
            }
            else
            {
                actions.Add(new AlertAction("OK", AlertRole.Cancel, IsDefault: true));
            }
            await DialogQueue.ShowAlertAsync(new AlertState("Deprecated warning", note.Message, actions), Root.XamlRoot);
        }
    }

    private void ShowError(string error)
    {
        RunWhenLoaded(() => _ = ErrorDialog.ShowAsync(Root.XamlRoot, "Error", error));
    }

    private void ShowTrayError(string error)
    {
        if (_quitting) return;
        Open(null);
        ShowError(error);
    }

    private void Navigate(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item) return;
        if (item != Connections) _connections.GoBackTo(0);
        if (item != SettingsItem) _settings.GoBackTo(0);
        UpdateContent();
    }

    private void UpdateContent()
    {
        if (Navigation.SelectedItem is not NavigationViewItem item) return;
        PageHost.Content = item switch
        {
            _ when item == Home => _dashboard,
            _ when item == Logs => _logs,
            _ when item == Groups => _groups,
            _ when item == Connections => _connections,
            _ when item == ToolsItem => _tools,
            _ when item == SettingsItem => _settings,
            _ => _dashboard,
        };
        UpdateHeader();
        UpdateServiceAction();
    }

    private void UpdateHeader()
    {
        if (Navigation.SelectedItem is not NavigationViewItem item) return;
        var title = (string)item.Content;
        PageBreadcrumb[]? crumbs = null;
        FrameworkElement? actions = null;

        if (item == Home) actions = _dashboard.Actions;
        else if (item == Logs) actions = _logs.Actions;
        else if (item == Groups) actions = _groups.Actions;
        else if (item == Connections)
        {
            if (_connections.CanGoBack) crumbs = [new(title), .. _connections.Breadcrumbs.Select(label => new PageBreadcrumb(label))];
            actions = _connections.Actions;
        }
        else if (item == ToolsItem)
        {
            if (_tools.CanGoBack) crumbs = [new(title), .. _tools.Breadcrumbs];
            actions = _tools.Actions;
        }
        else if (item == SettingsItem)
        {
            if (_settings.CanGoBack) crumbs = [new(title), .. _settings.Breadcrumbs.Select(label => new PageBreadcrumb(label))];
            actions = _settings.Actions;
        }

        var canGoBack = crumbs != null;
        AppTitle.IsBackButtonVisible = canGoBack;
        AppTitle.IsBackButtonEnabled = canGoBack;
        PageTitleText.Text = crumbs?[^1].Title ?? title;
        PageTitleText.Visibility = canGoBack ? Visibility.Collapsed : Visibility.Visible;
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(PageHost, PageTitleText.Text);
        Breadcrumbs.Visibility = canGoBack ? Visibility.Visible : Visibility.Collapsed;
        _statusBreadcrumb = crumbs != null && crumbs[^1].HasStatus ? crumbs[^1] : null;
        _statusBreadcrumb?.Resize(Breadcrumbs.ActualWidth);
        Breadcrumbs.ItemsSource = crumbs;
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(Breadcrumbs, PageTitleText.Text);
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetItemStatus(Breadcrumbs, crumbs?[^1].StatusText ?? "");
        if (!ReferenceEquals(Actions.Content, actions)) Actions.Content = actions;
    }

    private void OnBreadcrumbSizeChanged(object sender, SizeChangedEventArgs args) =>
        _statusBreadcrumb?.Resize(args.NewSize.Width);

    private void OnTitleBarBackRequested(TitleBar sender, object args) => GoBack();

    private void OnBreadcrumbClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
    {
        if (Navigation.SelectedItem is not NavigationViewItem item) return;
        if (item == Connections)
        {
            _connections.GoBackTo(args.Index);
        }
        else if (item == SettingsItem)
        {
            _settings.GoBackTo(args.Index);
        }
        else if (item == ToolsItem)
        {
            var steps = _tools.Breadcrumbs.Length - args.Index;
            while (steps-- > 0 && _tools.CanGoBack) _tools.GoBack();
        }
    }

    private void GoBack()
    {
        if (Navigation.SelectedItem is not NavigationViewItem item) return;
        if (item == Connections && _connections.CanGoBack)
        {
            _connections.GoBack();
        }
        else if (item == SettingsItem && _settings.CanGoBack)
        {
            _settings.GoBack();
        }
        else if (item == ToolsItem && _tools.CanGoBack)
        {
            _tools.GoBack();
        }
    }

    private void UpdateNavigation()
    {
        Groups.Visibility = _runtime.Running && _runtime.Groups.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        Connections.Visibility = _runtime.Running ? Visibility.Visible : Visibility.Collapsed;
        if (Navigation.SelectedItem is NavigationViewItem { Visibility: Visibility.Collapsed }) Navigation.SelectedItem = Home;
        ServerPicker.IsEnabled = !_runtime.Busy || _runtime.Remote != null;
        UpdateServiceAction();
    }

    private void ServiceActionClick(object sender, RoutedEventArgs args)
    {
        if (_runtime.Remote != null) _runtime.Select(null);
        else ToggleLocal();
    }

    private void UpdateServiceAction()
    {
        var remote = _runtime.Remote != null;
        var busy = !remote && _runtime.Busy;
        var action = remote ? "Disconnect" : _runtime.Running ? "Stop" : "Start";
        ServiceAction.Visibility = _runtime.NeedsServiceSetup ? Visibility.Collapsed : Visibility.Visible;
        ServiceAction.IsEnabled = remote || (!busy && (_runtime.Running || _profiles.Selected != null));
        ServiceSpinner.IsActive = busy;
        ServiceSpinner.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        ServiceGlyph.Visibility = busy ? Visibility.Collapsed : Visibility.Visible;
        ServiceGlyph.Glyph = remote ? AppIcons.Dismiss : _runtime.Running ? AppIcons.Stop : AppIcons.Play;
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(ServiceAction, action);
        ToolTipService.SetToolTip(ServiceAction, action);
        UpdateUptime();
    }

    private void UpdateUptime()
    {
        if (_runtime.Running && !_runtime.Busy && _runtime.StartedAt is { } start)
        {
            var elapsed = DateTimeOffset.Now - start;
            if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
            Uptime.Visibility = Visibility.Visible;
            Uptime.Text = $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
        }
        else Uptime.Visibility = Visibility.Collapsed;
    }

    private void SelectServer(RemoteServer? server)
    {
        if (_runtime.Remote?.Id == server?.Id) return;
        Navigation.SelectedItem = Home;
        _runtime.Select(server);
    }

    private void UpdateServers()
    {
        ServerLabel.Text = _runtime.Remote?.DisplayName ?? "This PC";
        ToolTipService.SetToolTip(ServerPicker, ServerLabel.Text);
        var menu = new MenuFlyout();
        void Add(RemoteServer? server)
        {
            var item = new RadioMenuFlyoutItem { Text = server?.DisplayName ?? "This PC", IsChecked = _runtime.Remote?.Id == server?.Id };
            item.Click += (_, _) => SelectServer(server);
            menu.Items.Add(item);
        }
        Add(null);
        foreach (var server in _preferences.Servers) Add(server);
        menu.Items.Add(new MenuFlyoutSeparator());
        var manage = new MenuFlyoutItem { Text = "Manage servers" };
        manage.Click += (_, _) =>
        {
            Navigation.SelectedItem = SettingsItem;
            _settings.ShowServers();
        };
        menu.Items.Add(manage);
        ServerPicker.Flyout = menu;
        ServerPicker.Visibility = _runtime.Remote != null || _preferences.Servers.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void ToggleLocal(Action<string>? onError = null)
    {
        if (_quitting || _runtime.Remote != null) return;
        var local = _runtime.Local;
        if (!local.Running && _profiles.Selected == null) return;
        await local.ApplyAsync(!local.Running, onError);
    }

    private void RefreshTerminals()
    {
        foreach (var terminal in _terminals) terminal.ApplyAppearance(Root.RequestedTheme);
    }

    private void QuickConnectTerminal(string endpointTag, TailscalePeer peer)
    {
        if (_runtime.Client == null) return;
        ShowTerminal(SshTarget.Load(_preferences, _runtime.Remote, endpointTag, peer));
    }

    internal async void OpenTerminalOptions(string endpointTag, TailscalePeer peer)
    {
        if (_runtime.Client is not { } client) return;
        try
        {
            var target = SshTarget.Load(_preferences, _runtime.Remote, endpointTag, peer);
            var selected = await target.PromptAsync(Root.XamlRoot, _preferences);
            if (selected != null && _runtime.Client == client) ShowTerminal(selected);
        }
        catch (Exception error) { ShowError(error.Message); }
    }

    private IEnumerable<SshTarget> QuickTargets(SshTarget current)
    {
        if (_runtime.Remote != current.Server) yield break;
        foreach (var endpoint in _tools.SshEndpoints)
        {
            foreach (var peer in endpoint.UserGroups.SelectMany(group => group.Peers))
            {
                if (!peer.Online || peer.SSHHostKeys.Length == 0 || peer.TailscaleIPs.Length == 0 ||
                    (endpoint.HasLocalPeer && peer.StableID == endpoint.LocalPeer.StableID) ||
                    (endpoint.EndpointTag == current.Endpoint && peer.StableID == current.Peer.StableID) ||
                    !SshTarget.Remembered(_preferences, peer)) continue;
                yield return SshTarget.Load(_preferences, current.Server, endpoint.EndpointTag, peer);
            }
        }
    }

    private void ShowTerminal(SshTarget target)
    {
        try
        {
            var window = new TerminalWindow(target, _preferences, Root.RequestedTheme, QuickTargets, ShowTerminal);
            window.Notification += _tray.Notify;
            _terminals.Add(window);
            window.Closed += (_, _) =>
            {
                _terminals.Remove(window);
                QuitIfUnattended();
            };
            window.Activate();
        }
        catch (Exception error) { ShowError(error.Message); }
    }
}
