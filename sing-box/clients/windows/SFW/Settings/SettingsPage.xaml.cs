using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Win32;
using SagerNet;
using SFW.Services;
using Windows.System;

namespace SFW.Settings;

public sealed partial class SettingsPage : UserControl
{
    private enum Subpage
    {
        Root,
        App,
        GhosttyConfig,
        GhosttyLightTheme,
        GhosttyDarkTheme,
        GhosttyLightCustom,
        GhosttyDarkCustom,
        GhosttyFont,
        Core,
        RemoteControl,
    }

    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private static readonly string[] Themes = ["auto", "light", "dark"];
    private static readonly string Executable = $"\"{Environment.ProcessPath}\"";
    private readonly Preferences _preferences;
    private readonly RuntimeController _runtime;
    private Subpage _current = Subpage.Root;

    internal event Action? NavigationChanged;
    internal event Action? ThemeChanged;
    internal event Action<bool>? TrayVisibilityChanged;
    internal event Action? ServersChanged;
    internal event Action? DeprecationPreferenceChanged;
    internal event Action<string>? Error;

    internal bool CanGoBack => _current != Subpage.Root;

    internal string[] Breadcrumbs => _current switch
    {
        Subpage.App => ["App"],
        Subpage.GhosttyConfig => ["App", "Ghostty configuration"],
        Subpage.GhosttyLightTheme => ["App", "Ghostty configuration", "Light theme"],
        Subpage.GhosttyDarkTheme => ["App", "Ghostty configuration", "Dark theme"],
        Subpage.GhosttyLightCustom => ["App", "Ghostty configuration", "Light custom configuration"],
        Subpage.GhosttyDarkCustom => ["App", "Ghostty configuration", "Dark custom configuration"],
        Subpage.GhosttyFont => ["App", "Ghostty configuration", "Font"],
        Subpage.Core => ["Core"],
        Subpage.RemoteControl => ["Remote control"],
        _ => [],
    };

    internal FrameworkElement? Actions => _current switch
    {
        Subpage.GhosttyLightCustom or Subpage.GhosttyDarkCustom => _ghosttyCustomActions,
        _ => null,
    };

    internal SettingsPage(Preferences preferences, RuntimeController runtime, UserControl updates)
    {
        InitializeComponent();
        _preferences = preferences;
        _runtime = runtime;
        UpdatesSlot.Content = updates;
        InitializeCoreSettings();
        InitializeTerminalSettings();
        CoreVersion.Text = Libbox.Version();
        WarningOptions.Visibility = CoreVersion.Text.Contains('-') ? Visibility.Visible : Visibility.Collapsed;

        Theme.SelectedIndex = Math.Max(0, Array.IndexOf(Themes, preferences.Read("theme")));
        Theme.SelectionChanged += (_, _) =>
        {
            if (Theme.SelectedIndex < 0) return;
            preferences.Write("theme", Themes[Theme.SelectedIndex]);
            ThemeChanged?.Invoke();
        };

        TraySwitch.IsOn = preferences.Read("tray_enabled", "true") == "true";
        BackgroundSwitch.IsOn = preferences.Read("tray_in_background", "true") == "true";
        UpdateTrayOptionVisibility();
        TraySwitch.Toggled += (_, _) =>
        {
            preferences.Write("tray_enabled", TraySwitch.IsOn);
            UpdateTrayOptionVisibility();
            TrayVisibilityChanged?.Invoke(TraySwitch.IsOn);
        };
        BackgroundSwitch.Toggled += (_, _) => preferences.Write("tray_in_background", BackgroundSwitch.IsOn);
        Login.Toggled += ChangeLogin;

        runtime.ServerChanged += UpdateCoreVisibility;
        runtime.LocalServiceChanged += () =>
        {
            if (_current == Subpage.Core) _ = RefreshStorageAsync();
        };
        UpdateCoreVisibility();
    }

