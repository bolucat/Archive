using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using SagerNet.Ghostty;
using SFW.Terminal;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace SFW.Settings;

public sealed partial class SettingsPage
{
    private TerminalConfig _terminalConfig = new();
    private Button _ghosttyCustomActions = null!;
    private DispatcherQueueTimer _ghosttyCustomSaveTimer = null!;
    private Subpage _pickerMode;
    private string[] _pickerPool = [];
    private bool _customEditorDark;
    private bool _customEditorDirty;
    private bool _updatingGhostty;

    internal event Action? TerminalAppearanceChanged;

    internal void FlushPendingChanges() => FlushPendingGhosttyCustomSave();

    private void InitializeTerminalSettings()
    {
        var importItem = new MenuFlyoutItem
        {
            Text = "Import from file",
            Icon = AppIcons.Create(AppIcons.FolderOpen),
        };
        importItem.Click += ImportGhosttyCustomFile;

        var menu = new MenuFlyout
        {
            Placement = FlyoutPlacementMode.BottomEdgeAlignedRight,
            Items = { importItem },
        };

        _ghosttyCustomActions = new Button
        {
            Width = 32,
            Height = 32,
            Padding = new Thickness(0),
            Content = AppIcons.Create(AppIcons.MoreHorizontal),
            Flyout = menu,
        };
        ToolTipService.SetToolTip(_ghosttyCustomActions, "Others");
        AutomationProperties.SetName(_ghosttyCustomActions, "Others");

        _ghosttyCustomSaveTimer = DispatcherQueue.CreateTimer();
        _ghosttyCustomSaveTimer.IsRepeating = false;
        _ghosttyCustomSaveTimer.Interval = TimeSpan.FromMilliseconds(300);
        _ghosttyCustomSaveTimer.Tick += (_, _) => FlushPendingGhosttyCustomSave();

        GhosttyCustomDropBorder.AddHandler(UIElement.DragOverEvent, new DragEventHandler(OnGhosttyCustomDragOver), handledEventsToo: true);
        GhosttyCustomDropBorder.AddHandler(UIElement.DragLeaveEvent, new DragEventHandler(OnGhosttyCustomDragLeave), handledEventsToo: true);
        GhosttyCustomDropBorder.AddHandler(UIElement.DropEvent, new DragEventHandler(OnGhosttyCustomDrop), handledEventsToo: true);

        Unloaded += (_, _) => FlushPendingGhosttyCustomSave();
    }

    private void OpenGhosttyConfig(object sender, RoutedEventArgs e) => NavigateTo(Subpage.GhosttyConfig);
    private void OpenGhosttyLightTheme(object sender, RoutedEventArgs e) => NavigateTo(Subpage.GhosttyLightTheme);
    private void OpenGhosttyDarkTheme(object sender, RoutedEventArgs e) => NavigateTo(Subpage.GhosttyDarkTheme);
    private void OpenGhosttyLightCustom(object sender, RoutedEventArgs e) => NavigateTo(Subpage.GhosttyLightCustom);
    private void OpenGhosttyDarkCustom(object sender, RoutedEventArgs e) => NavigateTo(Subpage.GhosttyDarkCustom);
    private void OpenGhosttyFont(object sender, RoutedEventArgs e) => NavigateTo(Subpage.GhosttyFont);

