using System.Text.Json;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using SagerNet;
using SFW.Profiles;
using SFW.Services;
using SFW.Settings;
using Windows.Foundation;

namespace SFW.Dashboard;

public sealed partial class DashboardPage : UserControl
{
    private readonly RuntimeController _runtime;
    private readonly ProfileStore _profiles;
    private readonly Preferences _preferences;
    private readonly ProfileController _profileController;
    private readonly Queue<StatusMessage> _history = new();
    private readonly ServiceSetupView _setup;
    private readonly DispatcherQueueTimer _clock;
    private const string CardsPreference = "dashboard-cards";
    private sealed record Card(string Key, string Title, string Glyph, Border View, string? Pair = null, bool Local = false);
    private readonly Card[] _defaults;
    private readonly List<Card> _order;
    private readonly HashSet<string> _enabled;
    private readonly List<(Button Button, TextBlock Label)> _modeButtons = [];
    private string[] _renderedModes = [];
    private double _segmentsRequiredWidth;
    private bool _updating;
    private string? _pendingMode;

    internal Button Actions { get; } = new()
    {
        Height = 32,
        Width = 32,
        Padding = new Thickness(0),
        Content = AppIcons.Create(AppIcons.Options),
    };

    internal DashboardPage(RuntimeController runtime, ProfileStore profiles, Preferences preferences, ProfileController profileController)
    {
        _runtime = runtime;
        _profiles = profiles;
        _preferences = preferences;
        _profileController = profileController;
        InitializeComponent();
        _setup = new ServiceSetupView(runtime) { Visibility = Visibility.Collapsed };
        ((Grid)Content).Children.Add(_setup);
        ToolTipService.SetToolTip(Actions, "Dashboard items");
        AutomationProperties.SetName(Actions, "Dashboard items");
        Actions.Click += Customize;
        _defaults =
        [
            new("uploadTraffic", "Upload", AppIcons.ArrowCircleUp, UploadCard, "traffic"),
            new("downloadTraffic", "Download", AppIcons.ArrowCircleDown, DownloadCard, "traffic"),
            new("status", "Status", AppIcons.Info, StatusCard, "summary"),
            new("connections", "Connections", AppIcons.Link, ConnectionsCard, "summary"),
            new("systemProxy", "System HTTP proxy", AppIcons.Globe, ProxyCard, Local: true),
            new("clashMode", "Mode", AppIcons.Grid, ModeCard),
            new("profile", "Profile", AppIcons.DocumentText, ProfileCard, Local: true),
        ];
        var config = preferences.ReadJson(CardsPreference);
        string[]? ReadList(string property) =>
            config is { ValueKind: JsonValueKind.Object } data && data.TryGetProperty(property, out var array)
            && array.ValueKind == JsonValueKind.Array
                ? array.EnumerateArray().Where(id => id.ValueKind == JsonValueKind.String).Select(id => id.GetString()!).ToArray()
                : null;
        var order = ReadList("order") ?? [];
        _order = _defaults.OrderBy(card =>
        {
            var index = Array.IndexOf(order, card.Key);
            return index < 0 ? int.MaxValue : index;
        }).ToList();
        _enabled = ReadList("enabled")?.ToHashSet() ?? _defaults.Select(card => card.Key).ToHashSet();
        _enabled.Add("profile");

        _clock = DispatcherQueue.CreateTimer();
        _clock.Interval = TimeSpan.FromMinutes(1);
        _clock.Tick += (_, _) => RefreshProfileUpdatedText();

        runtime.Changed += Refresh;
        runtime.StatusUpdated += () =>
        {
            if (_history.Count == 60) _history.Dequeue();
            _history.Enqueue(_runtime.Status);
            if (IsLoaded) ShowStats();
        };
        Loaded += (_, _) =>
        {
            _clock.Start();
            RefreshProfiles();
        };
        Unloaded += (_, _) => _clock.Stop();
        UploadChart.SizeChanged += (_, _) => DrawCharts();
        DownloadChart.SizeChanged += (_, _) => DrawCharts();
        Cards.SizeChanged += (_, e) =>
        {
            if (e.PreviousSize.Width == 0 || (e.PreviousSize.Width < 470) != (e.NewSize.Width < 470)) LayoutCards();
        };
        profiles.Changed += RefreshProfiles;
        profiles.UpdatingChanged += RefreshProfiles;
        RefreshProfiles();
    }

