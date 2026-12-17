using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using SagerNet;
using SFW.Profiles;
using SFW.Services;
using SFW.Settings;

namespace SFW.Tray;

internal sealed partial class TrayMenu
{
    private readonly RuntimeController _runtime;
    private readonly ProfileStore _profiles;
    private readonly Preferences _preferences;
    private readonly Action _open;
    private readonly Action _toggleService;
    private readonly Action<RemoteServer?> _selectServer;
    private readonly Action _quit;
    private bool _refreshPending;

    internal TrayMenu(RuntimeController runtime, ProfileStore profiles, Preferences preferences, Action open,
        Action toggleService, Action<RemoteServer?> selectServer, Action quit)
    {
        _runtime = runtime;
        _profiles = profiles;
        _preferences = preferences;
        _open = open;
        _toggleService = toggleService;
        _selectServer = selectServer;
        _quit = quit;
    }

    private void Refresh()
    {
        if (_refreshPending || _host is not { } host) return;
        _refreshPending = true;
        host.DispatcherQueue.TryEnqueue(() =>
        {
            if (_host != host) return;
            _refreshPending = false;
            for (var i = 0; i < _levels.Count; i++) _levels[i].Refresh();
        });
    }

    private void MainMenu(Level level)
    {
        var updateHeader = Header(level);
        var section = new MenuFlyoutSeparator();
        level.Items.Add(section);
        var groups = Branch(level, "Groups", GroupsMenu, AppIcons.Layer);
        var profiles = Branch(level, "Profiles", ProfilesMenu, AppIcons.Document);
        level.Items.Add(new MenuFlyoutSeparator());
        level.Items.Add(Item("Open", AppIcons.Open, _open, closeOnInvoke: true));
        level.Items.Add(Item("Quit", AppIcons.Power, _quit, closeOnInvoke: true));
        level.Update = () =>
        {
            updateHeader();
            var hasGroups = _runtime.Client != null && _runtime.Groups.Any(group => group.Selectable);
            groups.Visibility = hasGroups || IsExpanded(groups) ? Visibility.Visible : Visibility.Collapsed;
            groups.IsEnabled = hasGroups;
            profiles.Visibility = _runtime.Remote == null ? Visibility.Visible : Visibility.Collapsed;
            section.Visibility = groups.Visibility == Visibility.Visible || profiles.Visibility == Visibility.Visible
                ? Visibility.Visible : Visibility.Collapsed;
        };
    }

