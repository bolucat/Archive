using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using SFW.Services;
using Windows.Foundation;

namespace SFW.Activity;

public sealed partial class GroupCard : UserControl
{
    private readonly RuntimeController _runtime;
    private OutboundGroup _group;
    private OutboundRows? _rows;
    private double _headerOffset;
    private readonly Stopwatch _clock = new();
    private double _position;
    private double _dotsHeight;
    private double _choicesHeight;
    private bool _expanded;
    private bool? _pendingExpand;
    private string? _pendingSelection;

    internal bool IsExpanded => _expanded || _clock.IsRunning;
    internal string GroupTag => _group.Tag;
    internal event Action? ExpandedChanged;

    internal GroupCard(RuntimeController runtime)
    {
        _runtime = runtime;
        InitializeComponent();
        ActualThemeChanged += (_, _) => _rows?.Update(_group, _pendingSelection, ActualTheme == ElementTheme.Dark);
        BodyRoot.SizeChanged += (_, _) =>
        {
            if (_clock.IsRunning || _headerOffset > 0) UpdateClip();
        };
        Unloaded += (_, _) =>
        {
            if (_clock.IsRunning) FinishTransition();
        };
    }

    internal void SetHeaderOffset(double offset)
    {
        offset = Math.Min(offset, BodyRoot.ActualHeight);
        if (_headerOffset == offset) return;
        HeaderTransform.Y = _headerOffset = offset;
        UpdateClip();
    }

    private void UpdateClip()
    {
        if (_headerOffset == 0 && !_clock.IsRunning)
        {
            BodyRoot.Clip = null;
            return;
        }

        var clip = BodyRoot.Clip ??= new RectangleGeometry();
        clip.Rect = new Rect(0, _headerOffset, BodyRoot.ActualWidth, Math.Max(0, BodyRoot.ActualHeight - _headerOffset));
    }

    internal void Update(OutboundGroup group)
    {
        var first = _rows == null;
        if (first) Title.Text = group.Tag;
        if (first || group.Type != _group.Type) TypeLabel.Text = OutboundRow.DisplayType(group.Type);
        _group = group;
        if (_pendingExpand == group.IsExpand) _pendingExpand = null;
        if (_pendingSelection == group.Selected) _pendingSelection = null;

        var count = group.Items?.Length ?? 0;
        var resized = _rows == null || _rows.Items.Count != count;
        if (resized) _rows = new OutboundRows(count);
        _rows!.Update(group, _pendingSelection, ActualTheme == ElementTheme.Dark);
        if (resized)
        {
            Count.Text = count.ToString();
            if (!first)
            {
                if (!_expanded || _clock.IsRunning) Dots.ItemsSource = _rows.Items;
                if (_expanded || _clock.IsRunning) Choices.ItemsSource = _rows.Items;
            }
        }

        var expanded = _pendingExpand ?? group.IsExpand;
        if (first || expanded != _expanded) SetExpanded(expanded);
    }

    private void SetExpanded(bool expanded, bool animate = false)
    {
        _expanded = expanded;
        var repeater = expanded ? Choices : Dots;
        repeater.ItemsSource ??= _rows!.Items;
        var action = expanded ? "Collapse" : "Expand";
        AutomationProperties.SetName(ExpandButton, action);
        ToolTipService.SetToolTip(ExpandButton, action);
        if (!animate || BodyRoot.ActualWidth == 0)
        {
            FinishTransition();
            return;
        }

        if (_clock.IsRunning) return;
        var currentHeight = BodyRoot.ActualHeight;
        BodyRoot.Height = currentHeight;
        BodyRoot.IsHitTestVisible = false;
        FrameworkElement target = expanded ? Choices : DotsHost;
        target.Visibility = Visibility.Visible;

        var border = BodyRoot.BorderThickness;
        target.Measure(new Size(BodyRoot.ActualWidth - border.Left - border.Right, double.PositiveInfinity));
        var targetHeight = target.DesiredSize.Height + border.Bottom;
        _dotsHeight = expanded ? currentHeight : targetHeight;
        _choicesHeight = expanded ? targetHeight : currentHeight;
        _clock.Restart();
        UpdateClip();
        DrawTransition();
        CompositionTarget.Rendering += OnRendering;
    }

