using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using SagerNet;
using SFW.Services;
using SFW.Settings;
using SFW.Terminal;
using Windows.System;

namespace SFW.Tools;

internal sealed partial class ToolsPage : UserControl, IDisposable
{
    private readonly Window _window;
    private readonly Preferences _preferences;
    private readonly RuntimeController _runtime;
    private readonly ContentPresenter _host = new()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch,
        VerticalContentAlignment = VerticalAlignment.Stretch,
    };
    private readonly ScrollViewer _rootView;
    private readonly List<ToolSubView> _stack = [];
    private ContentDialog? _sessionDialog;

    private readonly TaildropPicker _taildrop;
    private readonly StackPanel _endpointsSection;
    private readonly TextBlock _endpointsHeading;
    private readonly SettingsGroup _endpointsGroup = new();
    private readonly StackPanel _servicesSection;
    private readonly TextBlock _servicesHeading;
    private readonly SettingsGroup _servicesGroup = new();
    private readonly TextBlock _networkHeading;
    private readonly StackPanel _reportsSection;
    private readonly Dictionary<int, InfoBadge> _reportBadges = [];
    private readonly Dictionary<int, int> _reportUnread = [];
    private readonly Dictionary<(string Type, string Tag), RootNavRow> _endpointRows = [];
    private readonly Dictionary<string, RootNavRow> _serviceRows = [];

    private readonly HashSet<ToolSession> _activities = [];
    private StatusSession? _status;
    private LocalUsbSession? _localUsb;
    private CommandClient? _client;
    private bool _local = true;
    private int _taildropUnread;

    private TailscaleEndpointStatus[] _tailscaleEndpoints = [];
    private OpenConnectEndpointStatus[] _openConnectEndpoints = [];
    private OpenVPNEndpointStatus[] _openVpnEndpoints = [];
    private IKEv2EndpointStatus[] _ikeV2Endpoints = [];
    private USBIPServerStatus[] _usbServers = [];

    private event Action? TailscaleUpdated;
    private event Action? OpenConnectUpdated;
    private event Action? OpenVpnUpdated;
    private event Action? IkeV2Updated;
    private event Action? UsbUpdated;
    private event Action? LocalUsbChanged;
    private event Action? ClientUpdated;
    private event Action? TaildropSendsUpdated;

    public TailscaleEndpointStatus[] SshEndpoints { get; private set; } = [];
    public event Action<string, TailscalePeer>? SshRequested;
    public event Action<string, TailscalePeer>? QuickConnectRequested;
    public event Action<int>? BadgeChanged;

    public event Action? NavigationChanged;
    public bool CanGoBack => _stack.Count > 0;
    public PageBreadcrumb[] Breadcrumbs => _stack.Select((view, index) =>
        index == _stack.Count - 1 ? view.Breadcrumb with { } : new PageBreadcrumb(view.Title)).ToArray();
    public FrameworkElement? Actions => _stack.Count > 0 ? _stack[^1].Actions : null;

    public ToolsPage(Window window, Preferences preferences, RuntimeController runtime)
    {
        _window = window;
        _preferences = preferences;
        _runtime = runtime;
        _taildrop = new TaildropPicker(this);
        _ = Task.Run(CleanDownloads);

        _endpointsHeading = ToolUI.SectionHeading("Endpoints");
        _endpointsSection = new StackPanel
        {
            Visibility = Visibility.Collapsed,
            Children = { _endpointsHeading, _endpointsGroup },
        };

        _servicesHeading = ToolUI.SectionHeading("Services");
        _servicesSection = new StackPanel
        {
            Visibility = Visibility.Collapsed,
            Children = { _servicesHeading, _servicesGroup },
        };

        _networkHeading = ToolUI.SectionHeading("Network");
        var networkGroup = new SettingsGroup();
        networkGroup.Items.Add(ToolUI.NavigationCard("Network quality", AppIcons.TopSpeed, onClick: () => Push(new NetworkQualityPage(this))));
        networkGroup.Items.Add(ToolUI.NavigationCard("STUN test", AppIcons.Router, onClick: () => Push(new StunTestPage(this))));

        var reportsHeading = ToolUI.SectionHeading("Debug");
        var reportsGroup = new SettingsGroup();
        reportsGroup.Items.Add(CreateReportNavRow(Libbox.ReportCrash, AppIcons.Bug, "Crash report"));
        reportsGroup.Items.Add(CreateReportNavRow(Libbox.ReportOOM, AppIcons.Ram, "OOM report"));
        reportsGroup.Items.Add(CreateReportNavRow(Libbox.ReportPower, AppIcons.BatteryCharge, "Power report"));
        _reportsSection = new StackPanel
        {
            Visibility = Visibility.Visible,
            Children = { reportsHeading, reportsGroup },
        };

        var rootStack = ToolUI.PageStack();
        rootStack.Children.Add(_endpointsSection);
        rootStack.Children.Add(_servicesSection);
        rootStack.Children.Add(_networkHeading);
        rootStack.Children.Add(networkGroup);
        rootStack.Children.Add(_reportsSection);
        _rootView = ToolUI.PageScroll(rootStack);
        _host.Content = _rootView;
        Content = _host;
        UpdateRootSpacing();

        _ = RefreshAllReportBadgesAsync();
        Loaded += (_, _) =>
        {
            if (_local) _ = RefreshAllReportBadgesAsync();
            if (_status is { VersionCheckFailed: true } status && _client != null)
                _ = status.SubscribeAsync(_client);
        };
        _runtime.Changed += SyncLocalUsb;
        _runtime.LocalServiceChanged += OnLocalServiceChanged;
    }

    private void OnLocalServiceChanged()
    {
        SyncLocalUsb();
        if (!_local) return;
        _ = RefreshAllReportBadgesAsync();
        if (_stack.Count > 0 && _stack[^1] is ReportListPage page) page.Reload();
    }

    private SettingsCard CreateReportNavRow(int kind, string glyph, string title)
    {
        var badge = new InfoBadge { Visibility = Visibility.Collapsed };
        _reportBadges[kind] = badge;
        _reportUnread[kind] = 0;
        return ToolUI.NavigationCard(title, glyph, content: badge, onClick: () => Push(new ReportListPage(this, kind, title)));
    }

    private void UpdateRootSpacing()
    {
        var hasAbove = false;
        if (_endpointsSection.Visibility == Visibility.Visible)
        {
            _endpointsHeading.Margin = new Thickness(1, 0, 0, 6);
            hasAbove = true;
        }
        if (_servicesSection.Visibility == Visibility.Visible)
        {
            _servicesHeading.Margin = hasAbove ? new Thickness(1, 20, 0, 6) : new Thickness(1, 0, 0, 6);
            hasAbove = true;
        }
        _networkHeading.Margin = hasAbove ? new Thickness(1, 20, 0, 6) : new Thickness(1, 0, 0, 6);
    }

    internal void Push(ToolSubView page)
    {
        if (_stack.Count > 0) _stack[^1].OnNavigatedFrom();
        _stack.Add(page);
        page.HeaderChanged += NotifyNavigationChanged;
        _host.Content = page.View;
        page.OnNavigatedTo();
        NotifyNavigationChanged();
    }

    public void GoBack()
    {
        if (_stack.Count == 0) return;
        var top = _stack[^1];
        _stack.RemoveAt(_stack.Count - 1);
        top.HeaderChanged -= NotifyNavigationChanged;
        top.OnNavigatedFrom();
        top.Dispose();
        if (_stack.Count > 0)
        {
            _host.Content = _stack[^1].View;
            _stack[^1].OnNavigatedTo();
        }
        else
        {
            _host.Content = _rootView;
            if (_local) _ = RefreshAllReportBadgesAsync();
        }
        NotifyNavigationChanged();
    }

    internal void PopIfCurrent(ToolSubView page)
    {
        var index = _stack.IndexOf(page);
        if (index < 0) return;
        PopFrom(index);
    }

    internal void PopToRoot()
    {
        if (_stack.Count == 0) return;
        PopFrom(0);
    }

    private void PopFrom(int index)
    {
        if (index < 0 || index >= _stack.Count) return;
        var topIndex = _stack.Count - 1;
        for (var i = topIndex; i >= index; i--)
        {
            var view = _stack[i];
            _stack.RemoveAt(i);
            view.HeaderChanged -= NotifyNavigationChanged;
            if (i == topIndex) view.OnNavigatedFrom();
            view.Dispose();
        }
        if (_stack.Count > 0)
        {
            _host.Content = _stack[^1].View;
            _stack[^1].OnNavigatedTo();
        }
        else
        {
            _host.Content = _rootView;
            if (_local) _ = RefreshAllReportBadgesAsync();
        }
        NotifyNavigationChanged();
    }

    private void NotifyNavigationChanged() => NavigationChanged?.Invoke();

    public void SetClient(CommandClient? client, bool local = true)
    {
        _local = local;
        _reportsSection.Visibility = local ? Visibility.Visible : Visibility.Collapsed;
        if (!local)
        {
            var reportIndex = _stack.FindIndex(v => v is ReportListPage or ReportDetailPage or ReportFilePage);
            if (reportIndex >= 0) PopFrom(reportIndex);
            RefreshBadge();
        }
        else
        {
            _ = RefreshAllReportBadgesAsync();
        }
        SyncLocalUsb();
        if (ReferenceEquals(_client, client)) return;
        _sessionDialog?.Hide();
        CloseSignIn();
        _status?.Dispose();
        _status = null;
        _client = client;
        _server = _runtime.Remote;
        _tailscaleEndpoints = [];
        _openConnectEndpoints = [];
        _openVpnEndpoints = [];
        _ikeV2Endpoints = [];
        _usbServers = [];
        SshEndpoints = [];
        TaildropSendsUpdated?.Invoke();
        TaildropDownloadsUpdated?.Invoke();
        _taildrop.Update(null);
        foreach (var activity in _activities.ToArray()) activity.Dispose();
        _activities.Clear();
        ClearRootDynamicSections();
        _taildropUnread = 0;
        RefreshBadge();

        var sessionPageIndex = _stack.FindIndex(v =>
            v is not (NetworkQualityPage or StunTestPage or ReportListPage or ReportDetailPage or ReportFilePage));
        if (sessionPageIndex >= 0) PopFrom(sessionPageIndex);

        ClientUpdated?.Invoke();
        if (client != null) _status = new StatusSession(this, client);
    }

    public void Dispose()
    {
        _runtime.Changed -= SyncLocalUsb;
        _runtime.LocalServiceChanged -= OnLocalServiceChanged;
        if (_localUsb != null) CloseLocalUsb(_localUsb);
        _taildrop.Cancel();
        PopToRoot();
        SetClient(null);
        ClearTaildropTransfers();
    }

    internal void ConnectViaSsh(string endpointTag, TailscalePeer peer)
    {
        if (SshTarget.Remembered(_preferences, peer))
            QuickConnectRequested?.Invoke(endpointTag, peer);
        else
            SshRequested?.Invoke(endpointTag, peer);
    }

    internal void EditSshOptions(string endpointTag, TailscalePeer peer) =>
        SshRequested?.Invoke(endpointTag, peer);

    private void RefreshBadge()
    {
        var reports = _local ? _reportUnread.Values.Sum() : 0;
        BadgeChanged?.Invoke(reports + _taildropUnread);
    }

    private void ShowError(string message) => _ = ErrorDialog.ShowAsync(_window.Content.XamlRoot, "Error", message);

    private async Task<bool> ConfirmDestructiveAsync(string title, string message, string action)
    {
        var confirmed = false;
        await DialogQueue.ShowAlertAsync(new AlertState(title, message,
        [
            new AlertAction(action, AlertRole.Destructive, Perform: () => confirmed = true),
            new AlertAction("Cancel", AlertRole.Cancel, IsDefault: true),
        ]), XamlRoot ?? _window.Content?.XamlRoot);
        return confirmed;
    }

    private async Task<ContentDialogResult> ShowSessionDialogAsync(ContentDialog dialog)
    {
        dialog.XamlRoot = XamlRoot ?? _window.Content?.XamlRoot;
        _sessionDialog = dialog;
        try { return await DialogQueue.ShowAsync(dialog); }
        finally
        {
            if (ReferenceEquals(_sessionDialog, dialog)) _sessionDialog = null;
        }
    }

    private static async Task OpenUrlAsync(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") ||
            !await Launcher.LaunchUriAsync(uri))
            throw new InvalidOperationException("Could not open the sign-in URL.");
    }

    private void ClearRootDynamicSections()
    {
        _endpointRows.Clear();
        _endpointsGroup.Items.Clear();
        _endpointsSection.Visibility = Visibility.Collapsed;
        _serviceRows.Clear();
        _servicesGroup.Items.Clear();
        _servicesSection.Visibility = Visibility.Collapsed;
        UpdateRootSpacing();
    }

    private void SyncRootEndpoints()
    {
        var active = new HashSet<(string Type, string Tag)>();
        void Sync<T>(
            string type,
            string glyph,
            T[] items,
            Func<T, string> tagOf,
            Func<T, string> titleOf,
            Func<T, object?> trailingOf,
            Action<T> open,
            Action<T, MenuFlyout>? contextMenu = null)
        {
            foreach (var item in items)
            {
                var tag = tagOf(item);
                var key = (type, tag);
                active.Add(key);
                var title = titleOf(item);
                var trailing = trailingOf(item);
                if (!_endpointRows.TryGetValue(key, out var row))
                {
                    row = new RootNavRow(glyph, title, () => open(item));
                    _endpointRows.Add(key, row);
                    _endpointsGroup.Items.Add(row.Card);
                }
                else
                {
                    row.Title = title;
                    row.SetClick(() => open(item));
                }
                row.SetTrailing(trailing);
                row.SetContextMenu(contextMenu == null ? null : flyout => contextMenu(item, flyout));
            }
        }

        Sync(
            "Tailscale",
            AppIcons.Connected,
            _tailscaleEndpoints,
            e => e.EndpointTag,
            e => _tailscaleEndpoints.Length == 1 || e.EndpointTag.Length == 0 ? "Tailscale" : $"Tailscale: {e.EndpointTag}",
            e =>
            {
                if (HasFailedTaildropSends(e.EndpointTag))
                    return ToolUI.BadgePill("!", StatusTone.Bad);
                if (_status?.SupportsTaildrop == true && e.UnreadFileCount > 0)
                    return new InfoBadge { Value = e.UnreadFileCount };
                return null;
            },
            e => Push(new TailscaleEndpointPage(this, e.EndpointTag)),
            (e, flyout) => BuildTailscaleContextMenu(e, flyout));

        Sync(
            "OpenConnect",
            AppIcons.ShieldLock,
            _openConnectEndpoints,
            e => e.EndpointTag,
            e => _openConnectEndpoints.Length == 1 || e.EndpointTag.Length == 0 ? "OpenConnect" : $"OpenConnect: {e.EndpointTag}",
            _ => null,
            e => Push(new OpenConnectEndpointPage(this, e.EndpointTag)));

        Sync(
            "OpenVPN",
            AppIcons.ShieldLock,
            _openVpnEndpoints,
            e => e.EndpointTag,
            e => _openVpnEndpoints.Length == 1 || e.EndpointTag.Length == 0 ? "OpenVPN" : $"OpenVPN: {e.EndpointTag}",
            _ => null,
            e => Push(new OpenVpnEndpointPage(this, e.EndpointTag)));

        Sync(
            "IKEv2",
            AppIcons.ShieldLock,
            _ikeV2Endpoints,
            e => e.EndpointTag,
            e => _ikeV2Endpoints.Length == 1 || e.EndpointTag.Length == 0 ? "IKEv2" : $"IKEv2: {e.EndpointTag}",
            _ => null,
            e => Push(new IkeV2EndpointPage(this, e.EndpointTag)));

        foreach (var key in _endpointRows.Keys.Where(k => !active.Contains(k)).ToArray())
        {
            _endpointsGroup.Items.Remove(_endpointRows[key].Card);
            _endpointRows.Remove(key);
        }
        _endpointsSection.Visibility = _endpointsGroup.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        UpdateRootSpacing();
    }

    private void SyncRootServices()
    {
        var active = new HashSet<string>();
        foreach (var server in _usbServers)
        {
            var tag = server.ServerTag;
            active.Add(tag);
            var title = _usbServers.Length == 1 || tag.Length == 0 ? "USB/IP" : $"USB/IP: {tag}";
            if (!_serviceRows.TryGetValue(tag, out var row))
            {
                row = new RootNavRow(AppIcons.UsbPlug, title, () => Push(new UsbServerPage(this, tag)));
                _serviceRows.Add(tag, row);
                _servicesGroup.Items.Add(row.Card);
            }
            else
            {
                row.Title = title;
            }
        }
        foreach (var key in _serviceRows.Keys.Where(k => !active.Contains(k)).ToArray())
        {
            _servicesGroup.Items.Remove(_serviceRows[key].Card);
            _serviceRows.Remove(key);
        }
        _servicesSection.Visibility = _servicesGroup.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        UpdateRootSpacing();
    }

    private void BuildTailscaleContextMenu(TailscaleEndpointStatus endpoint, MenuFlyout flyout)
    {
        flyout.Items.Clear();
        var sshPeers = endpoint.UserGroups
            .SelectMany(group => group.Peers)
            .Where(peer => peer.Online && peer.SSHHostKeys.Length > 0 && peer.TailscaleIPs.Length > 0 &&
                (!endpoint.HasLocalPeer || endpoint.LocalPeer.StableID != peer.StableID))
            .ToArray();
        if (sshPeers.Length == 0) return;
        if (sshPeers.Length == 1)
        {
            var peer = sshPeers[0];
            var item = new MenuFlyoutItem
            {
                Text = "Connect via SSH",
                Icon = AppIcons.Create(AppIcons.WindowConsole),
            };
            item.Click += (_, _) => ConnectViaSsh(endpoint.EndpointTag, peer);
            flyout.Items.Add(item);
            return;
        }
        var sub = new MenuFlyoutSubItem
        {
            Text = "Connect via SSH",
            Icon = AppIcons.Create(AppIcons.WindowConsole),
        };
        foreach (var peer in sshPeers)
        {
            var target = peer;
            var item = new MenuFlyoutItem { Text = SshTarget.PeerName(target) };
            item.Click += (_, _) => ConnectViaSsh(endpoint.EndpointTag, target);
            sub.Items.Add(item);
        }
        flyout.Items.Add(sub);
    }

    private static StackPanel StatePill(StatusTone tone, string text) => new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = 6,
        VerticalAlignment = VerticalAlignment.Center,
        Children =
        {
            ToolUI.StatusDot(tone),
            new TextBlock
            {
                Text = text,
                Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
                VerticalAlignment = VerticalAlignment.Center,
            },
        },
    };

    private sealed class RootNavRow
    {
        private Action _onClick;
        private Action<MenuFlyout>? _populateContextMenu;

        public SettingsCard Card { get; }

        public string Title
        {
            get => Card.Header ?? "";
            set => Card.Header = value;
        }

        public RootNavRow(string glyph, string title, Action onClick)
        {
            _onClick = onClick;
            Card = ToolUI.NavigationCard(title, glyph, onClick: () => _onClick());
            Card.ContextRequested += (_, args) =>
            {
                if (_populateContextMenu == null) return;
                var flyout = new MenuFlyout();
                _populateContextMenu(flyout);
                if (flyout.Items.Count == 0) return;
                if (args.TryGetPosition(Card, out var point))
                    flyout.ShowAt(Card, new FlyoutShowOptions { Position = point });
                else
                    flyout.ShowAt(Card);
                args.Handled = true;
            };
        }

        public void SetClick(Action onClick) => _onClick = onClick;
        public void SetTrailing(object? trailing) => Card.Content = trailing;
        public void SetContextMenu(Action<MenuFlyout>? populate) => _populateContextMenu = populate;
    }

    private sealed partial class StatusSession : ToolSession, ITailscaleStatusHandler, IOpenConnectStatusHandler,
        IOpenVPNStatusHandler, IIKEv2StatusHandler, IUSBIPServerStatusHandler
    {
        private readonly ToolsPage _page;
        private int _apiVersion;
        public bool VersionCheckFailed { get; private set; }
        public bool SupportsTaildrop => _apiVersion >= 4;
        public bool SupportsReauthentication => _apiVersion >= 5;

        public StatusSession(ToolsPage page, CommandClient client)
        {
            _page = page;
            _ = SubscribeAsync(client);
        }

        public async Task SubscribeAsync(CommandClient client)
        {
            var retry = VersionCheckFailed;
            VersionCheckFailed = false;
            try { _apiVersion = await Task.Run(client.GetAPIVersion); }
            catch (Exception error)
            {
                VersionCheckFailed = !error.Message.Contains("Unimplemented", StringComparison.OrdinalIgnoreCase);
            }
            if (IsClosed) return;
            if (!retry)
                _ = StartAsync(() => client.SubscribeTailscaleStatus(this)!, s => s.Close());
            else if (SupportsTaildrop)
                UpdateTailscale(_page._tailscaleEndpoints);
            if (_apiVersion < 2) return;
            _ = StartAsync(() => client.SubscribeUSBIPServerStatus(this)!, s => s.Close());
            if (_apiVersion < 3) return;
            _ = StartAsync(() => client.SubscribeOpenConnectStatus(this)!, s => s.Close());
            _ = StartAsync(() => client.SubscribeOpenVPNStatus(this)!, s => s.Close());
            if (_apiVersion < 5) return;
            _ = StartAsync(() => client.SubscribeIKEv2Status(this)!, s => s.Close());
        }

        public override void OnError(string message) => Post(() => _page.ShowError(message));

        void IIKEv2StatusHandler.OnError(string message)
        {
            if (message.Contains("Unimplemented", StringComparison.OrdinalIgnoreCase)) return;
            OnError(message);
        }

        public void OnStatusUpdate(TailscaleStatusUpdate status) => Post(() => UpdateTailscale(status.Endpoints));

        private void UpdateTailscale(TailscaleEndpointStatus[] endpoints)
        {
            _page._tailscaleEndpoints = endpoints;
            _page.SshEndpoints = endpoints;
            _page._taildrop.Update(SupportsTaildrop ? endpoints : []);
            _page.SyncRootEndpoints();
            _page.TailscaleUpdated?.Invoke();
            if (SupportsTaildrop) _page.TryOpenInbox();
            _page._taildropUnread = SupportsTaildrop ? endpoints.Sum(s => s.UnreadFileCount) : 0;
            _page.RefreshBadge();
        }

        public void OnStatusUpdate(OpenConnectStatusUpdate status) => Post(() =>
        {
            if (_page._signIn is { } login && !status.Endpoints.Any(s =>
                s.EndpointTag == login.Endpoint && s.HasAuthChallenge && s.AuthChallenge.ID == login.ChallengeID))
                _page.CloseSignIn();
            _page._openConnectEndpoints = status.Endpoints;
            _page.SyncRootEndpoints();
            _page.OpenConnectUpdated?.Invoke();
        });

        public void OnStatusUpdate(OpenVPNStatusUpdate status) => Post(() =>
        {
            _page._openVpnEndpoints = status.Endpoints;
            _page.SyncRootEndpoints();
            _page.OpenVpnUpdated?.Invoke();
        });

        public void OnStatusUpdate(IKEv2StatusUpdate status) => Post(() =>
        {
            _page._ikeV2Endpoints = status.Endpoints;
            _page.SyncRootEndpoints();
            _page.IkeV2Updated?.Invoke();
        });

        public void OnStatusUpdate(USBIPServerStatusUpdate status) => Post(() =>
        {
            _page._usbServers = status.Servers;
            _page.SyncRootServices();
            _page.UsbUpdated?.Invoke();
        });
    }
}
