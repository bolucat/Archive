using System.Text;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using SFW.Services;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI.Core;
using WinRT.Interop;

namespace SFW.Activity;

public sealed partial class LogsPage : UserControl
{
    private const int VisibleLimit = 1000;
    private const int TrimThreshold = 1250;

    private readonly RuntimeController _runtime;
    private readonly Window _window;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private readonly ToggleButton _searchToggle;
    private readonly Button _pauseButton;
    private readonly FontIcon _pauseGlyph = AppIcons.Create(AppIcons.Pause);
    private readonly List<LogLine> _filtered = [];
    private long _read;
    private bool _paused;
    private int _levelIndex;
    private int _threshold;
    private string _query = "";
    private bool _dark;
    private int _rendered;
    private int _highlightOffset;
    private TextHighlighter? _highlighter;

    internal FrameworkElement Actions { get; }

    internal LogsPage(Window window, RuntimeController runtime)
    {
        _window = window;
        _runtime = runtime;
        InitializeComponent();

        _searchToggle = new ToggleButton
        {
            Height = 32,
            Width = 32,
            Padding = new Thickness(0),
            Content = AppIcons.Create(AppIcons.Search),
        };
        ToolTipService.SetToolTip(_searchToggle, "Search");
        AutomationProperties.SetName(_searchToggle, "Search");
        _searchToggle.Checked += (_, _) =>
        {
            Search.Visibility = Visibility.Visible;
            Search.Focus(FocusState.Programmatic);
        };
        _searchToggle.Unchecked += (_, _) =>
        {
            Search.Visibility = Visibility.Collapsed;
            if (Search.Text.Length > 0) Search.Text = "";
            else Refresh(forceScroll: true);
        };

        _pauseButton = new Button
        {
            Height = 32,
            Width = 32,
            Padding = new Thickness(0),
            Content = _pauseGlyph,
        };
        _pauseButton.Click += PauseClick;
        UpdatePauseButton();

        var more = new Button
        {
            Height = 32,
            Width = 32,
            Padding = new Thickness(0),
            Content = AppIcons.Create(AppIcons.MoreHorizontal),
        };
        more.Click += (_, _) => OptionsMenu.ShowAt(more);
        ToolTipService.SetToolTip(more, "More options");
        AutomationProperties.SetName(more, "More options");

        Actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children = { _searchToggle, _pauseButton, more },
        };

