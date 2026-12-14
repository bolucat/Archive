using System.Collections.ObjectModel;
using System.ComponentModel;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Services;
using SFW.Settings;
using Windows.System;
using Windows.UI.Core;

namespace SFW.Activity;

public sealed class ConnectionRow(Connection item) : INotifyPropertyChanged
{
    private static readonly PropertyChangedEventArgs AllChanged = new("");
    private static readonly PropertyChangedEventArgs PrimaryTopChanged = new(nameof(PrimaryTop));
    private static readonly PropertyChangedEventArgs PrimaryBottomChanged = new(nameof(PrimaryBottom));
    private static readonly PropertyChangedEventArgs SecondaryTopChanged = new(nameof(SecondaryTop));
    private static readonly PropertyChangedEventArgs SecondaryBottomChanged = new(nameof(SecondaryBottom));
    private Connection _item = item;

    public event PropertyChangedEventHandler? PropertyChanged;

    internal Connection Item => _item;
    private bool Active => _item.ClosedAt == 0;
    public string Network => _item.Network.ToUpperInvariant();
    public string Destination => _item.DisplayDestination;
    public Visibility ActiveVisibility => Active ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ClosedVisibility => Active ? Visibility.Collapsed : Visibility.Visible;
    public string PrimaryTop => Active ? $"{Libbox.FormatBytes(_item.Uplink)}/s" : Libbox.FormatBytes(_item.UplinkTotal);
    public string PrimaryBottom => Active ? $"{Libbox.FormatBytes(_item.Downlink)}/s" : Libbox.FormatBytes(_item.DownlinkTotal);
    public string SecondaryTop => Active ? Libbox.FormatBytes(_item.UplinkTotal)
        : DateTimeOffset.FromUnixTimeMilliseconds(_item.CreatedAt).LocalDateTime.ToString("HH:mm:ss");
    public string SecondaryBottom => Active ? Libbox.FormatBytes(_item.DownlinkTotal) : Duration(_item.ClosedAt - _item.CreatedAt);
    public string InboundLabel => _item.InboundType.Length == 0 ? _item.Inbound
        : _item.Inbound.Length == 0 ? _item.InboundType : $"{_item.InboundType}/{_item.Inbound}";
    public string OutboundLabel => _item.Chain.Length == 0 ? _item.Outbound
        : Active ? _item.Chain[0] : string.Join(" / ", _item.Chain.Reverse());

    internal void Update(in Connection next)
    {
        var previous = _item;
        _item = next;
        if (PropertyChanged is not { } changed) return;
        if (previous.ID != next.ID || previous.ClosedAt != next.ClosedAt)
        {
            changed(this, AllChanged);
            return;
        }
        if (Active && previous.Uplink != next.Uplink) changed(this, PrimaryTopChanged);
        if (Active && previous.Downlink != next.Downlink) changed(this, PrimaryBottomChanged);
        if (previous.UplinkTotal != next.UplinkTotal) changed(this, Active ? SecondaryTopChanged : PrimaryTopChanged);
        if (previous.DownlinkTotal != next.DownlinkTotal) changed(this, Active ? SecondaryBottomChanged : PrimaryBottomChanged);
    }

    internal static string Duration(long milliseconds)
    {
        var elapsed = TimeSpan.FromMilliseconds(Math.Max(0, milliseconds));
        return elapsed.TotalSeconds < 1 ? $"{elapsed.Milliseconds} ms"
            : $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
    }
}

public sealed partial class ConnectionsPage : UserControl
{
    private const int VisibleLimit = 500;
    private static readonly string[] States = ["all", "active", "closed"];
    private static readonly string[] Sorts = ["date", "traffic", "trafficTotal"];
    private readonly RuntimeController _runtime;
    private readonly Preferences _preferences;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private readonly CommandSubscription _subscription;
    private Connections? _store;
    private ObservableCollection<ConnectionRow> _rows = [];
    private readonly ToggleButton _searchToggle;
    private readonly StackPanel _listActions;
    private readonly Button _detailCloseButton;
    private int _stateIndex;
    private int _sortIndex;
    private bool _hasActiveConnections;
    private bool _loaded;
    private Connection? _contextConnection;
    private Connection? _detailConnection;
    private long _detailClosedAtOverride;
    private CommandClient? _detailClient;

    internal event Action? NavigationChanged;
    internal bool CanGoBack => _detailConnection != null;
    internal string[] Breadcrumbs => _detailConnection != null ? ["Details"] : [];
    internal FrameworkElement? Actions => _detailConnection != null ? _detailCloseButton : _listActions;