    private static bool IsGhosttySubpage(Subpage page) => page is
        Subpage.GhosttyConfig or Subpage.GhosttyLightTheme or Subpage.GhosttyDarkTheme
        or Subpage.GhosttyLightCustom or Subpage.GhosttyDarkCustom or Subpage.GhosttyFont;

    private static bool IsGhosttyChildSubpage(Subpage page) => page is
        Subpage.GhosttyLightTheme or Subpage.GhosttyDarkTheme
        or Subpage.GhosttyLightCustom or Subpage.GhosttyDarkCustom or Subpage.GhosttyFont;

    internal void GoBack() => NavigateTo(_current switch
    {
        Subpage.GhosttyLightTheme or Subpage.GhosttyDarkTheme
            or Subpage.GhosttyLightCustom or Subpage.GhosttyDarkCustom
            or Subpage.GhosttyFont => Subpage.GhosttyConfig,
        Subpage.GhosttyConfig => Subpage.App,
        _ => Subpage.Root,
    });

    internal void GoBackTo(int index)
    {
        if (index == 0) NavigateTo(Subpage.Root);
        else if (index == 1 && IsGhosttySubpage(_current)) NavigateTo(Subpage.App);
        else if (index == 2 && IsGhosttyChildSubpage(_current)) NavigateTo(Subpage.GhosttyConfig);
    }

    internal void ShowServers() => NavigateTo(Subpage.RemoteControl);

    private void OpenApp(object sender, RoutedEventArgs e) => NavigateTo(Subpage.App);
    private void OpenCore(object sender, RoutedEventArgs e) => NavigateTo(Subpage.Core);
    private void OpenRemoteControl(object sender, RoutedEventArgs e) => NavigateTo(Subpage.RemoteControl);

    private void NavigateTo(Subpage target)
    {
        if (_current == target) return;
        if (_current is Subpage.GhosttyLightCustom or Subpage.GhosttyDarkCustom)
            FlushPendingGhosttyCustomSave();
        _current = target;
        RootView.Visibility = target == Subpage.Root ? Visibility.Visible : Visibility.Collapsed;
        AppView.Visibility = target == Subpage.App ? Visibility.Visible : Visibility.Collapsed;
        CoreView.Visibility = target == Subpage.Core ? Visibility.Visible : Visibility.Collapsed;
        RemoteControlView.Visibility = target == Subpage.RemoteControl ? Visibility.Visible : Visibility.Collapsed;
        GhosttyConfigView.Visibility = target == Subpage.GhosttyConfig ? Visibility.Visible : Visibility.Collapsed;
        GhosttyPickerView.Visibility = target is Subpage.GhosttyLightTheme or Subpage.GhosttyDarkTheme or Subpage.GhosttyFont
            ? Visibility.Visible : Visibility.Collapsed;
        GhosttyCustomView.Visibility = target is Subpage.GhosttyLightCustom or Subpage.GhosttyDarkCustom
            ? Visibility.Visible : Visibility.Collapsed;
        ScrollViewer? activeScroll = target switch
        {
            Subpage.Root => RootView,
            Subpage.App => AppView,
            Subpage.Core => CoreView,
            Subpage.RemoteControl => RemoteControlView,
            Subpage.GhosttyConfig => GhosttyConfigView,
            _ => null,
        };
        activeScroll?.ChangeView(null, 0, null, true);
        switch (target)
        {
            case Subpage.App:
                RefreshSystemIntegrations();
                _ = RefreshCacheAsync();
                break;
            case Subpage.Core:
                _ = RefreshStorageAsync();
                break;
            case Subpage.RemoteControl:
                RefreshServers();
                break;
            case Subpage.GhosttyConfig:
                SyncGhosttyConfig();
                break;
            case Subpage.GhosttyLightTheme or Subpage.GhosttyDarkTheme or Subpage.GhosttyFont:
                PrepareGhosttyPicker(target);
                break;
            case Subpage.GhosttyLightCustom or Subpage.GhosttyDarkCustom:
                PrepareGhosttyCustomEditor(dark: target == Subpage.GhosttyDarkCustom);
                break;
        }
        NavigationChanged?.Invoke();
    }