    private void LayoutCards()
    {
        var setup = _runtime.Remote == null &&
            _runtime.Phase is ServicePhase.NotInstalled or ServicePhase.NotRunning or ServicePhase.OwnedByOtherUser;
        _setup.Visibility = setup ? Visibility.Visible : Visibility.Collapsed;
        Scroller.Visibility = setup ? Visibility.Collapsed : Visibility.Visible;
        if (setup)
        {
            StateOverlay.Visibility = Visibility.Collapsed;
            StateSpinner.IsActive = false;
            _setup.Refresh();
            return;
        }
        var visible = new List<Card>();
        foreach (var card in _order)
        {
            var show = _enabled.Contains(card.Key) && (!card.Local || _runtime.Remote == null)
                && (card.View == ProfileCard || _runtime.Running)
                && (card.View != ModeCard || _runtime.Modes.Length > 1)
                && (card.View != ProxyCard || _runtime.SystemProxy.HasValue);
            card.View.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            if (show) visible.Add(card);
        }
        Cards.RowDefinitions.Clear();
        for (var i = 0; i < visible.Count;)
        {
            var pair = visible[i].Pair;
            var columns = Cards.ActualWidth >= 470 && pair != null && i + 1 < visible.Count && visible[i + 1].Pair == pair ? 2 : 1;
            var row = Cards.RowDefinitions.Count;
            Cards.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (var column = 0; column < columns; column++)
            {
                var view = visible[i++].View;
                Grid.SetRow(view, row);
                Grid.SetColumn(view, column);
                Grid.SetColumnSpan(view, columns == 1 ? 2 : 1);
            }
        }
        UpdateStateOverlay(visible.Count);
    }

    private void UpdateStateOverlay(int visibleCards)
    {
        if (visibleCards > 0 || _runtime.Running)
        {
            StateOverlay.Visibility = Visibility.Collapsed;
            StateSpinner.IsActive = false;
            StateSpinner.Visibility = Visibility.Collapsed;
            return;
        }
        var connecting = _runtime.Phase == ServicePhase.Connecting || _runtime.State == Libbox.ServiceStatusStarting;
        StateSpinner.IsActive = connecting;
        StateSpinner.Visibility = connecting ? Visibility.Visible : Visibility.Collapsed;
        StateMessage.Text = _runtime.Phase == ServicePhase.Connecting ? "" : _runtime.State switch
        {
            Libbox.ServiceStatusStarting => "Starting…",
            Libbox.ServiceStatusStopping => "Stopping…",
            Libbox.ServiceStatusFatal => "Service failed to start",
            _ => "Service not started",
        };
        StateMessage.Visibility = StateMessage.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        StateOverlay.Visibility = Visibility.Visible;
    }

    private void SaveCardsPreference()
    {
        _preferences.WriteJson(CardsPreference, writer =>
        {
            writer.WriteStartObject();
            writer.WriteStartArray("order");
            foreach (var card in _order) writer.WriteStringValue(card.Key);
            writer.WriteEndArray();
            writer.WriteStartArray("enabled");
            foreach (var card in _order.Where(card => _enabled.Contains(card.Key))) writer.WriteStringValue(card.Key);
            writer.WriteEndArray();
            writer.WriteEndObject();
        });
    }

