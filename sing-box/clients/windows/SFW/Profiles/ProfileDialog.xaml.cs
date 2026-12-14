using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Storage.Pickers;
using Windows.System;
using WinRT.Interop;

namespace SFW.Profiles;

public sealed partial class ProfileDialog : ContentDialog
{
    private readonly ProfileStore _store;
    private readonly Window _window;
    private readonly Profile _profile;
    private readonly bool _editing;
    private readonly bool _isImport;
    private readonly Func<Profile, Task>? _openContent;
    private string? _filePath;
    private TextBox? _intervalBox;
    private bool _hasOpened;
    private bool _saving;

    internal ProfileDialog(
        ProfileStore store,
        Window window,
        Profile profile,
        string? filePath = null,
        bool editing = false,
        bool isImport = false,
        Func<Profile, Task>? openContent = null)
    {
        _store = store;
        _window = window;
        _profile = profile;
        _filePath = filePath;
        _editing = editing;
        _isImport = isImport;
        _openContent = openContent;
        InitializeComponent();

        DialogQueue.TrackRootSize(this, size =>
        {
            RootGrid.Width = Math.Clamp(size.Width - 96, 280, 460);
            FormScroll.MaxHeight = Math.Clamp(size.Height - 228, 180, 500);
        });

        Title = editing ? "Edit profile" : isImport ? "Import profile" : "New profile";
        PrimaryLabel.Text = editing ? "Save" : isImport ? "Import" : "Create";
        ProfileName.Text = profile.Name;
        Url.Text = profile.RemoteUrl ?? "";
        AutoUpdate.IsOn = !editing || profile.AutoUpdate;
        Interval.Value = profile.IntervalMinutes;

        if (!string.IsNullOrEmpty(filePath))
        {
            SetChosenFile(filePath);
        }

        if (editing)
        {
            if (_openContent is not null)
            {
                ContentButton.Content = profile.ContentAction;
                ContentButton.Visibility = Visibility.Visible;
            }
            if (profile.IsRemote && profile.HasLastUpdated)
            {
                LastUpdatedValue.Text = profile.LastUpdatedText;
                LastUpdatedCard.Visibility = Visibility.Visible;
            }
        }

        if (editing || isImport)
        {
            Kind.Visibility = Visibility.Collapsed;
            TypeValue.Text = profile.IsRemote ? "Remote" : "Local";
            TypeValue.Visibility = Visibility.Visible;
        }
        FileMode.SelectedIndex = filePath is not null ? 1 : 0;
        Kind.SelectedIndex = profile.IsRemote ? 1 : 0;

        ProfileName.TextChanged += (_, _) => Validate();
        Url.TextChanged += (_, _) => Validate();
        Interval.ValueChanged += (_, _) => Validate();
        AutoUpdate.Toggled += (_, _) => Validate();
        Interval.Loaded += OnIntervalLoaded;

        UpdateFieldVisibility();
        Validate();
    }