    private void UpdateTrayOptionVisibility() =>
        BackgroundCard.Visibility = TraySwitch.IsOn ? Visibility.Visible : Visibility.Collapsed;

    private void RefreshSystemIntegrations()
    {
        try
        {
            Login.Toggled -= ChangeLogin;
            using var run = Registry.CurrentUser.OpenSubKey(RunKey);
            Login.IsOn = string.Equals(run?.GetValue("SFW") as string, Executable + " --start-at-login", StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception error) { Error?.Invoke(error.Message); }
        finally { Login.Toggled += ChangeLogin; }
    }

    private void UpdateCoreVisibility()
    {
        var local = _runtime.Remote == null;
        CoreNavCard.Visibility = local ? Visibility.Visible : Visibility.Collapsed;
        if (!local && _current == Subpage.Core) NavigateTo(Subpage.Root);
    }

    private void ChangeLogin(object sender, RoutedEventArgs e)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (Login.IsOn) key.SetValue("SFW", Executable + " --start-at-login");
            else key.DeleteValue("SFW", false);
        }
        catch (Exception error)
        {
            Login.Toggled -= ChangeLogin;
            Login.IsOn = !Login.IsOn;
            Login.Toggled += ChangeLogin;
            Error?.Invoke(error.Message);
        }
    }

    private void CopyCoreVersion(object sender, RoutedEventArgs e) => AlertState.CopyToClipboard(CoreVersion.Text);

    private void OpenDocumentation(object sender, RoutedEventArgs e) => OpenUri("https://sing-box.sagernet.org/en/docs/");
    private void OpenChangelog(object sender, RoutedEventArgs e) => OpenUri("https://sing-box.sagernet.org/en/docs/changelog/");
    private void OpenConfiguration(object sender, RoutedEventArgs e) => OpenUri("https://sing-box.sagernet.org/en/docs/configuration/");
    private void OpenSourceCode(object sender, RoutedEventArgs e) => OpenUri("https://github.com/SagerNet/sing-box");
    private void OpenReleases(object sender, RoutedEventArgs e) => OpenUri("https://github.com/SagerNet/sing-box/releases");

    private static void OpenUri(string url) => _ = Launcher.LaunchUriAsync(new Uri(url));

    private async void AddServer(object sender, RoutedEventArgs e) => await EditAsync(null);

    private void RefreshServers()
    {
        ServerGroup.Items.Clear();
        if (_preferences.Servers.Count == 0)
        {
            ServerGroup.Items.Add(new SettingsCard
            {
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Content = new TextBlock
                {
                    Text = "No servers",
                    Style = AppTheme.Style("SettingsValueTextStyle"),
                },
            });
            return;
        }
        var cardStyle = AppTheme.Style("SettingsNavigationCardStyle");
        foreach (var server in _preferences.Servers)
        {
            var card = new SettingsCard
            {
                Style = cardStyle,
                Header = server.DisplayName,
                Description = string.IsNullOrWhiteSpace(server.Name) ? null : server.Url,
            };
            card.Click += async (_, _) => await EditAsync(server);
            ServerGroup.Items.Add(card);
        }
    }

    private async Task EditAsync(RemoteServer? previous)
    {
        var dialog = new RemoteServerDialog(previous) { XamlRoot = XamlRoot };
        await DialogQueue.ShowAsync(dialog);
        if (dialog.Action == RemoteServerDialog.Outcome.None) return;
        try
        {
            if (dialog.Action == RemoteServerDialog.Outcome.Delete)
            {
                _preferences.Delete(previous!);
                if (_runtime.Remote == previous) _runtime.Select(null);
            }
            else if (dialog.ResultServer is { } server)
            {
                _preferences.Save(server);
                if (previous != null && _runtime.Remote == previous) _runtime.Select(server);
            }
            RefreshServers();
            ServersChanged?.Invoke();
        }
        catch (Exception error) { Error?.Invoke(error.Message); }
    }
}