    private void SyncGhosttyConfig()
    {
        _terminalConfig = TerminalAppearance.Load(_preferences);
        _updatingGhostty = true;
        try
        {
            GhosttyLightThemeValue.Text = _terminalConfig.LightPreset;
            GhosttyLightThemeCard.IsEnabled = !_terminalConfig.LightCustom;
            GhosttyLightThemeValue.Opacity = _terminalConfig.LightCustom ? 0.45 : 1;
            GhosttyLightCustomSwitch.IsOn = _terminalConfig.LightCustom;
            GhosttyLightEditCard.Visibility = _terminalConfig.LightCustom ? Visibility.Visible : Visibility.Collapsed;

            GhosttyDarkThemeValue.Text = _terminalConfig.DarkPreset;
            GhosttyDarkThemeCard.IsEnabled = !_terminalConfig.DarkCustom;
            GhosttyDarkThemeValue.Opacity = _terminalConfig.DarkCustom ? 0.45 : 1;
            GhosttyDarkCustomSwitch.IsOn = _terminalConfig.DarkCustom;
            GhosttyDarkEditCard.Visibility = _terminalConfig.DarkCustom ? Visibility.Visible : Visibility.Collapsed;

            GhosttyFontFollowSwitch.IsOn = _terminalConfig.FontFollowTheme;
            var fontDetailsVisibility = _terminalConfig.FontFollowTheme ? Visibility.Collapsed : Visibility.Visible;
            GhosttyFontFamilyCard.Visibility = fontDetailsVisibility;
            GhosttyFontSizeCard.Visibility = fontDetailsVisibility;
            GhosttyFontFamilyValue.Text = _terminalConfig.FontFamily.Length == 0 ? "Follow theme" : _terminalConfig.FontFamily;
            GhosttyFontSizeBox.Value = _terminalConfig.FontSize;
        }
        finally
        {
            _updatingGhostty = false;
        }
    }

    private void SaveGhosttyConfig()
    {
        try
        {
            TerminalAppearance.Save(_preferences, _terminalConfig);
            TerminalAppearanceChanged?.Invoke();
        }
        catch (Exception error)
        {
            Error?.Invoke(error.Message);
        }
    }

    private void GhosttyLightCustomToggled(object sender, RoutedEventArgs e)
    {
        if (_updatingGhostty) return;
        _terminalConfig.LightCustom = GhosttyLightCustomSwitch.IsOn;
        GhosttyLightThemeCard.IsEnabled = !_terminalConfig.LightCustom;
        GhosttyLightThemeValue.Opacity = _terminalConfig.LightCustom ? 0.45 : 1;
        GhosttyLightEditCard.Visibility = _terminalConfig.LightCustom ? Visibility.Visible : Visibility.Collapsed;
        SaveGhosttyConfig();
    }

    private void GhosttyDarkCustomToggled(object sender, RoutedEventArgs e)
    {
        if (_updatingGhostty) return;
        _terminalConfig.DarkCustom = GhosttyDarkCustomSwitch.IsOn;
        GhosttyDarkThemeCard.IsEnabled = !_terminalConfig.DarkCustom;
        GhosttyDarkThemeValue.Opacity = _terminalConfig.DarkCustom ? 0.45 : 1;
        GhosttyDarkEditCard.Visibility = _terminalConfig.DarkCustom ? Visibility.Visible : Visibility.Collapsed;
        SaveGhosttyConfig();
    }

    private void GhosttyFontFollowToggled(object sender, RoutedEventArgs e)
    {
        if (_updatingGhostty) return;
        _terminalConfig.FontFollowTheme = GhosttyFontFollowSwitch.IsOn;
        var fontDetailsVisibility = _terminalConfig.FontFollowTheme ? Visibility.Collapsed : Visibility.Visible;
        GhosttyFontFamilyCard.Visibility = fontDetailsVisibility;
        GhosttyFontSizeCard.Visibility = fontDetailsVisibility;
        SaveGhosttyConfig();
    }

    private void GhosttyFontSizeChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
    {
        if (_updatingGhostty || double.IsNaN(args.NewValue)) return;
        var clamped = Math.Clamp((int)Math.Round(args.NewValue), TerminalAppearance.MinFontSize, TerminalAppearance.MaxFontSize);
        if (_terminalConfig.FontSize == clamped) return;
        _terminalConfig.FontSize = clamped;
        SaveGhosttyConfig();
    }

    private string CurrentPickerSelection() => _pickerMode switch
    {
        Subpage.GhosttyLightTheme => _terminalConfig.LightPreset,
        Subpage.GhosttyDarkTheme => _terminalConfig.DarkPreset,
        _ => _terminalConfig.FontFamily,
    };

