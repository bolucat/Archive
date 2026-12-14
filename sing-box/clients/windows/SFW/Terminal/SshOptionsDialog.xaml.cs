using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using SFW.Settings;
using Windows.System;

namespace SFW.Terminal;

public sealed partial class SshOptionsDialog : ContentDialog
{
    private readonly SshTarget _target;
    private readonly Preferences _preferences;
    private bool _hasOpened;

    internal SshTarget? ResultTarget { get; private set; }

    internal SshOptionsDialog(SshTarget target, Preferences preferences)
    {
        _target = target;
        _preferences = preferences;
        InitializeComponent();

        Title = target.Name;
        UsernameBox.Text = target.Username;
        TerminalTypeBox.Text = target.TerminalType;
        RememberSwitch.IsOn = SshTarget.Remembered(preferences, target.Peer);
        ConnectButton.IsEnabled = !string.IsNullOrWhiteSpace(UsernameBox.Text);
    }

    private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        if (_hasOpened) return;
        _hasOpened = true;
        UsernameBox.Focus(FocusState.Programmatic);
        UsernameBox.SelectionStart = UsernameBox.Text.Length;
    }

    private void OnUsernameChanged(object sender, TextChangedEventArgs args) =>
        ConnectButton.IsEnabled = !string.IsNullOrWhiteSpace(UsernameBox.Text);

    private void OnFieldKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key != VirtualKey.Enter || !ConnectButton.IsEnabled) return;
        args.Handled = true;
        Connect();
    }

    private void OnConnectClick(object sender, RoutedEventArgs args) => Connect();

    private void OnCancelClick(object sender, RoutedEventArgs args) => DialogQueue.Close(this);

    private void Connect()
    {
        var target = _target with
        {
            Username = UsernameBox.Text.Trim(),
            TerminalType = string.IsNullOrWhiteSpace(TerminalTypeBox.Text)
                ? SshTarget.DefaultType
                : TerminalTypeBox.Text.Trim(),
        };
        SshTarget.Save(_preferences, target, RememberSwitch.IsOn);
        ResultTarget = target;
        DialogQueue.Close(this);
    }
}