    private async void Customize(object sender, RoutedEventArgs args)
    {
        if (XamlRoot == null) return;
        var local = _runtime.Remote == null;
        bool Available(Card card) => local || !card.Local;
        var toggleStyle = (Style)Application.Current.Resources["SettingsToggleSwitchStyle"];
        var populating = false;
        var rows = new List<(ListViewItem Item, Card Card)>();
        var list = new ListView
        {
            CanReorderItems = true,
            CanDragItems = true,
            AllowDrop = true,
            SelectionMode = ListViewSelectionMode.None,
            MinWidth = 320,
        };

        void ApplyOrderFromList()
        {
            var position = 0;
            foreach (var row in rows.OrderBy(row => list.Items.IndexOf(row.Item)))
            {
                while (!Available(_order[position])) position++;
                _order[position++] = row.Card;
            }
            LayoutCards();
            SaveCardsPreference();
        }

        list.DragItemsCompleted += (_, e) =>
        {
            if (e.DropResult == Windows.ApplicationModel.DataTransfer.DataPackageOperation.Move) ApplyOrderFromList();
        };

        void Populate(IEnumerable<Card> cards)
        {
            populating = true;
            rows.Clear();
            list.Items.Clear();
            foreach (var card in cards.Where(Available))
            {
                var permanent = card.View == ProfileCard;
                var enabled = permanent || _enabled.Contains(card.Key);
                var toggle = new ToggleSwitch
                {
                    Style = toggleStyle,
                    IsOn = enabled,
                    IsEnabled = !permanent,
                };
                AutomationProperties.SetName(toggle, card.Title);

                var handle = AppIcons.Create(AppIcons.ReOrderDotsVertical);
                handle.Opacity = 0.6;
                handle.VerticalAlignment = VerticalAlignment.Center;
                var icon = AppIcons.Create(card.Glyph);
                icon.VerticalAlignment = VerticalAlignment.Center;
                icon.Margin = new Thickness(0, 2, 0, 0);
                var title = new TextBlock
                {
                    Text = card.Title,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                };
                void SyncOpacity()
                {
                    var opacity = toggle.IsOn ? 1.0 : 0.5;
                    icon.Opacity = opacity;
                    title.Opacity = opacity;
                }
                SyncOpacity();
                toggle.Toggled += (_, _) =>
                {
                    SyncOpacity();
                    if (populating || permanent) return;
                    if (toggle.IsOn) _enabled.Add(card.Key);
                    else _enabled.Remove(card.Key);
                    LayoutCards();
                    SaveCardsPreference();
                };

                var panel = new Grid { ColumnSpacing = 12, Padding = new Thickness(0, 4, 0, 4) };
                panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                panel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                Grid.SetColumn(handle, 0);
                Grid.SetColumn(icon, 1);
                Grid.SetColumn(title, 2);
                Grid.SetColumn(toggle, 3);
                panel.Children.Add(handle);
                panel.Children.Add(icon);
                panel.Children.Add(title);
                panel.Children.Add(toggle);

                var item = new ListViewItem
                {
                    Content = panel,
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                };
                rows.Add((item, card));
                list.Items.Add(item);
            }
            populating = false;
        }

        Populate(_order);
        var reset = new Button
        {
            Content = "Reset",
            MinWidth = 96,
            Style = AppTheme.Style("DestructiveButtonStyle"),
        };
        var done = new Button
        {
            Content = "Done",
            MinWidth = 96,
            Style = AppTheme.Style("AccentButtonStyle"),
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        var footer = new Grid
        {
            Style = AppTheme.Style("DialogFooterStyle"),
            Children = { reset, done },
        };
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = "Dashboard items",
            Content = new StackPanel { Children = { list, footer } },
        };
        dialog.Resources["ContentDialogSeparatorThickness"] = new Thickness(0);
        DialogQueue.TrackRootSize(dialog, size => list.MaxHeight = Math.Clamp(size.Height - 240, 200, 440));
        done.Click += (_, _) => DialogQueue.Close(dialog);
        reset.Click += (_, _) =>
        {
            _order.Clear();
            _order.AddRange(_defaults);
            _enabled.Clear();
            foreach (var card in _defaults) _enabled.Add(card.Key);
            Populate(_order);
            LayoutCards();
            SaveCardsPreference();
        };
        await DialogQueue.ShowAsync(dialog);
    }

    private void RefreshProfileUpdatedText()
    {
        if (_profiles.Selected is { HasLastUpdated: true } selected)
        {
            ProfileUpdatedText.Text = selected.LastUpdatedText;
            ProfileUpdatedRow.Visibility = Visibility.Visible;
        }
        else
        {
            ProfileUpdatedRow.Visibility = Visibility.Collapsed;
        }
    }

    private void RefreshProfiles()
    {
        var hasProfiles = _profiles.Items.Count > 0;
        var selected = _profiles.Selected;
        var updating = selected != null && _profiles.IsUpdating(selected.Id);
        EmptyProfiles.Visibility = hasProfiles ? Visibility.Collapsed : Visibility.Visible;
        ProfileBody.Visibility = hasProfiles ? Visibility.Visible : Visibility.Collapsed;
        ProfileName.Text = selected?.Name ?? "Select profile";
        SelectedProfileDetails.Visibility = selected == null ? Visibility.Collapsed : Visibility.Visible;
        if (selected != null)
        {
            ProfileTypeGlyph.Glyph = selected.Glyph;
            ProfileTypeText.Text = selected.IsRemote ? "Remote" : "Local";
            RefreshProfileUpdatedText();
            UpdateProfile.Visibility = selected.CanRefresh ? Visibility.Visible : Visibility.Collapsed;
        }
        UpdateProfileSpinner.IsActive = updating;
        UpdateProfileSpinner.Visibility = updating ? Visibility.Visible : Visibility.Collapsed;
        UpdateProfileGlyph.Visibility = updating ? Visibility.Collapsed : Visibility.Visible;
        Refresh();
    }