    private Action Header(Level level)
    {
        var updating = false;
        var service = new ToggleSwitch { Style = AppTheme.Style("SettingsToggleSwitchStyle"), HorizontalAlignment = HorizontalAlignment.Right };
        AutomationProperties.SetName(service, "Service");
        service.Toggled += (_, _) =>
        {
            if (!updating) _toggleService();
        };
        var connecting = new ProgressRing { Width = 16, Height = 16, HorizontalAlignment = HorizontalAlignment.Right };
        var content = new Grid
        {
            Padding = new Thickness(15, 2, 15, 2),
            MinWidth = Math.Min(240, level.Presenter.MaxWidth - 2),
            MinHeight = 40,
            ColumnDefinitions = { new ColumnDefinition(), new ColumnDefinition { Width = GridLength.Auto } },
        };
        var title = new TextBlock
        {
            Style = AppTheme.Style("BodyStrongTextBlockStyle"),
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis,
        };
        Button? device = null;
        if (_runtime.Remote != null || _preferences.Servers.Count > 0)
        {
            var glyph = AppIcons.Create(AppIcons.ChevronUpDown, 12);
            glyph.Style = AppTheme.Style("TrayMenuDeviceGlyphStyle");
            Grid.SetColumn(glyph, 1);
            var label = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(), new ColumnDefinition { Width = GridLength.Auto } },
                ColumnSpacing = 6,
                Children = { title, glyph },
            };
            device = new Button { Style = AppTheme.Style("TrayMenuHeaderButtonStyle"), Content = label };
            AutomationProperties.SetName(device, "Remote control");
            device.Click += (_, _) => Expand(level, device, ServersMenu, device.FocusState == FocusState.Keyboard);
            content.Padding = new Thickness(4, 2, 4, 2);
            content.Children.Add(device);
            service.Margin = new Thickness(12, 0, -1, 0);
            connecting.Margin = new Thickness(12, 0, 11, 0);
        }
        else
        {
            title.Text = "sing-box";
            content.Children.Add(title);
            service.Margin = new Thickness(12, 0, -12, 0);
            connecting.Margin = new Thickness(12, 0, 0, 0);
        }
        Grid.SetColumn(service, 1);
        Grid.SetColumn(connecting, 1);
        content.Children.Add(service);
        content.Children.Add(connecting);
        level.Items.Add(new MenuFlyoutSeparator { Style = AppTheme.Style("TrayMenuHeaderStyle"), Tag = content });
        return () =>
        {
            var remote = _runtime.Remote;
            var local = _runtime.Local;
            var on = local.Running || local.Busy;
            var waiting = _runtime.Phase == ServicePhase.Connecting;
            if (device != null)
            {
                title.Text = remote?.DisplayName ?? "This PC";
                device.IsEnabled = remote != null || !local.Busy;
            }
            updating = true;
            service.IsOn = on;
            updating = false;
            service.IsEnabled = local.LocalServiceAvailable && !local.Busy && (on || _profiles.Selected != null);
            service.Visibility = remote != null || waiting ? Visibility.Collapsed : Visibility.Visible;
            connecting.IsActive = waiting;
            connecting.Visibility = waiting ? Visibility.Visible : Visibility.Collapsed;
        };
    }

    private void ServersMenu(Level level)
    {
        var servers = _preferences.Servers.Prepend<RemoteServer?>(null).ToArray();
        foreach (var server in servers)
            level.Items.Add(Radio(server?.DisplayName ?? "This PC", "tray-servers", _ => _selectServer(server)));
        level.Update = () =>
        {
            for (var i = 0; i < servers.Length; i++)
                ((RadioMenuFlyoutItem)level.Items[i]).IsChecked = servers[i]?.Id == _runtime.Remote?.Id;
        };
    }

    private void ProfilesMenu(Level level)
    {
        Profile[]? profiles = null;
        level.Update = () =>
        {
            if (profiles == null || !_profiles.Items.SequenceEqual(profiles))
            {
                profiles = _profiles.Items.ToArray();
                level.ResetRows(0);
                foreach (var profile in profiles)
                    level.Items.Add(Radio(profile.Name, "tray-profiles", _ => _profiles.Select(profile.Id)));
                if (profiles.Length == 0) level.Items.Add(new MenuFlyoutItem { Text = "Empty profiles", IsEnabled = false });
            }
            for (var i = 0; i < profiles.Length; i++)
                ((RadioMenuFlyoutItem)level.Items[i]).IsChecked = profiles[i].Id == _profiles.Selected?.Id;
        };
    }

    private void GroupsMenu(Level level)
    {
        level.Items.Add(Item("URLTest All", AppIcons.TopSpeed, () =>
        {
            foreach (var group in _runtime.Groups)
            {
                if (group.Selectable) _ = _runtime.RunAsync(c => c.URLTest(group.Tag));
            }
        }));
        level.Items.Add(Item("Close All Connections", AppIcons.Dismiss, () => _ = _runtime.RunAsync(c => c.CloseConnections())));
        level.Items.Add(new MenuFlyoutSeparator());
        string[] tags = [];
        level.Update = () =>
        {
            var groups = _runtime.Groups.Where(group => group.Selectable).Select(group => group.Tag);
            level.Presenter.IsEnabled = _runtime.Client != null && groups.Any();
            if (!level.Presenter.IsEnabled || groups.SequenceEqual(tags)) return;
            tags = groups.ToArray();
            var active = level.Items.OfType<MenuFlyoutItem>().FirstOrDefault(IsExpanded);
            if (active != null && !tags.Contains(active.Text)) CloseFrom(_levels.IndexOf(level) + 1);
            level.ResetRows(3);
            foreach (var tag in tags)
            {
                if (active?.Text == tag) level.Items.Add(active);
                else Branch(level, tag, child => GroupMenu(child, tag));
            }
        };
    }

    private void GroupMenu(Level level, string tag)
    {
        OutboundGroup group = default;
        string? pending = null;
        async void Select(string outbound)
        {
            if ((pending ?? group.Selected) == outbound) return;
            var previous = pending;
            pending = outbound;
            if (!await _runtime.RunAsync(c => c.SelectOutbound(tag, outbound)) && pending == outbound)
            {
                pending = previous;
                Refresh();
            }
        }

        level.Items.Add(Item("URLTest", AppIcons.TopSpeed, () => _ = _runtime.RunAsync(c => c.URLTest(tag))));
        level.Items.Add(new MenuFlyoutSeparator());
        level.Update = () =>
        {
            group = _runtime.Groups.FirstOrDefault(g => g.Tag == tag);
            level.Presenter.IsEnabled = _runtime.Client != null && group.Selectable;
            if (!level.Presenter.IsEnabled) return;
            if (pending == group.Selected) pending = null;
            var items = group.Items ?? [];
            if (items.Length != level.Items.Count - 2)
            {
                level.ResetRows(2);
                foreach (var item in items) level.Items.Add(Radio(item.Tag, "tray-group:" + tag, Select));
            }
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var radio = (RadioMenuFlyoutItem)level.Items[i + 2];
                radio.Text = item.Tag;
                radio.IsChecked = item.Tag == (pending ?? group.Selected);
                // WinUI only checks for accelerator text when it binds the items source.
                radio.KeyboardAcceleratorTextOverride = item.URLTestDelay > 0 ? $"{item.URLTestDelay}ms" : "\u200B";
            }
        };
    }

    private MenuFlyoutItem Item(string text, string glyph, Action click, bool closeOnInvoke = false)
    {
        var item = new MenuFlyoutItem { Text = text, Icon = AppIcons.Create(glyph) };
        item.Click += OnInvoke(click, closeOnInvoke);
        return item;
    }

    private RadioMenuFlyoutItem Radio(string text, string group, Action<string> select, bool closeOnInvoke = false)
    {
        var item = new RadioMenuFlyoutItem { Text = text, GroupName = group };
        item.Click += OnInvoke(() => select(item.Text), closeOnInvoke);
        return item;
    }

    private RoutedEventHandler OnInvoke(Action click, bool closeOnInvoke) => (_, _) =>
    {
        if (closeOnInvoke) Hide();
        click();
    };
}
