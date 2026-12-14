using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Services;

namespace SFW.Settings;

public sealed partial class SettingsPage
{
    private bool _loadingSecurity;
    private bool _securityEnabled;

    private void InitializeCoreSettings()
    {
        DisableWarnings.IsOn = _preferences.Read("disable-deprecated-warnings") == "true";
        DisableWarnings.Toggled += (_, _) =>
        {
            _preferences.Write("disable-deprecated-warnings", DisableWarnings.IsOn);
            DeprecationPreferenceChanged?.Invoke();
        };
    }

    private async Task RefreshCacheAsync()
    {
        try
        {
            var bytes = await Task.Run(() =>
            {
                var folder = new DirectoryInfo(Preferences.CacheDirectory);
                if (!folder.Exists) return 0L;
                return folder.EnumerateFiles("*", new EnumerationOptions
                {
                    RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint,
                }).Sum(file => file.Length);
            });
            CacheSize.Text = Libbox.FormatMemoryBytes(bytes);
            ClearCacheCard.Visibility = bytes > 0 ? Visibility.Visible : Visibility.Collapsed;
            ClearCacheCard.IsEnabled = true;
        }
        catch (Exception error)
        {
            ClearCacheCard.Visibility = Visibility.Collapsed;
            CacheSize.Text = "";
            await ErrorDialog.ShowAsync(XamlRoot, "Failed to read cache size", error);
        }
    }

    private async void ClearCache(object sender, RoutedEventArgs e)
    {
        ClearCacheCard.IsEnabled = false;
        CacheSize.Text = "";
        try { await Task.Run(() => Directory.Delete(Preferences.CacheDirectory, true)); }
        catch (DirectoryNotFoundException) { }
        catch (Exception error) { Error?.Invoke(error.Message); }
        await RefreshCacheAsync();
    }

    private async Task RefreshStorageAsync()
    {
        SecuritySection.Visibility = Visibility.Collapsed;
        WorkingSize.ClearValue(TextBlock.ForegroundProperty);
        WorkingSize.Text = "";
        WorkingSizeSpinner.IsActive = true;
        WorkingSizeSpinner.Visibility = Visibility.Visible;
        ClearWorkingCard.IsEnabled = false;
        if (!WindowsService.IsRunning)
        {
            SetWorkingUnavailable();
            return;
        }
        try
        {
            var (working, security) = await Task.Run(() =>
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                return (client.GetWorkingDirectory(), client.GetSecuritySettings());
            });
            WorkingSizeSpinner.IsActive = false;
            WorkingSizeSpinner.Visibility = Visibility.Collapsed;
            WorkingSize.Text = Libbox.FormatMemoryBytes(working.Size);
            ClearWorkingCard.IsEnabled = true;
            SecuritySection.Visibility = security.Available ? Visibility.Visible : Visibility.Collapsed;
            _loadingSecurity = true;
            InsecureMode.IsOn = _securityEnabled = security.InsecureModeEnabled;
            _loadingSecurity = false;
        }
        catch (Exception error)
        {
            SetWorkingUnavailable();
            await ErrorDialog.ShowAsync(XamlRoot, "Failed to load core settings", error);
        }
    }

    private void SetWorkingUnavailable()
    {
        WorkingSizeSpinner.IsActive = false;
        WorkingSizeSpinner.Visibility = Visibility.Collapsed;
        WorkingSize.Text = "Unavailable";
        WorkingSize.Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];
    }

    private async void ChangeSecurity(object sender, RoutedEventArgs e)
    {
        if (_loadingSecurity || InsecureMode.IsOn == _securityEnabled) return;
        InsecureMode.IsEnabled = false;
        try
        {
            if (InsecureMode.IsOn) await WindowsService.EnableInsecureModeAsync();
            else await Task.Run(() =>
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                client.SetInsecureModeEnabled(false);
            });
        }
        catch (Exception error)
        {
            InsecureMode.IsOn = _securityEnabled;
            Error?.Invoke(error.Message);
        }
        finally
        {
            await RefreshStorageAsync();
            InsecureMode.IsEnabled = true;
        }
    }

    private async void ClearWorking(object sender, RoutedEventArgs e)
    {
        var running = _runtime.Local.Running || _runtime.Local.Busy;
        if (running)
        {
            var confirmed = false;
            await DialogQueue.ShowAlertAsync(new AlertState(
                Title: "Service is running",
                Message: "The service must be stopped before destroying the working directory.",
                Actions:
                [
                    new AlertAction("Stop service and continue", AlertRole.Destructive, IsDefault: true, Perform: () => confirmed = true),
                    new AlertAction("Cancel", AlertRole.Cancel),
                ]), XamlRoot);
            if (!confirmed) return;
        }
        ClearWorkingCard.IsEnabled = false;
        try
        {
            await Task.Run(() =>
            {
                using var client = Libbox.NewStandaloneCommandClient()!;
                if (running) client.ServiceClose();
                client.DestroyWorkingDirectory();
            });
        }
        catch (Exception error) { Error?.Invoke(error.Message); }
        finally { await RefreshStorageAsync(); }
    }
}
