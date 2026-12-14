using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace SFW.Updates;

public sealed partial class GitHubTokenDialog : ContentDialog, IDisposable
{
    private readonly bool _beta;
    private CancellationTokenSource? _validation;
    private bool _hasOpened;

    internal string? ResultToken { get; private set; }

    internal GitHubTokenDialog(string currentToken, bool beta)
    {
        _beta = beta;
        InitializeComponent();
        TokenBox.Password = currentToken;
        if (!string.IsNullOrEmpty(currentToken))
        {
            DeleteButton.Visibility = Visibility.Visible;
        }
    }

    private string TrimmedToken => TokenBox.Password.Trim();

    private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        if (!_hasOpened)
        {
            _hasOpened = true;
            TokenBox.Focus(FocusState.Programmatic);
        }
    }

    public void Dispose()
    {
        _validation?.Cancel();
        _validation = null;
    }

    private void Save()
    {
        ResultToken = TrimmedToken;
        DialogQueue.Close(this);
    }

    private void OnSaveClick(object sender, RoutedEventArgs e) => Save();

    private void OnTokenKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter) return;
        e.Handled = true;
        Save();
    }

    private void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        ResultToken = "";
        DialogQueue.Close(this);
    }

    private void OnCancelClick(object sender, RoutedEventArgs e) => DialogQueue.Close(this);

    private void OnTokenChanged(object sender, RoutedEventArgs e)
    {
        var stripped = TokenBox.Password.ReplaceLineEndings("");
        if (stripped != TokenBox.Password)
        {
            TokenBox.Password = stripped;
            return;
        }
        _ = ValidateAsync(TrimmedToken);
    }

    private async Task ValidateAsync(string token)
    {
        _validation?.Cancel();
        _validation = null;
        UsableIcon.Visibility = Visibility.Collapsed;
        if (token.Length == 0) return;
        using var validation = new CancellationTokenSource();
        _validation = validation;
        try
        {
            await Task.Delay(500, validation.Token);
            _ = await UpdateInfo.CheckAsync(_beta, token, validation.Token);
        }
        catch
        {
            return;
        }
        finally
        {
            if (ReferenceEquals(_validation, validation)) _validation = null;
        }
        if (!validation.IsCancellationRequested)
        {
            UsableIcon.Visibility = Visibility.Visible;
        }
    }
}