    internal ConnectionsPage(RuntimeController runtime, Preferences preferences)
    {
        _runtime = runtime;
        _preferences = preferences;
        InitializeComponent();

        _searchToggle = new ToggleButton
        {
            Height = 32,
            Width = 32,
            Padding = new Thickness(0),
            Content = AppIcons.Create(AppIcons.Search),
        };
        ToolTipService.SetToolTip(_searchToggle, "Search");
        AutomationProperties.SetName(_searchToggle, "Search");
        _searchToggle.Checked += (_, _) =>
        {
            Search.Visibility = Visibility.Visible;
            Search.Focus(FocusState.Programmatic);
        };
        _searchToggle.Unchecked += (_, _) =>
        {
            Search.Visibility = Visibility.Collapsed;
            Search.Text = "";
        };

        var more = new Button
        {
            Height = 32,
            Width = 32,
            Padding = new Thickness(0),
            Content = AppIcons.Create(AppIcons.MoreHorizontal),
        };
        ToolTipService.SetToolTip(more, "More options");
        AutomationProperties.SetName(more, "More options");
        more.Click += (_, _) => OptionsMenu.ShowAt(more);

        _listActions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children = { _searchToggle, more },
        };

        _detailCloseButton = new Button
        {
            Height = 32,
            Content = "Close",
            Style = AppTheme.Style("DestructiveButtonStyle"),
            Visibility = Visibility.Collapsed,
        };
        _detailCloseButton.Click += CloseDetailConnectionClick;

        var state = Array.IndexOf(States, preferences.Read("connection-state-filter"));
        _stateIndex = state < 0 ? (int)Libbox.ConnectionStateActive : state;
        _sortIndex = Math.Max(0, Array.IndexOf(Sorts, preferences.Read("connection-sort")));
        SyncMenuChecks();