    private void OnRendering(object? sender, object args)
    {
        var step = _clock.Elapsed.TotalMilliseconds / 250;
        _clock.Restart();
        _position = Math.Clamp(_position + (_expanded ? step : -step), 0, 1);
        if (_position == (_expanded ? 1 : 0)) FinishTransition();
        else DrawTransition();
    }

    private void DrawTransition()
    {
        var progress = (1 - Math.Cos(Math.PI * _position)) / 2;
        BodyRoot.Height = _dotsHeight + (_choicesHeight - _dotsHeight) * progress;
        DotsHost.Opacity = ExpandIcon.Opacity = 1 - progress;
        Choices.Opacity = CollapseIcon.Opacity = progress;
    }

    private void FinishTransition()
    {
        if (_clock.IsRunning)
        {
            CompositionTarget.Rendering -= OnRendering;
            _clock.Reset();
        }
        _position = _expanded ? 1 : 0;
        BodyRoot.Height = double.NaN;
        BodyRoot.IsHitTestVisible = true;
        DotsHost.Opacity = ExpandIcon.Opacity = 1 - _position;
        Choices.Opacity = CollapseIcon.Opacity = _position;
        DotsHost.Visibility = _expanded ? Visibility.Collapsed : Visibility.Visible;
        Choices.Visibility = _expanded ? Visibility.Visible : Visibility.Collapsed;
        if (_expanded) Dots.ItemsSource = null;
        else Choices.ItemsSource = null;
        if (!_expanded && _headerOffset > 0) SetHeaderOffset(0);
        else UpdateClip();
    }

    private async void ToggleExpand(object sender, RoutedEventArgs e)
    {
        var expanded = !_expanded;
        SetExpanded(expanded, animate: true);
        ExpandedChanged?.Invoke();
        var previous = _pendingExpand;
        _pendingExpand = expanded;
        var tag = _group.Tag;
        if (!await _runtime.RunAsync(c => c.SetGroupExpand(tag, expanded)) && _pendingExpand == expanded)
        {
            _pendingExpand = previous;
            SetExpanded(previous ?? _group.IsExpand);
            ExpandedChanged?.Invoke();
        }
    }

    private async void SelectItem(object sender, RoutedEventArgs e)
    {
        if (!_group.Selectable || sender is not FrameworkElement { DataContext: OutboundRow item } || item.Selected) return;
        var previous = _pendingSelection;
        var outbound = item.Tag;
        _pendingSelection = outbound;
        _rows!.Update(_group, outbound, ActualTheme == ElementTheme.Dark);
        var tag = _group.Tag;
        if (!await _runtime.RunAsync(c => c.SelectOutbound(tag, outbound)) && _pendingSelection == outbound)
        {
            _pendingSelection = previous;
            _rows.Update(_group, previous, ActualTheme == ElementTheme.Dark);
        }
    }

    private async void TestGroup(object sender, RoutedEventArgs e)
    {
        var tag = _group.Tag;
        Test.IsEnabled = false;
        TestGlyph.Visibility = Visibility.Collapsed;
        Testing.Visibility = Visibility.Visible;
        Testing.IsActive = true;
        await _runtime.RunAsync(c => c.URLTest(tag));
        Testing.IsActive = false;
        Testing.Visibility = Visibility.Collapsed;
        TestGlyph.Visibility = Visibility.Visible;
        Test.IsEnabled = true;
    }

    private void ItemMenu(UIElement sender, ContextRequestedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: OutboundRow item } element) return;
        var tag = item.Tag;
        var test = new MenuFlyoutItem { Text = "URL test", Icon = AppIcons.Create(AppIcons.TopSpeed) };
        test.Click += async (_, _) => await _runtime.RunAsync(c => c.URLTest(tag));
        var menu = new MenuFlyout
        {
            Items = { new MenuFlyoutItem { Text = tag, IsEnabled = false }, new MenuFlyoutSeparator(), test },
        };
        if (e.TryGetPosition(element, out var point)) menu.ShowAt(element, new FlyoutShowOptions { Position = point });
        else menu.ShowAt(element);
        e.Handled = true;
    }
}