    private void PrepareGhosttyPicker(Subpage mode)
    {
        _terminalConfig = TerminalAppearance.Load(_preferences);
        _pickerMode = mode;
        if (mode == Subpage.GhosttyFont)
        {
            var families = new List<string> { "" };
            var monospaced = TerminalAppearance.MonospacedFonts();
            families.AddRange(monospaced);
            if (_terminalConfig.FontFamily.Length > 0 && !monospaced.Contains(_terminalConfig.FontFamily, StringComparer.OrdinalIgnoreCase))
                families.Insert(1, _terminalConfig.FontFamily);
            _pickerPool = families.ToArray();
            GhosttyPickerSearch.PlaceholderText = "Search fonts";
            AutomationProperties.SetName(GhosttyPickerSearch, "Search fonts");
        }
        else
        {
            bool dark = mode == Subpage.GhosttyDarkTheme;
            _pickerPool = TerminalTheme.Catalog.Values
                .Where(theme => theme.IsDark == dark)
                .OrderBy(theme => theme.Name, StringComparer.OrdinalIgnoreCase)
                .Select(theme => theme.Name)
                .ToArray();
            GhosttyPickerSearch.PlaceholderText = "Search themes";
            AutomationProperties.SetName(GhosttyPickerSearch, "Search themes");
        }

        _updatingGhostty = true;
        try { GhosttyPickerSearch.Text = ""; }
        finally { _updatingGhostty = false; }

        PopulateGhosttyPicker();
        var current = CurrentPickerSelection();
        if (Array.IndexOf(_pickerPool, current) >= 0)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                if (_current == mode && Array.IndexOf(_pickerPool, current) >= 0)
                    GhosttyPickerList.ScrollIntoView(current);
            });
        }
    }

    private void GhosttyPickerSearchChanged(object sender, TextChangedEventArgs e)
    {
        if (_updatingGhostty) return;
        PopulateGhosttyPicker();
    }

    private void PopulateGhosttyPicker()
    {
        string query = GhosttyPickerSearch.Text.Trim();
        bool isFont = _pickerMode == Subpage.GhosttyFont;
        GhosttyPickerList.ItemsSource = query.Length == 0
            ? _pickerPool
            : _pickerPool.Where(item => (isFont && item.Length == 0 ? "Follow theme" : item)
                .Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    private void GhosttyPickerContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
    {
        if (args.InRecycleQueue || args.Item is not string value) return;
        args.Handled = true;
        bool isFont = _pickerMode == Subpage.GhosttyFont;
        bool selected = string.Equals(value, CurrentPickerSelection(), StringComparison.Ordinal);

        var label = new TextBlock
        {
            Text = isFont && value.Length == 0 ? "Follow theme" : value,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis,
        };
        if (isFont && value.Length > 0) label.FontFamily = new FontFamily(value);
        var check = AppIcons.Create(AppIcons.Checkmark, 16, (Brush)Application.Current.Resources["AccentTextFillColorPrimaryBrush"]);
        check.VerticalAlignment = VerticalAlignment.Center;
        check.Visibility = selected ? Visibility.Visible : Visibility.Collapsed;
        var row = new Grid
        {
            ColumnSpacing = 12,
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = GridLength.Auto },
            },
            Children = { label, check },
        };
        Grid.SetColumn(check, 1);
        args.ItemContainer.Content = row;
    }

    private void GhosttyPickerItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not string value) return;
        switch (_pickerMode)
        {
            case Subpage.GhosttyLightTheme:
                _terminalConfig.LightPreset = value;
                break;
            case Subpage.GhosttyDarkTheme:
                _terminalConfig.DarkPreset = value;
                break;
            case Subpage.GhosttyFont:
                _terminalConfig.FontFamily = value;
                break;
        }
        SaveGhosttyConfig();
        NavigateTo(Subpage.GhosttyConfig);
    }

    private void PrepareGhosttyCustomEditor(bool dark)
    {
        _terminalConfig = TerminalAppearance.Load(_preferences);
        _customEditorDark = dark;
        _customEditorDirty = false;
        _ghosttyCustomSaveTimer.Stop();
        _updatingGhostty = true;
        try
        {
            GhosttyCustomEditor.Text = dark ? _terminalConfig.DarkGhostty : _terminalConfig.LightGhostty;
            AutomationProperties.SetName(GhosttyCustomEditor, dark ? "Dark custom configuration" : "Light custom configuration");
        }
        finally
        {
            _updatingGhostty = false;
        }
    }

    private void GhosttyCustomTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_updatingGhostty) return;
        _customEditorDirty = true;
        _ghosttyCustomSaveTimer.Stop();
        _ghosttyCustomSaveTimer.Start();
    }

    private void FlushPendingGhosttyCustomSave()
    {
        _ghosttyCustomSaveTimer.Stop();
        if (!_customEditorDirty) return;
        _customEditorDirty = false;
        var text = GhosttyCustomEditor.Text.ReplaceLineEndings("\n");
        if (_customEditorDark) _terminalConfig.DarkGhostty = text;
        else _terminalConfig.LightGhostty = text;
        SaveGhosttyConfig();
    }

    private async void ImportGhosttyCustomFile(object sender, RoutedEventArgs e)
    {
        if (XamlRoot == null) return;
        try
        {
            var picker = new FileOpenPicker { FileTypeFilter = { "*" } };
            InitializeWithWindow.Initialize(picker, Win32Interop.GetWindowFromWindowId(XamlRoot.ContentIslandEnvironment.AppWindowId));
            if (await picker.PickSingleFileAsync() is not { } file) return;
            await ApplyImportedGhosttyConfigAsync(file.Path);
        }
        catch (Exception error)
        {
            await ErrorDialog.ShowAsync(XamlRoot, "Couldn’t import configuration", error);
        }
    }

    private void OnGhosttyCustomDragOver(object sender, DragEventArgs args)
    {
        if (!args.DataView.Contains(StandardDataFormats.StorageItems)) return;
        args.AcceptedOperation = DataPackageOperation.Copy;
        if (args.DragUIOverride != null) args.DragUIOverride.Caption = "Import";
        GhosttyCustomDropBorder.BorderBrush = (Brush)Application.Current.Resources["AccentFillColorDefaultBrush"];
        args.Handled = true;
    }

    private void OnGhosttyCustomDragLeave(object sender, DragEventArgs args) =>
        GhosttyCustomDropBorder.BorderBrush = new SolidColorBrush(Colors.Transparent);

    private async void OnGhosttyCustomDrop(object sender, DragEventArgs args)
    {
        GhosttyCustomDropBorder.BorderBrush = new SolidColorBrush(Colors.Transparent);
        if (!args.DataView.Contains(StandardDataFormats.StorageItems)) return;
        args.Handled = true;
        var deferral = args.GetDeferral();
        try
        {
            var items = await args.DataView.GetStorageItemsAsync();
            var file = items.OfType<IStorageFile>().FirstOrDefault()
                ?? throw new InvalidDataException("Drop a configuration file.");
            await ApplyImportedGhosttyConfigAsync(file.Path);
        }
        catch (Exception error)
        {
            await ErrorDialog.ShowAsync(XamlRoot, "Couldn’t import configuration", error);
        }
        finally
        {
            deferral.Complete();
        }
    }

    private async Task ApplyImportedGhosttyConfigAsync(string path)
    {
        bool targetDark = _customEditorDark;
        string imported = await TerminalAppearance.ReadConfigFileAsync(path);
        if (_current != (targetDark ? Subpage.GhosttyDarkCustom : Subpage.GhosttyLightCustom)) return;
        _updatingGhostty = true;
        try { GhosttyCustomEditor.Text = imported; }
        finally { _updatingGhostty = false; }
        _customEditorDirty = true;
        FlushPendingGhosttyCustomSave();
    }
}
