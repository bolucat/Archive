using System.Runtime.InteropServices;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;
using Windows.System;
using WinRT.Interop;

namespace SFW.Profiles;

public sealed partial class ProfileEditor : Window
{
    private const double DefaultWidthDips = 950;
    private const double DefaultHeightDips = 720;
    private const double MinimumWidthDips = 600;
    private const double MinimumHeightDips = 400;

    private readonly ProfileStore _store;
    private readonly Profile _profile;
    private readonly ConfigText _document;
    private string _lastText = "";
    private string _original = "";
    private CancellationTokenSource? _validation;
    private ConfigCompletion? _completion;
    private int _completionRequest;
    private TaskCompletionSource? _completionClosed;
    private bool _applyingCompletion;
    private int _typedAt = -1;
    private int _typedLength;
    private bool _composing;
    private ScrollViewer? _scroll;
    private XamlRoot? _trackedRoot;
    private readonly List<int> _lineStarts = [0];
    private readonly List<TextBlock> _numbers = [];
    private bool _saving;
    private bool _confirming;
    private bool _closed;

    internal ProfileEditor(ProfileStore store, Profile profile, string content)
    {
        _store = store;
        _profile = profile;
        InitializeComponent();
        AppTheme.SetTitleBar(this, EditorTitle);
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "icon.ico"));
        var scale = DpiScale();
        AppWindow.Resize(new SizeInt32((int)Math.Round(DefaultWidthDips * scale), (int)Math.Round(DefaultHeightDips * scale)));
        UpdateMinimumSize(scale);

        Editor.IsReadOnly = profile.IsRemote;
        if (!profile.IsRemote) ConfigCompletion.Preload();
        Save.Visibility = ToolbarCard.Visibility = ToggleReplace.Visibility = profile.IsRemote ? Visibility.Collapsed : Visibility.Visible;
        Copy.Visibility = profile.IsRemote ? Visibility.Visible : Visibility.Collapsed;
        foreach (var symbol in new[] { "\"", ":", ",", "{", "}", "[", "]", "true", "false" })
        {
            var key = new Button
            {
                Content = symbol,
                FontFamily = Editor.FontFamily,
            };
            key.Click += (_, _) => InsertSymbol(symbol);
            Symbols.Children.Add(key);
        }

        Editor.ContextFlyout = BuildContextMenu();
        _document = new ConfigText(Editor);
        _document.Text = content;
        _original = _document.Text;
        _lastText = _original;
        IndexLines(_original);

        Editor.TextCompositionStarted += (_, _) =>
        {
            _composing = true;
            _typedAt = -1;
            _validation?.Cancel();
            HideCompletion();
        };
        Editor.TextCompositionEnded += (_, _) =>
        {
            _composing = false;
            _typedAt = -1;
            DispatcherQueue.TryEnqueue(OnChanged);
        };
        Editor.TextChanged += (_, _) => OnChanged();
        Editor.SelectionChanged += (_, _) => OnSelectionChanged();
        Panel.ActualThemeChanged += (_, _) =>
        {
            AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Panel.ActualTheme);
            if (Editor.IsLoaded && !_composing) _document.Highlight(_document.Text, false, force: true);
        };
        Editor.Paste += async (_, args) =>
        {
            args.Handled = true;
            await PastePlainTextAsync();
        };

        UpdateTitle();
        AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Panel.ActualTheme);
        _store.Changed += UpdateTitle;
        _store.ContentUpdated += OnStoreContentUpdated;

        Panel.Loaded += (_, _) =>
        {
            AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Panel.ActualTheme);
            if (Panel.XamlRoot is { } root && !ReferenceEquals(_trackedRoot, root))
            {
                _trackedRoot = root;
                root.Changed += OnRootChanged;
                UpdateMinimumSize(root.RasterizationScale);
            }
            Editor.Focus(FocusState.Programmatic);
            _document.Highlight(_original, true);
            Undo.IsEnabled = _document.CanUndo;
            Redo.IsEnabled = _document.CanRedo;
            _scroll = FindScrollViewer(Editor);
            if (_scroll != null) _scroll.ViewChanged += (_, _) =>
            {
                UpdateLines();
                PositionCompletion();
            };
            Editor.SizeChanged += (_, _) =>
            {
                UpdateLines();
                PositionCompletion();
            };
            UpdateLines();
        };
        Activated += (_, args) =>
        {
            if (args.WindowActivationState == WindowActivationState.Deactivated) HideCompletion();
        };
        AppWindow.Closing += (_, args) =>
        {
            if (_closed || (!Save.IsEnabled && !_saving)) return;
            args.Cancel = true;
            DispatcherQueue.TryEnqueue(async () => await TryCloseAsync());
        };
        Closed += (_, _) =>
        {
            _closed = true;
            HideCompletion();
            if (_trackedRoot is not null)
            {
                _trackedRoot.Changed -= OnRootChanged;
                _trackedRoot = null;
            }
            _store.Changed -= UpdateTitle;
            _store.ContentUpdated -= OnStoreContentUpdated;
            _validation?.Cancel();
        };
    }

    internal void ApplyTheme(ElementTheme theme)
    {
        if (_closed) return;
        Panel.RequestedTheme = theme;
        AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Panel.ActualTheme);
        if (Editor.IsLoaded && !_composing) _document.Highlight(_document.Text, false, force: true);
    }

    internal void ShowEditor()
    {
        if (AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized } presenter)
            presenter.Restore();
        Activate();
    }

    private Profile CurrentProfile() => _store.Items.FirstOrDefault(p => p.Id == _profile.Id) ?? _profile;

    private void UpdateTitle()
    {
        var current = CurrentProfile();
        EditorTitle.Title = (Save.IsEnabled ? "• " : "") + current.Name;
        EditorTitle.Subtitle = current.IsRemote ? "Read only" : "";
        Title = EditorTitle.Title;
    }

    private async void OnStoreContentUpdated(string profileId)
    {
        if (_closed || !_profile.IsRemote || profileId != _profile.Id) return;
        try
        {
            var current = _store.Items.FirstOrDefault(p => p.Id == _profile.Id);
            if (current is null) return;
            var content = await _store.ReadAsync(current);
            if (_closed) return;
            Editor.IsReadOnly = false;
            try
            {
                _document.Text = content;
                _original = _document.Text;
                _lastText = _original;
                IndexLines(_original);
                if (Editor.IsLoaded) _document.Highlight(_original, true);
            }
            finally
            {
                Editor.IsReadOnly = true;
            }
            UpdateTitle();
            UpdateLines();
        }
        catch (Exception error)
        {
            System.Diagnostics.Trace.TraceWarning($"Reload profile editor {_profile.Id}: {error.Message}");
        }
    }

    private MenuFlyout BuildContextMenu()
    {
        var menu = new MenuFlyout();
        if (!_profile.IsRemote)
        {
            var undo = new MenuFlyoutItem { Text = "Undo", Icon = AppIcons.Create(AppIcons.ArrowUndo) };
            undo.Click += OnUndo;
            var redo = new MenuFlyoutItem { Text = "Redo", Icon = AppIcons.Create(AppIcons.ArrowRedo) };
            redo.Click += OnRedo;
            var cut = new MenuFlyoutItem { Text = "Cut", Icon = AppIcons.Create(AppIcons.Cut) };
            cut.Click += async (_, _) => await CopySelectionAsync(cut: true);
            var copy = new MenuFlyoutItem { Text = "Copy", Icon = AppIcons.Create(AppIcons.Copy) };
            copy.Click += async (_, _) => await CopySelectionAsync(cut: false);
            var paste = new MenuFlyoutItem { Text = "Paste", Icon = AppIcons.Create(AppIcons.ClipboardPaste) };
            paste.Click += async (_, _) => await PastePlainTextAsync();
            var suggest = new MenuFlyoutItem
            {
                Text = "Show suggestions",
                KeyboardAcceleratorTextOverride = "Ctrl+Space / Ctrl+J",
            };
            suggest.Click += async (_, _) =>
            {
                Editor.Focus(FocusState.Programmatic);
                await CompleteAsync(true);
            };
            var selectAll = new MenuFlyoutItem { Text = "Select all", Icon = AppIcons.Create(AppIcons.SelectAllOn) };
            selectAll.Click += (_, _) => _document.SelectAll();
            menu.Items.Add(undo);
            menu.Items.Add(redo);
            menu.Items.Add(new MenuFlyoutSeparator());
            menu.Items.Add(cut);
            menu.Items.Add(copy);
            menu.Items.Add(paste);
            menu.Items.Add(new MenuFlyoutSeparator());
            menu.Items.Add(selectAll);
            menu.Items.Add(new MenuFlyoutSeparator());
            menu.Items.Add(suggest);
            menu.Opening += (_, _) =>
            {
                HideCompletion();
                var editable = !_saving;
                var hasSelection = _document.SelectionLength > 0;
                suggest.IsEnabled = editable && !hasSelection;
                undo.IsEnabled = editable && _document.CanUndo;
                redo.IsEnabled = editable && _document.CanRedo;
                cut.IsEnabled = editable && hasSelection;
                copy.IsEnabled = hasSelection;
                paste.IsEnabled = editable;
                selectAll.IsEnabled = _document.Text.Length > 0;
            };
        }
        else
        {
            var copy = new MenuFlyoutItem { Text = "Copy", Icon = AppIcons.Create(AppIcons.Copy) };
            copy.Click += async (_, _) => await CopySelectionAsync(cut: false);
            var selectAll = new MenuFlyoutItem { Text = "Select all", Icon = AppIcons.Create(AppIcons.SelectAllOn) };
            selectAll.Click += (_, _) => _document.SelectAll();
            menu.Items.Add(copy);
            menu.Items.Add(selectAll);
            menu.Opening += (_, _) =>
            {
                copy.IsEnabled = _document.SelectionLength > 0;
                selectAll.IsEnabled = _document.Text.Length > 0;
            };
        }
        return menu;
    }

    private async Task CopySelectionAsync(bool cut)
    {
        if (_document.SelectionLength == 0) return;
        try
        {
            var data = new DataPackage();
            data.SetText(_document.SelectedText);
            Clipboard.SetContent(data);
            Clipboard.Flush();
            if (cut && !_profile.IsRemote && !_saving) Insert("");
        }
        catch (Exception error)
        {
            if (!_closed) await ErrorDialog.ShowAsync(Panel.XamlRoot, cut ? "Couldn’t cut" : "Couldn’t copy", error);
        }
    }

    private async Task PastePlainTextAsync()
    {
        if (_profile.IsRemote || _saving) return;
        try
        {
            var data = Clipboard.GetContent();
            if (!data.Contains(StandardDataFormats.Text)) return;
            var text = (await data.GetTextAsync()).ReplaceLineEndings("\r");
            if (!_closed && !_saving) Insert(text);
        }
        catch (Exception error)
        {
            if (!_closed) await ErrorDialog.ShowAsync(Panel.XamlRoot, "Couldn’t paste", error);
        }
    }

    internal async Task<bool> TryCloseAsync()
    {
        if (_closed) return true;
        if (_confirming || _saving) return false;
        if (Save.IsEnabled)
        {
            _confirming = true;
            try
            {
                ShowEditor();
                var dialog = new ContentDialog
                {
                    XamlRoot = Panel.XamlRoot,
                    Title = $"Save changes to “{CurrentProfile().Name}”?",
                    PrimaryButtonText = "Save",
                    SecondaryButtonText = "Don’t save",
                    SecondaryButtonStyle = AppTheme.Style("DestructiveButtonStyle"),
                    CloseButtonText = "Cancel",
                    DefaultButton = ContentDialogButton.Primary,
                };
                var result = await DialogQueue.ShowAsync(dialog);
                if (result == ContentDialogResult.None || (result == ContentDialogResult.Primary && !await SaveAsync())) return false;
            }
            finally { _confirming = false; }
        }
        _closed = true;
        Close();
        return true;
    }

    private double DpiScale()
    {
        var hwnd = WindowNative.GetWindowHandle(this);
        var dpi = hwnd == 0 ? 0u : GetDpiForWindow(hwnd);
        return dpi > 0 ? dpi / 96.0 : 1.0;
    }

    private void OnRootChanged(XamlRoot sender, XamlRootChangedEventArgs args)
    {
        UpdateMinimumSize(sender.RasterizationScale);
        DispatcherQueue.TryEnqueue(() =>
        {
            UpdateLines();
            PositionCompletion();
        });
    }

    private void UpdateMinimumSize(double scale)
    {
        if (scale <= 0 || AppWindow.Presenter is not OverlappedPresenter presenter) return;
        presenter.PreferredMinimumWidth = (int)Math.Round(MinimumWidthDips * scale);
        presenter.PreferredMinimumHeight = (int)Math.Round(MinimumHeightDips * scale);
    }

    [LibraryImport("user32.dll")]
    private static partial uint GetDpiForWindow(nint hwnd);

    private static ScrollViewer? FindScrollViewer(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is ScrollViewer scroll) return scroll;
            if (FindScrollViewer(child) is { } nested) return nested;
        }
        return null;
    }

    private void IndexLines(string content)
    {
        _lineStarts.Clear();
        _lineStarts.Add(0);
        for (var i = 0; i < content.Length; i++)
            if (content[i] == '\r') _lineStarts.Add(i + 1);
        LineNumberMetrics.Text = _lineStarts.Count.ToString();
    }

    private int LineAt(double y)
    {
        var low = 0;
        var high = _lineStarts.Count;
        while (low < high)
        {
            var middle = low + (high - low) / 2;
            var rect = _document.GetRectFromCharacterIndex(_lineStarts[middle], false);
            if (rect.Top <= y) low = middle + 1;
            else high = middle;
        }
        return Math.Max(0, low - 1);
    }

    private void UpdateLines()
    {
        if (_closed || !Editor.IsLoaded || Editor.ActualHeight <= 0 || _composing) return;
        var scale = Editor.XamlRoot.RasterizationScale;
        var top = Editor.Padding.Top + Editor.BorderThickness.Top;
        var height = Editor.ActualHeight - top - Editor.Padding.Bottom - Editor.BorderThickness.Bottom;
        if (_scroll is { ViewportHeight: > 0 }) height = Math.Min(height, _scroll.ViewportHeight);
        if (height <= 0) return;

        LineNumberMetrics.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
        var labelHeight = LineNumberMetrics.DesiredSize.Height;
        var width = Math.Max(34, Math.Ceiling(LineNumberMetrics.DesiredSize.Width) + 12);
        Gutter.Width = width;
        Gutter.Clip = new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, top, width, height) };

        // Map RichEdit client coordinates to the visible text area once, including any internal scroll.
        var origin = _document.GetRectFromCharacterIndex(0, false).Top + (_scroll?.VerticalOffset ?? 0);
        var first = Math.Max(0, LineAt(origin) - 1);
        var last = Math.Min(_lineStarts.Count - 1, LineAt(origin + height) + 1);
        var row = 0;
        for (var line = first; line <= last; line++, row++)
        {
            if (row == _numbers.Count)
            {
                var label = new TextBlock();
                _numbers.Add(label);
                Gutter.Children.Add(label);
            }
            var number = _numbers[row];
            number.Visibility = Visibility.Visible;
            number.Text = (line + 1).ToString();
            number.Width = width - 8;
            var rect = _document.GetRectFromCharacterIndex(_lineStarts[line], false);
            var y = top + rect.Top - origin + (rect.Height > 0 ? (rect.Height - labelHeight) / 2 : 0);
            Canvas.SetTop(number, Math.Round(y * scale) / scale);
        }
        for (; row < _numbers.Count; row++) _numbers[row].Visibility = Visibility.Collapsed;
    }

    private void SetValidationError(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Validation.Text = "";
            ToolTipService.SetToolTip(Validation, null);
            ErrorBanner.Visibility = Visibility.Collapsed;
        }
        else
        {
            Validation.Text = message;
            ToolTipService.SetToolTip(Validation, message);
            ErrorBanner.Visibility = Visibility.Visible;
        }
    }

    private void OnDismissError(object sender, RoutedEventArgs args) => SetValidationError(null);

    private async void OnChanged()
    {
        if (_document.Painting || _closed || _composing) return;
        var content = _document.Text;
        if (content == _lastText) return;
        var previous = _lastText;
        var typedAt = _typedAt;
        var replaced = typedAt >= 0 && typedAt <= previous.Length
            ? Math.Clamp(_typedLength, 0, previous.Length - typedAt) : 0;
        _typedAt = -1;
        _lastText = content;
        _validation?.Cancel();
        HideCompletion();
        IndexLines(content);
        DispatcherQueue.TryEnqueue(UpdateLines);
        Save.IsEnabled = !_profile.IsRemote && content != _original && !_saving;
        Undo.IsEnabled = _document.CanUndo;
        Redo.IsEnabled = _document.CanRedo;
        UpdateTitle();
        SetValidationError(null);
        if (_profile.IsRemote || _saving) return;

        var source = _validation = new CancellationTokenSource();
        if (!_applyingCompletion)
        {
            if (typedAt >= 0 && typedAt < content.Length && content.Length == previous.Length - replaced + 1)
            {
                DispatcherQueue.TryEnqueue(() =>
                {
                    if (_closed || _composing || source.IsCancellationRequested || _document.SelectionLength != 0 ||
                        _document.SelectionStart != typedAt + 1 || _lastText != content ||
                        !content.AsSpan(0, typedAt).SequenceEqual(previous.AsSpan(0, typedAt)) ||
                        !content.AsSpan(typedAt + 1).SequenceEqual(previous.AsSpan(typedAt + replaced))) return;
                    var before = replaced == 0 ? previous : previous.Remove(typedAt, replaced);
                    var typed = content[typedAt];
                    var edit = ConfigCompletion.Assist(before, typedAt, typed.ToString());
                    if (edit == null) return;
                    // RichEdit already inserted the keystroke. Keep it when only a closer is needed.
                    ApplyEdit(edit.Start == typedAt && edit.Text.StartsWith(typed)
                        ? edit with { Start = typedAt + 1, Text = edit.Text[1..] }
                        : edit with { Length = edit.Length + 1 });
                });
            }
            _ = CompleteAsync(false, source.Token);
        }
        try
        {
            await Task.Delay(130, source.Token);
            _document.Highlight(content, false);
            if (string.IsNullOrWhiteSpace(content)) return;
            await Task.Delay(650, source.Token);
            while (_completionClosed is { } popup) await popup.Task.WaitAsync(source.Token);
            await Task.Run(() => Libbox.CheckConfig(content.ReplaceLineEndings("\n")), source.Token);
        }
        catch (Exception error)
        {
            if (!source.IsCancellationRequested && _completion == null) SetValidationError(error.Message);
        }
    }

    private void OnSelectionChanged()
    {
        if (_document.Painting || _closed || _applyingCompletion || _completion == null) return;
        if (_document.SelectionLength != 0 || _document.SelectionStart != _completion.Cursor.Caret) HideCompletion();
    }

    private void OpenFind(bool replace)
    {
        HideCompletion();
        FindBar.Visibility = Visibility.Visible;
        if (replace && !_profile.IsRemote) SetReplaceVisible(true);
        UpdateFindControls();
        if (_document.SelectionLength > 0 && !_document.SelectedText.Contains('\r'))
        {
            Find.Text = _document.SelectedText;
        }
        Find.Focus(FocusState.Keyboard);
        Find.SelectAll();
    }

    private void CloseFind()
    {
        FindBar.Visibility = Visibility.Collapsed;
        SetReplaceVisible(false);
        FindBar.VerticalAlignment = VerticalAlignment.Top;
        FindStatus.Visibility = Visibility.Collapsed;
        Editor.Focus(FocusState.Programmatic);
    }

    private void OnFind(object sender, RoutedEventArgs args) => OpenFind(false);

    private void OnCloseFind(object sender, RoutedEventArgs args) => CloseFind();

    private void OnFindTextChanged(object sender, TextChangedEventArgs args)
    {
        FindStatus.Visibility = Visibility.Collapsed;
        UpdateFindControls();
    }

    private void UpdateFindControls()
    {
        var hasQuery = Find.Text.Length > 0;
        FindPrevious.IsEnabled = FindNext.IsEnabled = hasQuery;
        ReplaceOne.IsEnabled = ReplaceAll.IsEnabled = hasQuery;
    }

    private void OnFindShortcut(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        OpenFind(false);
    }

    private void OnReplaceShortcut(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        if (_profile.IsRemote) return;
        args.Handled = true;
        OpenFind(true);
    }

    private void OnToggleReplace(object sender, RoutedEventArgs args)
    {
        var show = ReplaceRow.Visibility != Visibility.Visible;
        SetReplaceVisible(show);
        (show ? Replacement : Find).Focus(FocusState.Programmatic);
    }

    private void SetReplaceVisible(bool show)
    {
        ReplaceRow.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        ReplaceGlyph.Glyph = show ? AppIcons.ChevronDown : AppIcons.ChevronRight;
    }

    private void OnReplace(object sender, RoutedEventArgs args)
    {
        if (_saving || Find.Text.Length == 0) return;
        if (_document.SelectedText.Equals(Find.Text, StringComparison.OrdinalIgnoreCase)) Insert(Replacement.Text);
        FindMatch(forward: true);
    }

    private void OnReplaceAll(object sender, RoutedEventArgs args)
    {
        if (_saving || Find.Text.Length == 0) return;
        var next = _document.Text.Replace(Find.Text, Replacement.Text, StringComparison.OrdinalIgnoreCase);
        if (next == _document.Text)
        {
            FindStatus.Visibility = Visibility.Visible;
            return;
        }
        FindStatus.Visibility = Visibility.Collapsed;
        _document.SelectAll();
        _document.SelectedText = next;
        _document.Select(0, 0);
        Editor.Focus(FocusState.Programmatic);
    }

    private void OnFindNextShortcut(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        FindMatch(forward: true);
    }

    private void OnFindPreviousShortcut(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        FindMatch(forward: false);
    }

    private void OnFindKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key == VirtualKey.Escape)
        {
            args.Handled = true;
            CloseFind();
            return;
        }
        if (args.Key != VirtualKey.Enter) return;
        args.Handled = true;
        var shift = InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift)
            .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
        FindMatch(forward: !shift);
    }

    private void OnReplaceKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key == VirtualKey.Escape)
        {
            args.Handled = true;
            CloseFind();
        }
        else if (args.Key == VirtualKey.Enter)
        {
            args.Handled = true;
            OnReplace(sender, args);
        }
    }

    private void OnFindNext(object sender, RoutedEventArgs args) => FindMatch(forward: true);

    private void OnFindPrevious(object sender, RoutedEventArgs args) => FindMatch(forward: false);

    private void FindMatch(bool forward)
    {
        var query = Find.Text;
        if (query.Length == 0) return;
        var text = _document.Text;
        int index;
        if (forward)
        {
            var start = Math.Min(text.Length, _document.SelectionStart + _document.SelectionLength);
            index = text.IndexOf(query, start, StringComparison.OrdinalIgnoreCase);
            if (index < 0) index = text.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        }
        else
        {
            var start = _document.SelectionStart - 1;
            index = start >= 0 ? text.LastIndexOf(query, start, StringComparison.OrdinalIgnoreCase) : -1;
            if (index < 0) index = text.LastIndexOf(query, StringComparison.OrdinalIgnoreCase);
        }
        if (index < 0)
        {
            FindStatus.Visibility = Visibility.Visible;
            return;
        }
        FindStatus.Visibility = Visibility.Collapsed;
        _document.Select(index, query.Length);
        if (FindBar.Visibility != Visibility.Visible) return;
        var startRect = _document.GetRectFromCharacterIndex(index, false);
        var endRect = _document.GetRectFromCharacterIndex(index + query.Length, false);
        var overlaps = startRect.Top < FindBar.ActualHeight + FindBar.Margin.Top &&
            endRect.Right > Editor.ActualWidth - FindBar.Margin.Right - FindBar.ActualWidth;
        FindBar.VerticalAlignment = overlaps ? VerticalAlignment.Bottom : VerticalAlignment.Top;
    }

    private async void OnCompleteShortcut(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        if (_profile.IsRemote || _saving || _composing) return;
        args.Handled = true;
        if (_completion == null) await CompleteAsync(true);
        else HideCompletion();
    }

    private async Task CompleteAsync(bool requested, CancellationToken token = default)
    {
        if (_profile.IsRemote || _saving || _closed || _composing) return;
        var request = ++_completionRequest;
        try
        {
            // RichEditBox raises TextChanged before the selection settles.
            if (requested) await Task.Yield();
            else await Task.Delay(40, token);
            if (_closed || request != _completionRequest || _document.SelectionLength != 0) return;
            var text = _document.Text;
            var caret = Math.Min(_document.SelectionStart, text.Length);
            var result = await Task.Run(() => ConfigCompletion.Get(text, caret, requested, token), token);
            if (_closed || token.IsCancellationRequested || request != _completionRequest ||
                _document.SelectionLength != 0 || _document.SelectionStart != caret || _document.Text != text) return;
            if (result == null)
            {
                HideCompletion();
                return;
            }
            _completion = result;
            _completionClosed ??= new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            ErrorBanner.Visibility = Visibility.Collapsed;
            Options.ItemsSource = new System.Collections.ObjectModel.ObservableCollection<CompletionItem>(result.Items);
            Options.SelectedIndex = 0;
            Suggestions.Visibility = Visibility.Visible;
            PositionCompletion();
            Options.ScrollIntoView(result.Items[0]);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error)
        {
            if (_closed || request != _completionRequest) return;
            HideCompletion();
            if (requested) await ErrorDialog.ShowAsync(Panel.XamlRoot, "Couldn’t load suggestions", error);
            else System.Diagnostics.Trace.TraceWarning($"Profile suggestions: {error.Message}");
        }
    }

    private void PositionCompletion()
    {
        if (_closed || _completion == null || Editor.ActualWidth <= 0 || Editor.ActualHeight <= 0) return;
        var caret = _completion.Cursor.Caret;
        var position = _document.GetRectFromCharacterIndex(caret, false);
        if (!double.IsFinite(position.Left) || !double.IsFinite(position.Top) || !double.IsFinite(position.Bottom))
            position = new Windows.Foundation.Rect(Editor.Padding.Left, Editor.Padding.Top, 0, Editor.FontSize);
        Suggestions.Margin = new Thickness(0);
        Suggestions.Measure(new Windows.Foundation.Size(Math.Min(400, Editor.ActualWidth), 210));
        var width = Math.Clamp(Suggestions.DesiredSize.Width, 210, 400);
        var height = Math.Clamp(Suggestions.DesiredSize.Height, 40, 210);
        var x = Math.Clamp(position.Left, 0, Math.Max(0, Editor.ActualWidth - width));
        var y = position.Bottom + 4;
        if (y + height > Editor.ActualHeight) y = position.Top - height - 4;
        y = Math.Clamp(y, 0, Math.Max(0, Editor.ActualHeight - height));
        Suggestions.Margin = new Thickness(x, y, 0, 0);
    }

    private void HideCompletion()
    {
        _completionRequest++;
        if (_completion == null) return;
        _completion = null;
        Suggestions.Visibility = Visibility.Collapsed;
        _completionClosed?.TrySetResult();
        _completionClosed = null;
        if (Validation.Text.Length > 0) ErrorBanner.Visibility = Visibility.Visible;
    }

    private void OnEditorKeyDown(object sender, KeyRoutedEventArgs args)
    {
        _typedAt = -1;
        if (_composing) return;
        if (args.Key == VirtualKey.Escape && _completion == null && FindBar.Visibility == Visibility.Visible)
        {
            CloseFind();
            args.Handled = true;
            return;
        }
        if (_profile.IsRemote || _saving) return;
        if (args.Key is VirtualKey.Z or VirtualKey.Y &&
            InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))
        {
            var redo = args.Key == VirtualKey.Y || InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift)
                .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
            _document.MoveHistory(redo);
            args.Handled = true;
            return;
        }
        if (args.Key is not (VirtualKey.Enter or VirtualKey.Tab or VirtualKey.Escape or VirtualKey.Back or VirtualKey.Delete)
            && !InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))
        {
            _typedAt = _document.SelectionStart;
            _typedLength = _document.SelectionLength;
        }
        if (_completion == null)
        {
            if (args.Key == VirtualKey.Escape) HideCompletion();
            if (args.Key == VirtualKey.Enter)
            {
                ApplyEdit(ConfigCompletion.NewLine(_document.Text, _document.SelectionStart, _document.SelectionLength));
                args.Handled = true;
            }
            return;
        }
        switch (args.Key)
        {
            case VirtualKey.Escape:
                HideCompletion();
                break;
            case VirtualKey.Up:
            case VirtualKey.Down:
                var count = _completion.Items.Length;
                Options.SelectedIndex = (Options.SelectedIndex + (args.Key == VirtualKey.Up ? -1 : 1) + count) % count;
                Options.ScrollIntoView(Options.SelectedItem);
                break;
            case VirtualKey.Tab:
            case VirtualKey.Enter:
                if (Options.SelectedItem is CompletionItem selected) AcceptCompletion(selected);
                break;
            default:
                return;
        }
        args.Handled = true;
    }

    private void OnItemClick(object sender, ItemClickEventArgs args)
    {
        if (args.ClickedItem is CompletionItem item) AcceptCompletion(item);
    }

    private void AcceptCompletion(CompletionItem selected)
    {
        if (_completion is not { } completion) return;
        var edit = completion.Apply(_document.Text, selected);
        HideCompletion();
        _applyingCompletion = true;
        try { ApplyEdit(edit); }
        finally { _applyingCompletion = false; }
        if (edit.Continue) _ = CompleteAsync(true);
    }

    private void ApplyEdit(CompletionEdit edit)
    {
        _typedAt = -1;
        if (edit.Length > 0 || edit.Text.Length > 0)
        {
            _document.Select(edit.Start, edit.Length);
            _document.SelectedText = edit.Text;
        }
        Editor.Focus(FocusState.Programmatic);
        _document.Select(edit.Caret, 0);
    }

    private void InsertSymbol(string symbol)
    {
        if (_saving || _profile.IsRemote || _composing) return;
        HideCompletion();
        _typedAt = -1;
        var text = _document.Text;
        var start = _document.SelectionStart;
        var length = _document.SelectionLength;
        var before = length == 0 ? text : text.Remove(start, length);
        var edit = ConfigCompletion.Assist(before, start, symbol);
        if (edit == null) Insert(symbol);
        else ApplyEdit(edit with { Length = edit.Length + length });
    }

    private void Insert(string value)
    {
        var start = _document.SelectionStart;
        value = value.ReplaceLineEndings("\r");
        _document.SelectedText = value;
        Editor.Focus(FocusState.Programmatic);
        _document.Select(start + value.Length, 0);
    }

    private void OnUndo(object sender, RoutedEventArgs args)
    {
        _document.MoveHistory(false);
        Editor.Focus(FocusState.Programmatic);
    }

    private void OnRedo(object sender, RoutedEventArgs args)
    {
        _document.MoveHistory(true);
        Editor.Focus(FocusState.Programmatic);
    }

    private async void OnCopy(object sender, RoutedEventArgs args)
    {
        try
        {
            var data = new DataPackage();
            data.SetText(_document.Text);
            Clipboard.SetContent(data);
            Clipboard.Flush();
        }
        catch (Exception error) { await ErrorDialog.ShowAsync(Panel.XamlRoot, "Couldn’t copy", error); }
    }

    private async void OnFormat(object sender, RoutedEventArgs args)
    {
        var input = _document.Text;
        if (string.IsNullOrWhiteSpace(input)) return;
        HideCompletion();
        try
        {
            var formatted = await Task.Run(() => Libbox.FormatConfig(input.ReplaceLineEndings("\n")).ReplaceLineEndings("\r"));
            if (_closed || _saving || _document.Text != input) return;
            if (input != formatted)
            {
                var position = _document.SelectionStart;
                _document.SelectAll();
                _document.SelectedText = formatted;
                _document.Select(Math.Min(position, formatted.Length), 0);
            }
            SetValidationError(null);
            Editor.Focus(FocusState.Programmatic);
        }
        catch (Exception error)
        {
            if (!_closed && _document.Text == input) SetValidationError(error.Message);
        }
    }

    private async void OnSaveShortcut(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        if (Save.IsEnabled) await SaveAsync();
    }

    private async void OnSave(object sender, RoutedEventArgs args) => await SaveAsync();

    private async Task<bool> SaveAsync()
    {
        _validation?.Cancel();
        HideCompletion();
        _saving = true;
        Save.IsEnabled = Commands.IsEnabled = Editor.IsEnabled = false;
        try
        {
            var current = _store.Items.FirstOrDefault(p => p.Id == _profile.Id)
                ?? throw new InvalidOperationException("Profile not found.");
            await _store.SaveAsync(current, _document.Text.ReplaceLineEndings("\n"));
            _original = _document.Text;
            Undo.IsEnabled = _document.CanUndo;
            Redo.IsEnabled = _document.CanRedo;
            UpdateTitle();
            return true;
        }
        catch (Exception error)
        {
            Save.IsEnabled = true;
            await ErrorDialog.ShowAsync(Panel.XamlRoot, "Couldn’t save profile", error);
            return false;
        }
        finally
        {
            _saving = false;
            Commands.IsEnabled = Editor.IsEnabled = true;
        }
    }
}