    private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        if (!_hasOpened)
        {
            _hasOpened = true;
            ProfileName.Focus(FocusState.Programmatic);
        }
    }

    private void OnIntervalLoaded(object sender, RoutedEventArgs args)
    {
        if (_intervalBox is not null) return;
        _intervalBox = FindTextBox(Interval);
        if (_intervalBox is not null)
        {
            _intervalBox.TextChanged += (_, _) => Validate();
            _intervalBox.KeyDown += OnFieldKeyDown;
        }
    }

    private static TextBox? FindTextBox(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is TextBox box) return box;
            if (FindTextBox(child) is { } nested) return nested;
        }
        return null;
    }

    private void OnFieldKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key != VirtualKey.Enter || !PrimaryAction.IsEnabled || _saving) return;
        args.Handled = true;
        _ = SaveAsync();
    }

    private void OnTypeChanged(object sender, SelectionChangedEventArgs args)
    {
        UpdateFieldVisibility();
        Validate();
    }

    private void OnFileModeChanged(object sender, SelectionChangedEventArgs args)
    {
        UpdateFieldVisibility();
        Validate();
    }

    private void UpdateFieldVisibility()
    {
        var remote = Kind.SelectedIndex == 1;
        var showLocalFileMode = !remote && !_editing;
        var importingFile = showLocalFileMode && FileMode.SelectedIndex == 1;

        FileModeCard.Visibility = showLocalFileMode && !_isImport ? Visibility.Visible : Visibility.Collapsed;
        FilePathCard.Visibility = importingFile ? Visibility.Visible : Visibility.Collapsed;
        UrlCard.Visibility = remote ? Visibility.Visible : Visibility.Collapsed;
        AutoUpdateCard.Visibility = remote ? Visibility.Visible : Visibility.Collapsed;
        IntervalCard.Visibility = remote ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SetChosenFile(string path)
    {
        _filePath = path;
        ChooseFile.Content = Path.GetFileName(path);
        ToolTipService.SetToolTip(ChooseFile, path);
    }

    private async void OnChooseFile(object sender, RoutedEventArgs args)
    {
        try
        {
            var picker = new FileOpenPicker { SuggestedStartLocation = PickerLocationId.Downloads };
            picker.FileTypeFilter.Add(".json");
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(_window));
            if (await picker.PickSingleFileAsync() is not { } file) return;
            SetChosenFile(file.Path);
            if (string.IsNullOrWhiteSpace(ProfileName.Text))
            {
                ProfileName.Text = Path.GetFileNameWithoutExtension(file.Path);
            }
            Validate();
        }
        catch (Exception error)
        {
            DispatcherQueue.TryEnqueue(async () => await ErrorDialog.ShowAsync(XamlRoot, "Couldn’t choose file", error));
        }
    }

    private async void OnOpenContent(object sender, RoutedEventArgs args)
    {
        if (_openContent is null) return;
        try
        {
            await _openContent(_profile);
        }
        catch (Exception error)
        {
            DispatcherQueue.TryEnqueue(async () => await ErrorDialog.ShowAsync(XamlRoot, "Couldn’t open profile", error));
        }
    }

    private bool TryGetInterval(out int minutes)
    {
        if (_intervalBox is not null)
        {
            var raw = _intervalBox.Text.Trim();
            if (raw.Length > 0 && int.TryParse(raw, out var parsed))
            {
                minutes = parsed;
                return parsed >= 15;
            }
            minutes = 0;
            return false;
        }
        if (double.IsInteger(Interval.Value) && Interval.Value >= 15 && Interval.Value <= int.MaxValue)
        {
            minutes = (int)Interval.Value;
            return true;
        }
        minutes = 0;
        return false;
    }

    private bool HasChanges
    {
        get
        {
            if (!_editing) return false;
            if (ProfileName.Text.Trim() != _profile.Name) return true;
            if (!_profile.IsRemote) return false;
            if (Url.Text.Trim() != (_profile.RemoteUrl ?? "")) return true;
            if (AutoUpdate.IsOn != _profile.AutoUpdate) return true;
            return AutoUpdate.IsOn && (!TryGetInterval(out var minutes) || minutes != _profile.IntervalMinutes);
        }
    }

    private void Validate()
    {
        if (_saving)
        {
            PrimaryAction.IsEnabled = false;
            return;
        }
        var remote = Kind.SelectedIndex == 1;
        bool valid;
        if (string.IsNullOrWhiteSpace(ProfileName.Text))
        {
            valid = false;
        }
        else if (remote)
        {
            var url = Url.Text.Trim();
            var urlValid = url.Length > 0 || (_editing && url == (_profile.RemoteUrl ?? ""));
            valid = urlValid && (!AutoUpdate.IsOn || TryGetInterval(out _));
        }
        else if (!_editing && FileMode.SelectedIndex == 1)
        {
            valid = !string.IsNullOrEmpty(_filePath);
        }
        else
        {
            valid = true;
        }

        PrimaryAction.IsEnabled = valid && (!_editing || HasChanges);
    }

    private void OnCancelClick(object sender, RoutedEventArgs args)
    {
        if (!_saving) DialogQueue.Close(this);
    }

    private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
    {
        if (_saving && !DialogQueue.IsSuspended(this))
        {
            args.Cancel = true;
        }
    }

    private async void OnSaveClick(object sender, RoutedEventArgs args) => await SaveAsync();

    private async Task SaveAsync()
    {
        if (_saving || !PrimaryAction.IsEnabled) return;
        _saving = true;
        FormScroll.IsEnabled = false;
        ContentButton.IsEnabled = false;
        PrimaryAction.IsEnabled = false;
        CancelButton.IsEnabled = false;
        PrimaryLabel.Visibility = Visibility.Collapsed;
        SavingRing.Visibility = Visibility.Visible;
        SavingRing.IsActive = true;
        var saved = false;
        Exception? failure = null;
        try
        {
            var name = ProfileName.Text.Trim();
            var remote = Kind.SelectedIndex == 1;
            var interval = remote && AutoUpdate.IsOn && TryGetInterval(out var parsed)
                ? parsed
                : _profile.IntervalMinutes;
            var profile = _profile with
            {
                Name = name,
                RemoteUrl = remote ? Url.Text.Trim() : null,
                AutoUpdate = remote && AutoUpdate.IsOn,
                IntervalMinutes = interval,
            };
            string? content = null;
            if (!remote && !_editing)
            {
                if (FileMode.SelectedIndex == 1 && !string.IsNullOrEmpty(_filePath))
                {
                    content = (await File.ReadAllTextAsync(_filePath)).ReplaceLineEndings("\n");
                }
                else
                {
                    content = "{}";
                }
            }
            await _store.SaveAsync(profile, content);
            saved = true;
        }
        catch (Exception error)
        {
            failure = error;
        }
        finally
        {
            _saving = false;
            FormScroll.IsEnabled = true;
            ContentButton.IsEnabled = true;
            CancelButton.IsEnabled = true;
            SavingRing.IsActive = false;
            SavingRing.Visibility = Visibility.Collapsed;
            PrimaryLabel.Visibility = Visibility.Visible;
            Validate();
        }
        if (saved)
        {
            DialogQueue.Close(this);
        }
        else if (failure is not null)
        {
            var title = _editing ? "Couldn’t save profile" : _isImport ? "Couldn’t import profile" : "Couldn’t create profile";
            await ErrorDialog.ShowAsync(XamlRoot, title, failure);
        }
    }
}