        SyncLevelChecks();
        _timer.Tick += (_, _) => Refresh(forceScroll: false);
        runtime.LogsUpdated += () =>
        {
            if (IsLoaded && !_paused && !_timer.IsEnabled) _timer.Start();
        };
        runtime.Changed += () =>
        {
            if (IsLoaded && _rendered == 0) UpdateEmptyState(_query);
        };
        runtime.ClientChanged += _ => SetPaused(false);
        Loaded += (_, _) => Refresh(forceScroll: true);
        Unloaded += (_, _) => _timer.Stop();
        ActualThemeChanged += (_, _) => Refresh(forceScroll: false);
    }

    private void SyncLevelChecks()
    {
        LevelDefault.IsChecked = _levelIndex == 0;
        LevelError.IsChecked = _levelIndex == 1;
        LevelWarning.IsChecked = _levelIndex == 2;
        LevelInfo.IsChecked = _levelIndex == 3;
        LevelDebug.IsChecked = _levelIndex == 4;
        LevelTrace.IsChecked = _levelIndex == 5;
    }

    private void OptionsMenuOpening(object? sender, object e)
    {
        SyncLevelChecks();
        if (_query != Search.Text.Trim()) Refresh(forceScroll: true);
        CopyItem.IsEnabled = SaveItem.IsEnabled = ShareItem.IsEnabled = _filtered.Count > 0;
        ClearItem.IsEnabled = _runtime.Client != null || _runtime.Logs.Count > 0;
    }

    private void LevelMenuClick(object sender, RoutedEventArgs e)
    {
        var next = ReferenceEquals(sender, LevelError) ? 1
            : ReferenceEquals(sender, LevelWarning) ? 2
            : ReferenceEquals(sender, LevelInfo) ? 3
            : ReferenceEquals(sender, LevelDebug) ? 4
            : ReferenceEquals(sender, LevelTrace) ? 5
            : 0;
        if (next == _levelIndex) return;
        _levelIndex = next;
        Refresh(forceScroll: true);
    }

    private void PauseClick(object sender, RoutedEventArgs e) => SetPaused(!_paused);

    private void SetPaused(bool pause)
    {
        if (pause == _paused) return;
        if (pause) Refresh(forceScroll: false);
        _paused = pause;
        UpdatePauseButton();
        if (!pause) Refresh(forceScroll: true);
    }

    private void UpdatePauseButton()
    {
        var label = _paused ? "Resume" : "Pause";
        _pauseGlyph.Glyph = _paused ? AppIcons.Play : AppIcons.Pause;
        _pauseButton.Style = (Style)Application.Current.Resources[_paused ? "AccentButtonStyle" : "DefaultButtonStyle"];
        ToolTipService.SetToolTip(_pauseButton, label);
        AutomationProperties.SetName(_pauseButton, label);
    }

    private void CopyClick(object sender, RoutedEventArgs e) => Export("copy");
    private void SaveClick(object sender, RoutedEventArgs e) => Export("save");
    private void ShareClick(object sender, RoutedEventArgs e) => Export("share");

    private async void Export(string action)
    {
        try
        {
            var text = string.Join(Environment.NewLine, _filtered.Select(line => line.Plain));
            var name = $"logs-{DateTime.Now:yyyy-MM-dd-HH.mm.ss}.txt";
            if (action == "copy")
            {
                var data = new DataPackage();
                data.SetText(text);
                Clipboard.SetContent(data);
                Clipboard.Flush();
            }
            else if (action == "share")
            {
                await FileShareDialog.ShowAsync(_window, name, Encoding.UTF8.GetBytes(text));
            }
            else
            {
                var picker = new FileSavePicker { SuggestedFileName = name };
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(_window));
                picker.FileTypeChoices.Add("Text", new List<string> { ".txt", ".log" });
                if (await picker.PickSaveFileAsync() is { } file) await File.WriteAllTextAsync(file.Path, text);
            }
        }
        catch (Exception error)
        {
            await ErrorDialog.ShowAsync(_window.Content.XamlRoot, "Export failed", error);
        }
    }

    private async void ClearClick(object sender, RoutedEventArgs e)
    {
        if (_runtime.Client != null)
        {
            if (!await _runtime.RunAsync(c => c.ClearLogs())) return;
        }
        else _runtime.Logs.Clear();
        if (_paused) SetPaused(false);
        else Refresh(forceScroll: true);
    }

    private void Filter(object sender, TextChangedEventArgs e)
    {
        if (!IsLoaded) return;
        _timer.Stop();
        if (Search.Text.Length == 0) Refresh(forceScroll: true);
        else _timer.Start();
    }

    private void SearchKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Escape) return;
        _searchToggle.IsChecked = false;
        e.Handled = true;
    }

    private void PageKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.F
            && InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(CoreVirtualKeyStates.Down))
        {
            _searchToggle.IsChecked = true;
            Search.Focus(FocusState.Programmatic);
            Search.SelectAll();
            e.Handled = true;
        }
    }

    private bool Matches(LogLine line) => line.Entry.Level <= _threshold
        && (_query.Length == 0 || line.Plain.Contains(_query, StringComparison.OrdinalIgnoreCase));

    private bool FilterLogs(string query, int threshold, out int expired)
    {
        var logs = _runtime.Logs;
        expired = 0;
        if (_query != query || _threshold != threshold)
        {
            _query = query;
            _threshold = threshold;
            if (!_paused) _read = _runtime.LogsWritten;
            _filtered.Clear();
            foreach (var line in logs)
            {
                if (line.Sequence >= _read) break;
                if (Matches(line)) _filtered.Add(line);
            }
            return true;
        }
        if (_paused) return false;
        var first = _runtime.LogsWritten - logs.Count;
        while (expired < _filtered.Count && _filtered[expired].Sequence < first) expired++;
        _filtered.RemoveRange(0, expired);
        for (var i = (int)Math.Max(0, _read - first); i < logs.Count; i++)
        {
            if (Matches(logs[i])) _filtered.Add(logs[i]);
        }
        _read = _runtime.LogsWritten;
        return false;
    }

    private void Refresh(bool forceScroll)
    {
        _timer.Stop();
        if (!IsLoaded) return;

        var query = Search.Text.Trim();
        var threshold = _levelIndex <= 0 ? _runtime.DefaultLevel : _levelIndex + 1;
        var dark = ActualTheme == ElementTheme.Dark;
        var previous = _filtered.Count;
        var rebuilt = FilterLogs(query, threshold, out var expired);
        var count = _filtered.Count;
        int drop, appended;
        if (rebuilt || _dark != dark)
        {
            drop = _rendered;
            appended = Math.Min(count, VisibleLimit);
        }
        else
        {
            var kept = Math.Min(_rendered, previous - expired);
            appended = count - previous + expired;
            if (kept + appended > TrimThreshold)
            {
                appended = Math.Min(appended, VisibleLimit);
                kept = Math.Min(kept, VisibleLimit - appended);
            }
            drop = _rendered - kept;
        }
        _dark = dark;
        if (drop == 0 && appended == 0)
        {
            if (_rendered == 0) UpdateEmptyState(query);
            return;
        }

        var wasEmpty = _rendered == 0;
        var scroll = !_paused && (forceScroll || rebuilt || wasEmpty
            || Scroller.VerticalOffset >= Scroller.ScrollableHeight - 44);
        var inlines = LogText.Inlines;
        if (drop == _rendered) inlines.Clear();
        else
        {
            for (var i = 0; i < drop * 2; i++) inlines.RemoveAt(0);
        }
        _rendered -= drop;
        for (var i = count - appended; i < count; i++)
        {
            if (_rendered++ > 0) inlines.Add(new Run { Text = "\n" });
            inlines.Add(LogFormatting.CreateLine(_filtered[i], dark));
        }

        if (_highlighter != null) LogText.TextHighlighters.Clear();
        if (drop > 0 || rebuilt)
        {
            _highlighter = null;
            _highlightOffset = 0;
        }
        if (query.Length > 0 && _rendered > 0)
        {
            var first = _highlighter == null ? count - _rendered : count - appended;
            _highlighter ??= LogFormatting.CreateHighlighter();
            _highlightOffset = LogFormatting.AddHighlights(_highlighter, _filtered, first, query, _highlightOffset);
            LogText.TextHighlighters.Add(_highlighter);
        }

        if (wasEmpty || _rendered == 0) UpdateEmptyState(query);
        if (scroll && _rendered > 0)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                if (!_paused && IsLoaded && _rendered > 0)
                    Scroller.ChangeView(null, Scroller.ScrollableHeight, null, true);
            });
        }
    }

    private void UpdateEmptyState(string query)
    {
        if (_rendered > 0)
        {
            EmptyPanel.Visibility = Visibility.Collapsed;
            EmptySpinner.IsActive = false;
            EmptySpinner.Visibility = Visibility.Collapsed;
            return;
        }
        var connecting = _runtime.Phase == ServicePhase.Connecting;
        EmptySpinner.IsActive = connecting && query.Length == 0;
        EmptySpinner.Visibility = connecting && query.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        EmptyText.Text = query.Length > 0 ? "No matching logs" : _runtime.Phase switch
        {
            ServicePhase.Connecting => "Connecting…",
            ServicePhase.NotInstalled => "Service not installed",
            ServicePhase.NotRunning => "Service not running",
            ServicePhase.OwnedByOtherUser => "Service in use by another user",
            ServicePhase.Unavailable => "Service unavailable",
            _ => "Empty logs",
        };
        EmptyPanel.Visibility = Visibility.Visible;
    }
}