        _subscription = new CommandSubscription(runtime, Libbox.CommandConnections);
        _subscription.ConnectionEvents += events =>
        {
            (_store ??= Libbox.NewConnections()!).ApplyEvents(events);
            _loaded = true;
            if (!_timer.IsEnabled) _timer.Start();
        };
        Loaded += (_, _) =>
        {
            Reset();
            _subscription.Restart();
        };
        Unloaded += (_, _) => Reset();
        _timer.Tick += (_, _) => Refresh();
        runtime.ClientChanged += _ =>
        {
            if (!IsLoaded) return;
            Reset();
            _subscription.Restart();
        };
    }

    private void Reset()
    {
        _subscription.Dispose();
        _store?.Dispose();
        _store = null;
        _loaded = false;
        _timer.Stop();
        _hasActiveConnections = false;
        _contextConnection = null;
        _rows.Clear();
        CountHint.Visibility = Visibility.Collapsed;
        UpdateStatus();
        CloseDetail();
    }

    internal void GoBack() => CloseDetail();

    internal void GoBackTo(int index)
    {
        if (index == 0) CloseDetail();
    }

    private void SyncMenuChecks()
    {
        StateAll.IsChecked = _stateIndex == 0;
        StateActive.IsChecked = _stateIndex == 1;
        StateClosed.IsChecked = _stateIndex == 2;
        SortDate.IsChecked = _sortIndex == 0;
        SortTraffic.IsChecked = _sortIndex == 1;
        SortTotal.IsChecked = _sortIndex == 2;
    }

    private void OptionsMenuOpening(object? sender, object e)
    {
        SyncMenuChecks();
        CloseAllItem.IsEnabled = _hasActiveConnections || _runtime.Status.ConnectionsIn != 0;
    }

    private void StateMenuClick(object sender, RoutedEventArgs e)
    {
        var next = ReferenceEquals(sender, StateAll) ? 0 : ReferenceEquals(sender, StateActive) ? 1 : 2;
        if (next == _stateIndex) return;
        _stateIndex = next;
        _preferences.Write("connection-state-filter", States[_stateIndex]);
        Refresh();
    }

    private void SortMenuClick(object sender, RoutedEventArgs e)
    {
        var next = ReferenceEquals(sender, SortTraffic) ? 1 : ReferenceEquals(sender, SortTotal) ? 2 : 0;
        if (next == _sortIndex) return;
        _sortIndex = next;
        _preferences.Write("connection-sort", Sorts[_sortIndex]);
        Refresh();
    }

    private async void CloseAllClick(object sender, RoutedEventArgs e) =>
        await _runtime.RunAsync(c => c.CloseConnections());

    private void OnSearch(object sender, TextChangedEventArgs e)
    {
        _timer.Stop();
        if (Search.Text.Length == 0) Refresh();
        else if (IsLoaded) _timer.Start();
    }

    private void SearchKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Escape) return;
        _searchToggle.IsChecked = false;
        e.Handled = true;
    }

    private void PageKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Escape && _detailConnection != null)
        {
            CloseDetail();
            e.Handled = true;
            return;
        }
        if (e.Key == VirtualKey.F && _detailConnection == null
            && InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(CoreVirtualKeyStates.Down))
        {
            _searchToggle.IsChecked = true;
            Search.Focus(FocusState.Programmatic);
            Search.SelectAll();
            e.Handled = true;
        }
    }

    private void Refresh()
    {
        _timer.Stop();
        if (!IsLoaded || _store is not { } store) return;
        if (_detailConnection is { } current)
        {
            var item = store.Get(current.ID);
            if (item.ID.Length > 0)
            {
                _detailConnection = item;
                if (_detailClosedAtOverride == 0 && current.ClosedAt == item.ClosedAt
                    && current.UplinkTotal == item.UplinkTotal && current.DownlinkTotal == item.DownlinkTotal) return;
                _detailClosedAtOverride = 0;
                UpdateDetailLive(item);
            }
            else if (current.ClosedAt == 0 && _detailClosedAtOverride == 0)
            {
                _detailClosedAtOverride = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                UpdateDetailLive(current);
            }
            return;
        }

        var page = store.Query(_stateIndex, _sortIndex, Search.Text, VisibleLimit);
        UpdateRows(page.Items);
        _hasActiveConnections = page.HasActive;
        CountHint.Visibility = page.Total > VisibleLimit ? Visibility.Visible : Visibility.Collapsed;
        if (page.Total > VisibleLimit) CountHint.Text = $"Showing the first {VisibleLimit} of {page.Total} connections";
        UpdateStatus();
    }

    private void UpdateRows(Connection[] items)
    {
        var shared = Math.Min(_rows.Count, items.Length);
        if (shared == 0 && _rows.Count != items.Length)
        {
            _rows = new ObservableCollection<ConnectionRow>(items.Select(item => new ConnectionRow(item)));
            Rows.ItemsSource = _rows;
            return;
        }
        for (var i = 0; i < shared; i++) _rows[i].Update(items[i]);
        for (var i = shared; i < items.Length; i++) _rows.Add(new ConnectionRow(items[i]));
        while (_rows.Count > items.Length) _rows.RemoveAt(_rows.Count - 1);
    }

    private void UpdateStatus()
    {
        Empty.Visibility = _rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        Empty.Text = !_loaded ? "Loading…"
            : !string.IsNullOrWhiteSpace(Search.Text) ? "No matching connections" : _stateIndex switch
        {
            (int)Libbox.ConnectionStateActive => "No active connections",
            (int)Libbox.ConnectionStateClosed => "No closed connections",
            _ => "No connections",
        };
    }

    private void RowMenu(UIElement sender, ContextRequestedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: ConnectionRow row } element || row.Item.ClosedAt != 0) return;
        _contextConnection = row.Item;
        if (e.TryGetPosition(element, out var point)) RowContextMenu.ShowAt(element, new FlyoutShowOptions { Position = point });
        else RowContextMenu.ShowAt(element);
        e.Handled = true;
    }

    private async void CloseRowClick(object sender, RoutedEventArgs e)
    {
        if (_contextConnection is not { ClosedAt: 0 } item) return;
        await _runtime.RunAsync(c => c.CloseConnection(item.ID));
    }

    private void Details(object sender, ItemClickEventArgs args)
    {
        var row = (ConnectionRow)args.ClickedItem;
        _detailConnection = row.Item;
        _detailClosedAtOverride = 0;
        _detailClient = _runtime.Client;
        ListRoot.Visibility = Visibility.Collapsed;
        DetailRoot.Visibility = Visibility.Visible;
        DetailRoot.ChangeView(null, 0, null, true);
        RenderDetail(row.Item);
        NavigationChanged?.Invoke();
        Refresh();
    }

    private void CloseDetail()
    {
        if (_detailConnection == null) return;
        _detailConnection = null;
        _detailClosedAtOverride = 0;
        _detailClient = null;
        _detailCloseButton.Visibility = Visibility.Collapsed;
        DetailRoot.Visibility = Visibility.Collapsed;
        ListRoot.Visibility = Visibility.Visible;
        NavigationChanged?.Invoke();
        Refresh();
    }

    private async void CloseDetailConnectionClick(object sender, RoutedEventArgs e)
    {
        if (_detailConnection is not { ClosedAt: 0 } connection || _detailClosedAtOverride != 0 || _detailClient != _runtime.Client) return;
        _detailCloseButton.IsEnabled = false;
        await _runtime.RunAsync(c => c.CloseConnection(connection.ID));
        _detailCloseButton.IsEnabled = true;
        Refresh();
    }

    private void RenderDetail(Connection item)
    {
        DetailCreatedValue.Text = DateTimeOffset.FromUnixTimeMilliseconds(item.CreatedAt).LocalDateTime.ToString("G");

        DetailMetadataGroup.Items.Clear();
        AddDetailCard(DetailMetadataGroup, "Inbound", item.Inbound, monospace: true);
        AddDetailCard(DetailMetadataGroup, "Inbound type", item.InboundType, monospace: true);
        if (item.IPVersion > 0) AddDetailCard(DetailMetadataGroup, "IP version", $"IPv{item.IPVersion}", monospace: false);
        AddDetailCard(DetailMetadataGroup, "Network", item.Network.ToUpperInvariant(), monospace: false);
        AddDetailCard(DetailMetadataGroup, "Source", item.Source, monospace: true);
        AddDetailCard(DetailMetadataGroup, "Destination", item.Destination, monospace: true);
        AddDetailCard(DetailMetadataGroup, "Domain", item.Domain, monospace: true);
        AddDetailCard(DetailMetadataGroup, "Protocol", item.Protocol, monospace: true);
        AddDetailCard(DetailMetadataGroup, "User", item.User, monospace: true);
        AddDetailCard(DetailMetadataGroup, "From outbound", item.FromOutbound, monospace: true);
        AddDetailCard(DetailMetadataGroup, "Match rule", item.Rule, monospace: true);
        AddDetailCard(DetailMetadataGroup, "Outbound", item.Outbound, monospace: true);
        AddDetailCard(DetailMetadataGroup, "Outbound type", item.OutboundType, monospace: true);
        if (item.Chain.Length > 1) AddDetailCard(DetailMetadataGroup, "Chain", string.Join(" / ", item.Chain.Reverse()), monospace: true);

        DetailProcessGroup.Items.Clear();
        if (item.HasProcessInfo)
        {
            if (item.ProcessInfo.ProcessID > 0) AddDetailCard(DetailProcessGroup, "Process ID", item.ProcessInfo.ProcessID.ToString(), monospace: true);
            if (item.ProcessInfo.UserID > 0) AddDetailCard(DetailProcessGroup, "User ID", item.ProcessInfo.UserID.ToString(), monospace: true);
            AddDetailCard(DetailProcessGroup, "User name", item.ProcessInfo.UserName, monospace: true);
            AddDetailCard(DetailProcessGroup, "Process path", item.ProcessInfo.ProcessPath, monospace: true);
            AddDetailCard(DetailProcessGroup, "Package name", string.Join(", ", item.ProcessInfo.PackageNames), monospace: true);
        }
        DetailProcessSection.Visibility = DetailProcessGroup.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

        UpdateDetailLive(item);
    }

    private void UpdateDetailLive(Connection item)
    {
        var closedAt = item.ClosedAt != 0 ? item.ClosedAt : _detailClosedAtOverride;
        var active = closedAt == 0;
        DetailStateActive.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
        DetailStateClosed.Visibility = active ? Visibility.Collapsed : Visibility.Visible;
        _detailCloseButton.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
        DetailClosedCard.Visibility = active ? Visibility.Collapsed : Visibility.Visible;
        DetailDurationCard.Visibility = active ? Visibility.Collapsed : Visibility.Visible;
        if (!active)
        {
            DetailClosedValue.Text = DateTimeOffset.FromUnixTimeMilliseconds(closedAt).LocalDateTime.ToString("G");
            DetailDurationValue.Text = ConnectionRow.Duration(closedAt - item.CreatedAt);
        }
        DetailUplinkValue.Text = Libbox.FormatBytes(item.UplinkTotal);
        DetailDownlinkValue.Text = Libbox.FormatBytes(item.DownlinkTotal);
    }

    private static void AddDetailCard(SettingsGroup group, string label, string value, bool monospace)
    {
        if (string.IsNullOrEmpty(value)) return;
        var text = new TextBlock
        {
            Style = AppTheme.Style("SettingsValueTextStyle"),
            Text = value,
            MaxLines = 0,
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Right,
            HorizontalAlignment = HorizontalAlignment.Right,
            MaxWidth = 420,
            IsTextSelectionEnabled = true,
        };
        if (monospace)
        {
            text.FontFamily = new FontFamily("Consolas");
            text.FontSize = 13;
        }
        group.Items.Add(new SettingsCard
        {
            Header = label,
            Content = text,
        });
    }
}
