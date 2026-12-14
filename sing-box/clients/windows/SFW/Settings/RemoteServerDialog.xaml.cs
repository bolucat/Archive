using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using Windows.System;

namespace SFW.Settings;

public sealed partial class RemoteServerDialog : ContentDialog, IDisposable
{
    internal enum Outcome
    {
        None,
        Save,
        Delete,
    }

    private readonly RemoteServer? _previous;
    private readonly string _id;
    private CancellationTokenSource? _pending;
    private bool _hasOpened;

    internal Outcome Action { get; private set; }
    internal RemoteServer? ResultServer { get; private set; }

    internal RemoteServerDialog(RemoteServer? previous)
    {
        _previous = previous;
        _id = previous?.Id ?? Guid.NewGuid().ToString();
        InitializeComponent();
        Title = previous == null ? "New server" : "Edit server";
        NameBox.Text = previous?.Name ?? "";
        UrlBox.Text = previous?.Url ?? "";
        SecretBox.Password = previous?.Secret ?? "";
        if (previous != null) DeleteButton.Visibility = Visibility.Visible;
        Validate(immediate: true);
    }

    private RemoteServer Current() => new(_id, NameBox.Text.Trim(), RemoteServer.NormalizeUrl(UrlBox.Text), SecretBox.Password);

    private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        if (!_hasOpened)
        {
            _hasOpened = true;
            if (_previous == null) UrlBox.Focus(FocusState.Programmatic);
            else NameBox.Focus(FocusState.Programmatic);
        }
    }

    private void OnInputChanged(object sender, TextChangedEventArgs e) => Validate();

    private void OnPasswordChanged(object sender, RoutedEventArgs e) => Validate();

    private void OnFieldKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter || !SaveButton.IsEnabled) return;
        e.Handled = true;
        Save();
    }

    private void OnSaveClick(object sender, RoutedEventArgs e) => Save();

    private void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        Action = Outcome.Delete;
        DialogQueue.Close(this);
    }

    private void OnCancelClick(object sender, RoutedEventArgs e) => DialogQueue.Close(this);

    private void Save()
    {
        if (!SaveButton.IsEnabled) return;
        ResultServer = Current();
        Action = Outcome.Save;
        DialogQueue.Close(this);
    }

    private async void Validate(bool immediate = false)
    {
        _pending?.Cancel();
        _pending = null;
        var server = Current();
        var valid = server.Url.Length != 0 &&
            (!server.Url.Contains("://") || server.Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) &&
            Uri.TryCreate(server.ConnectUrl, UriKind.Absolute, out var uri) &&
            uri.Scheme is "http" or "https" && uri.Host.Length > 0 && uri.UserInfo.Length == 0;
        SaveButton.IsEnabled = valid;
        if (!valid)
        {
            SetStatus(null);
            return;
        }
        if (_previous != null && _previous.Secret.Length != 0 && _previous.Secret == server.Secret &&
            !string.Equals(_previous.ConnectUrl, server.ConnectUrl, StringComparison.OrdinalIgnoreCase))
        {
            SetStatus(null);
            return;
        }
        using var check = new CancellationTokenSource();
        _pending = check;
        SetStatus("Checking…", "TextFillColorSecondaryBrush", probing: true);
        try
        {
            if (!immediate) await Task.Delay(300, check.Token);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(check.Token);
            timeout.CancelAfter(TimeSpan.FromSeconds(8));
            await Task.Run(() =>
            {
                using var options = Libbox.NewRemoteConnectionOptions();
                options.URL = server.ConnectUrl;
                options.Secret = server.Secret;
                using var client = Libbox.NewStandaloneRemoteCommandClient(options)!;
                using var registration = timeout.Token.Register(client.Disconnect);
                try { client.GetStartedAt(); }
                finally { client.Disconnect(); }
            }, timeout.Token);
            if (!check.IsCancellationRequested) SetStatus("Available", "SystemFillColorSuccessBrush", showDot: true);
        }
        catch (Exception)
        {
            if (!check.IsCancellationRequested) SetStatus("Unavailable", "SystemFillColorCriticalBrush", showDot: true);
        }
        finally
        {
            if (ReferenceEquals(_pending, check)) _pending = null;
        }
    }

    private void SetStatus(string? text, string? brushKey = null, bool probing = false, bool showDot = false)
    {
        if (string.IsNullOrEmpty(text))
        {
            StatusRow.Visibility = Visibility.Collapsed;
            ProbeRing.IsActive = false;
            ProbeRing.Visibility = Visibility.Collapsed;
            StatusDot.Visibility = Visibility.Collapsed;
            StatusText.Text = "";
            return;
        }
        StatusRow.Visibility = Visibility.Visible;
        ProbeRing.IsActive = probing;
        ProbeRing.Visibility = probing ? Visibility.Visible : Visibility.Collapsed;
        StatusDot.Visibility = showDot ? Visibility.Visible : Visibility.Collapsed;
        StatusText.Text = text;
        if (brushKey != null && Application.Current.Resources.TryGetValue(brushKey, out var resource) && resource is Brush brush)
        {
            StatusText.Foreground = brush;
            if (showDot) StatusDot.Fill = brush;
        }
    }

    public void Dispose()
    {
        _pending?.Cancel();
        _pending = null;
    }
}
