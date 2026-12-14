using System.ComponentModel;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using SagerNet;
using SFW.Services;
using Windows.System;

namespace SFW.Updates;

public sealed partial class UpdateDialog : ContentDialog
{
    private readonly UpdateInfo _info;
    private readonly CancellationToken _closing;
    private bool _busy;
    private bool _focused;

    internal bool Updated { get; private set; }

    internal UpdateDialog(UpdateInfo info, CancellationToken closing)
    {
        _info = info;
        _closing = closing;
        InitializeComponent();
        Title = info.IsPrerelease ? "A new beta release is available" : "A new release is available";
        VersionText.Text = $"Version {info.VersionName}" +
            (info.FileSize > 0 ? $" ({Libbox.FormatBytes(info.FileSize)})" : "");
        if (string.IsNullOrWhiteSpace(info.ReleaseNotes))
        {
            NotesScroll.Visibility = Visibility.Collapsed;
        }
        else
        {
            ReleaseNotes.Render(NotesBlock, info.ReleaseNotes);
        }
        DialogQueue.TrackRootSize(this, size => NotesScroll.MaxHeight = Math.Clamp(size.Height - 300, 80, 360));
    }

    private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        if (!_focused)
        {
            _focused = true;
            UpdateButton.Focus(FocusState.Programmatic);
        }
    }

    private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
    {
        if (!DialogQueue.IsSuspended(this) && _busy)
        {
            args.Cancel = true;
        }
    }

    private void OnViewReleaseClick(object sender, RoutedEventArgs e)
    {
        if (Uri.TryCreate(_info.ReleaseURL, UriKind.Absolute, out var uri))
        {
            _ = Launcher.LaunchUriAsync(uri);
        }
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        if (!_busy) DialogQueue.Close(this);
    }

    private async void OnUpdateClick(object sender, RoutedEventArgs e)
    {
        if (_busy) return;
        SetBusy(true, "Downloading…", indeterminate: true);
        FileStream? installer = null;
        try
        {
            var progress = new Progress<int>(percent =>
            {
                if (!_busy || _closing.IsCancellationRequested) return;
                ProgressBar.IsIndeterminate = false;
                ProgressBar.Value = percent;
            });
            installer = await Task.Run(() => _info.DownloadAsync(progress, _closing), _closing);
            _closing.ThrowIfCancellationRequested();
            var path = installer.Name;

            AutomationProperties.SetName(ProgressBar, "Installing…");
            ProgressBar.IsIndeterminate = true;
            if (!await WindowsService.EnsureRunningAsync())
            {
                SetBusy(false);
                return;
            }
            using var client = Libbox.NewStandaloneCommandClient()!;
            var result = await Task.Run(() => client.InstallUpdate(path), _closing);
            switch (result)
            {
                case Libbox.UpdateStarted:
                    Updated = true;
                    SetBusy(false);
                    DialogQueue.Close(this);
                    return;
                case Libbox.UpdateSignerMismatch:
                case Libbox.UpdateNotNewer:
                    var warning = result == Libbox.UpdateSignerMismatch ? "Signature mismatch" : "Not a newer version";
                    SetBusy(false);
                    var confirmed = false;
                    await DialogQueue.ShowAlertAsync(new AlertState(
                        Title: warning,
                        Message: "Continue installation?",
                        Actions:
                        [
                            new AlertAction("Continue", AlertRole.Destructive, IsDefault: true, Perform: () => confirmed = true),
                            new AlertAction("Cancel", AlertRole.Cancel),
                        ]), XamlRoot);
                    if (!confirmed || _closing.IsCancellationRequested)
                    {
                        return;
                    }
                    SetBusy(true, "Installing…", indeterminate: true);
                    var start = new ProcessStartInfo(path)
                    {
                        UseShellExecute = true,
                        Verb = "runas",
                        Arguments = "--updated --force-run",
                        WorkingDirectory = Path.GetDirectoryName(path)!,
                    };
                    using (var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start the installer."))
                    {
                    }
                    Updated = true;
                    SetBusy(false);
                    DialogQueue.Close(this);
                    return;
                default:
                    throw new InvalidOperationException("The Windows service returned an unknown update result.");
            }
        }
        catch (Win32Exception error) when (error.NativeErrorCode == 1223)
        {
            SetBusy(false);
        }
        catch (OperationCanceledException) when (_closing.IsCancellationRequested)
        {
            SetBusy(false);
        }
        catch (Exception error)
        {
            SetBusy(false);
            if (!_closing.IsCancellationRequested)
            {
                await ErrorDialog.ShowAsync(XamlRoot, "Couldn’t update sing-box", error);
            }
        }
        finally
        {
            installer?.Dispose();
        }
    }

    private void SetBusy(bool busy, string stage = "", bool indeterminate = false)
    {
        _busy = busy;
        UpdateButton.IsEnabled = !busy;
        CancelButton.IsEnabled = !busy;
        ProgressBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        ProgressBar.IsIndeterminate = indeterminate;
        if (!indeterminate) ProgressBar.Value = 0;
        AutomationProperties.SetName(ProgressBar, stage);
    }
}