    private void Refresh()
    {
        _updating = true;
        var running = _runtime.Running;
        var selected = _profiles.Selected;
        var updatingSelected = selected != null && _profiles.IsUpdating(selected.Id);
        var controlsEnabled = !_runtime.Busy && !updatingSelected;
        AddProfile.IsEnabled = ProfileSelector.IsEnabled = controlsEnabled;
        EditProfile.IsEnabled = ShareProfile.IsEnabled = controlsEnabled;
        UpdateProfile.IsEnabled = controlsEnabled;
        ProxySwitch.IsOn = _runtime.SystemProxy == true;
        if (!running || _pendingMode == _runtime.Mode) _pendingMode = null;
        UpdateModes();
        LayoutCards();
        if (!running)
        {
            _history.Clear();
            ClearCharts();
        }
        ShowStats();
        _updating = false;
    }

    private void UpdateModes()
    {
        var modes = _runtime.Modes;
        var active = _pendingMode ?? _runtime.Mode;
        if (!_renderedModes.AsSpan().SequenceEqual(modes))
        {
            _renderedModes = [.. modes];
            ModePicker.ItemsSource = _renderedModes;
            ModeSegments.Children.Clear();
            ModeSegments.ColumnDefinitions.Clear();
            _modeButtons.Clear();
            double totalWidth = 0;
            for (var i = 0; i < _renderedModes.Length; i++)
            {
                var mode = _renderedModes[i];
                ModeSegments.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var label = new TextBlock
                {
                    Text = mode,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    MaxLines = 1,
                };
                var button = new Button
                {
                    Content = label,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Height = 30,
                    Padding = new Thickness(12, 0, 12, 0),
                    CornerRadius = new CornerRadius(4),
                };
                button.Click += async (_, _) => await SelectModeAsync(mode);
                button.Measure(new Size(double.PositiveInfinity, 30));
                totalWidth += Math.Max(64, button.DesiredSize.Width);
                Grid.SetColumn(button, i);
                ModeSegments.Children.Add(button);
                _modeButtons.Add((button, label));
            }
            _segmentsRequiredWidth = totalWidth + Math.Max(0, _renderedModes.Length - 1) * 3 + 12;
        }
        ModePicker.SelectedItem = active;
        var selectedStyle = (Style)Application.Current.Resources["DefaultButtonStyle"];
        var unselectedStyle = (Style)Application.Current.Resources["SubtleButtonStyle"];
        foreach (var (button, label) in _modeButtons)
        {
            var isSelected = label.Text == active;
            button.Style = isSelected ? selectedStyle : unselectedStyle;
            button.BorderThickness = isSelected ? new Thickness(1) : new Thickness(0);
            label.FontWeight = isSelected ? FontWeights.SemiBold : FontWeights.Normal;
            label.Opacity = isSelected ? 1.0 : 0.72;
        }
        UpdateModeLayout();
    }

