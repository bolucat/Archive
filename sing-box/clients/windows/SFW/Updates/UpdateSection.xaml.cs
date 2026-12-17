using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SFW.Services;
using SFW.Settings;

namespace SFW.Updates;

public sealed partial class UpdateSection : UserControl, IDisposable
{
    private readonly Preferences _preferences;
    private readonly RuntimeController _runtime;
    private readonly FrameworkElement _root;
    private readonly Action _quit;
    private readonly Action<Action> _whenLoaded;
    private readonly Func<Func<Task>, Task> _present;
    private readonly CancellationTokenSource _closing = new();
    private UpdateInfo? _info;
    private string _token;
    private bool _started;
    private bool _checking;
    private bool Beta => Channel.SelectedIndex == 1;

    internal UpdateSection(Preferences preferences, RuntimeController runtime, FrameworkElement root, Action quit, Action<Action> whenLoaded, Func<Func<Task>, Task> present)
    {
        InitializeComponent();
        _preferences = preferences;
        _runtime = runtime;
        _root = root;
        _quit = quit;
        _whenLoaded = whenLoaded;
        _present = present;
        _token = preferences.Read("github_token");
        Channel.SelectedIndex = preferences.Read("update_track", UpdateInfo.Prerelease ? "beta" : "stable") == "beta" ? 1 : 0;
        Channel.SelectionChanged += (_, _) =>
        {
            preferences.Write("update_track", Beta ? "beta" : "stable");
            if (_info != null && !_info.AppliesTo(Beta)) SetUpdate(null);
        };
        Automatic.IsOn = preferences.Read("check_update_enabled") == "true";
        Automatic.Toggled += (_, _) =>
        {
            preferences.Write("check_update_enabled", Automatic.IsOn);
            preferences.Write("update_check_prompted", true);
        };
        var cached = preferences.Read("cached_update_info");
        if (cached.Length == 0) return;
        UpdateInfo? info;
        try { info = JsonSerializer.Deserialize(cached, UpdateJson.Default.UpdateInfo); }
        catch (JsonException) { info = null; }
        if (info != null && info.AppliesTo(Beta)) Display(info);
        else SetUpdate(null);
    }

    private void Display(UpdateInfo? info)
    {
        _info = info;
        Available.Visibility = info == null ? Visibility.Collapsed : Visibility.Visible;
        AvailableVersion.Text = info == null ? "" : $"v{info.VersionName}";
    }

    private void SetUpdate(UpdateInfo? info)
    {
        _preferences.Write("cached_update_info", info == null ? null : JsonSerializer.Serialize(info, UpdateJson.Default.UpdateInfo));
        if (info == null) _preferences.Write("last_shown_update_version", null);
        Display(info);
    }

    internal async Task StartupAsync()
    {
        if (_started) return;
        _started = true;
        if (_preferences.Read("update_check_prompted") != "true") _whenLoaded(() => _ = PromptAsync());
        else await CheckAutomaticallyAsync();
    }

    private async Task PromptAsync()
    {
        try
        {
            var enable = false;
            await DialogQueue.ShowAlertAsync(new AlertState(
                Title: "Check for updates automatically?",
                Actions:
                [
                    new AlertAction("Don’t check", AlertRole.Cancel),
                    new AlertAction("Check automatically", IsDefault: true, Perform: () => enable = true),
                ]), _root.XamlRoot);
            if (_closing.IsCancellationRequested) return;
            if (Automatic.IsOn == enable) _preferences.Write("update_check_prompted", true);
            else Automatic.IsOn = enable;
        }
        catch (Exception error)
        {
            if (!_closing.IsCancellationRequested) await ErrorDialog.ShowAsync(_root.XamlRoot, "Couldn’t check for updates", error);
            return;
        }
        await CheckAutomaticallyAsync();
    }

    private async Task CheckAutomaticallyAsync()
    {
        if (!Automatic.IsOn) return;
        try
        {
            if (_info is { } cached && _preferences.Read("last_shown_update_version") != cached.VersionName)
                await _present(() => ShowUpdateAsync(cached));
            if (!_closing.IsCancellationRequested) await CheckAsync(automatic: true, showErrors: false);
        }
        catch (Exception error)
        {
            if (!_closing.IsCancellationRequested) await ErrorDialog.ShowAsync(_root.XamlRoot, "Couldn’t check for updates", error);
        }
    }

    private async void EditTokenClick(object sender, RoutedEventArgs args)
    {
        if (_checking) return;
        var input = new PasswordBox { Password = _token, PlaceholderText = "Get higher GitHub API rate limits" };
        var dialog = new ContentDialog
        {
            XamlRoot = _root.XamlRoot,
            Title = "GitHub token",
            Content = input,
            PrimaryButtonText = "Save",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
        };
        if (await DialogQueue.ShowAsync(dialog) != ContentDialogResult.Primary || _closing.IsCancellationRequested) return;
        _token = input.Password.ReplaceLineEndings("").Trim();
        _preferences.Write("github_token", _token.Length > 0 ? _token : null);
    }

    private async void CheckClick(object sender, RoutedEventArgs args) => await CheckAsync(automatic: false, showErrors: true);

    private async void ForceCheckClick(object sender, RoutedEventArgs args) => await CheckAsync(automatic: false, showErrors: true, force: true);

    private async Task CheckAsync(bool automatic, bool showErrors, bool force = false)
    {
        if (_checking) return;
        _checking = true;
        CheckCard.IsBusy = true;
        CheckCard.Header = "Checking…";
        CheckCard.IsEnabled = ForceCheckItem.IsEnabled = Available.IsEnabled = TokenCard.IsEnabled = false;
        try
        {
            var beta = Beta;
            var info = await UpdateInfo.CheckAsync(beta, _token, _closing.Token, force);
            if (_closing.IsCancellationRequested || beta != Beta || (automatic && !Automatic.IsOn)) return;
            SetUpdate(info);
            if (info == null)
            {
                if (!automatic)
                {
                    await DialogQueue.ShowAlertAsync(new AlertState("You’re up to date"), _root.XamlRoot);
                }
                return;
            }
            if (!automatic) await ShowUpdateAsync(info);
            else if (_preferences.Read("last_shown_update_version") != info.VersionName) await _present(() => ShowUpdateAsync(info));
        }
        catch (Exception error)
        {
            if (showErrors && !_closing.IsCancellationRequested)
                await ErrorDialog.ShowAsync(_root.XamlRoot, "Couldn’t check for updates", error);
        }
        finally
        {
            _checking = false;
            CheckCard.IsBusy = false;
            CheckCard.Header = "Check for updates";
            CheckCard.IsEnabled = ForceCheckItem.IsEnabled = Available.IsEnabled = TokenCard.IsEnabled = true;
        }
    }

    private async void ViewClick(object sender, RoutedEventArgs args)
    {
        if (_info != null) await ShowUpdateAsync(_info);
    }

    private async Task ShowUpdateAsync(UpdateInfo info)
    {
        var dialog = new UpdateDialog(info, _runtime, _closing.Token) { XamlRoot = _root.XamlRoot };
        dialog.Opened += (_, _) => _preferences.Write("last_shown_update_version", info.VersionName);
        await DialogQueue.ShowAsync(dialog);
        if (dialog.Updated) _quit();
    }

    public void Dispose()
    {
        _closing.Cancel();
        _closing.Dispose();
    }
}