    private void UpdateModeLayout()
    {
        var width = ModeContainer.ActualWidth;
        var showSegments = _modeButtons.Count > 0 && (width <= 0 || width >= _segmentsRequiredWidth);
        ModeSegmentsFrame.Visibility = showSegments ? Visibility.Visible : Visibility.Collapsed;
        ModePicker.Visibility = showSegments ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ModeContainerSizeChanged(object sender, SizeChangedEventArgs e) => UpdateModeLayout();

    private void ShowStats()
    {
        var status = _runtime.Status;
        var hasStatus = _runtime.Running && (_history.Count > 0 || status.Goroutines > 0);
        Memory.Text = hasStatus ? Libbox.FormatMemoryBytes(status.Memory) : "…";
        Goroutines.Text = hasStatus ? status.Goroutines.ToString() : "…";
        Inbound.Text = hasStatus ? status.ConnectionsIn.ToString() : "…";
        Outbound.Text = hasStatus ? status.ConnectionsOut.ToString() : "…";
        Upload.Text = status.TrafficAvailable ? Libbox.FormatBytes(status.Uplink) + "/s" : "…";
        Download.Text = status.TrafficAvailable ? Libbox.FormatBytes(status.Downlink) + "/s" : "…";
        UploadTotal.Text = status.TrafficAvailable ? Libbox.FormatBytes(status.UplinkTotal) : "…";
        DownloadTotal.Text = status.TrafficAvailable ? Libbox.FormatBytes(status.DownlinkTotal) : "…";
        DrawCharts();
    }

    private void ClearCharts()
    {
        UploadLine.Points.Clear();
        UploadArea.Points.Clear();
        DownloadLine.Points.Clear();
        DownloadArea.Points.Clear();
    }

    private void DrawCharts()
    {
        if (UploadCard.Visibility == Visibility.Visible) Draw(UploadLine, UploadArea, UploadChart.ActualWidth, UploadChart.ActualHeight, m => m.Uplink);
        if (DownloadCard.Visibility == Visibility.Visible) Draw(DownloadLine, DownloadArea, DownloadChart.ActualWidth, DownloadChart.ActualHeight, m => m.Downlink);
    }

    private void Draw(Polyline line, Polygon area, double width, double height, Func<StatusMessage, long> read)
    {
        if (width <= 1 || height <= 1) return;
        if (_history.Count == 0)
        {
            line.Points.Clear();
            area.Points.Clear();
            return;
        }
        var peak = _history.Max(read);
        line.Opacity = peak == 0 ? 0.25 : 1;
        var max = Math.Max(peak * 1.2, 1d);
        var usableHeight = height - 4;
        var baseline = height - 1;
        var points = new PointCollection();
        var fill = new PointCollection { new(0, height) };
        var index = 60 - _history.Count;
        if (index > 0)
        {
            points.Add(new Point(0, baseline));
            fill.Add(new Point(0, baseline));
            var leadX = (index - 1) * width / 59;
            points.Add(new Point(leadX, baseline));
            fill.Add(new Point(leadX, baseline));
        }
        foreach (var sample in _history)
        {
            var normalized = Math.Clamp(read(sample) / max, 0, 1);
            var point = new Point(index++ * width / 59, baseline - normalized * usableHeight);
            points.Add(point);
            fill.Add(point);
        }
        fill.Add(new Point(width, height));
        line.Points = points;
        area.Points = fill;
    }

    private void AddProfileClick(object sender, RoutedEventArgs e)
    {
        var menu = _profileController.CreateAddMenu();
        menu.Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.BottomEdgeAlignedRight;
        menu.ShowAt(AddProfile);
    }

    private async void ProfileSelectorClick(object sender, RoutedEventArgs e) =>
        await _profileController.ShowPickerAsync();

    private async void EditProfileClick(object sender, RoutedEventArgs e)
    {
        if (_profiles.Selected is { } selected) await _profileController.EditAsync(selected);
    }

    private async void UpdateProfileClick(object sender, RoutedEventArgs e)
    {
        if (_profiles.Selected is not { CanRefresh: true } selected || _profiles.IsUpdating(selected.Id)) return;
        await _profileController.UpdateAsync(selected);
    }

    private void ShareProfileClick(object sender, RoutedEventArgs e)
    {
        if (_profiles.Selected is { } selected) _profileController.CreateShareMenu(selected).ShowAt(ShareProfile);
    }

    private async void ModeChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ModePicker.SelectedItem is string mode) await SelectModeAsync(mode);
    }

    private async Task SelectModeAsync(string mode)
    {
        if (_updating || mode == (_pendingMode ?? _runtime.Mode)) return;
        _pendingMode = mode;
        ModePicker.IsEnabled = false;
        foreach (var (button, _) in _modeButtons) button.IsEnabled = false;
        UpdateModes();
        if (!await _runtime.RunAsync(c => c.SetClashMode(mode)))
        {
            _pendingMode = null;
            Refresh();
        }
        ModePicker.IsEnabled = true;
        foreach (var (button, _) in _modeButtons) button.IsEnabled = true;
    }

    private async void ProxyToggled(object sender, RoutedEventArgs e)
    {
        if (_updating) return;
        ProxySwitch.IsEnabled = false;
        await _runtime.ToggleProxyAsync(ProxySwitch.IsOn);
        Refresh();
        ProxySwitch.IsEnabled = true;
    }
}
