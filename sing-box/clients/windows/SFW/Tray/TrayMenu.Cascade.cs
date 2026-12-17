using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.Graphics;
using Windows.System;
using WinRT.Interop;

namespace SFW.Tray;

internal sealed partial class TrayMenu
{
    private const int MaxDepth = 3;

    private sealed class Level(Control? anchor)
    {
        public readonly Control? Anchor = anchor;
        // Without an owning MenuFlyout, WinUI skips automatic dismissal on invoke.
        // The presenter still requires an IVector<MenuFlyoutItemBase> to lay out icons and accelerators.
        public readonly MenuFlyoutPresenter Presenter = new() { Background = new SolidColorBrush(Colors.Transparent) };
        public readonly Popup Popup = new() { ShouldConstrainToRootBounds = false, SystemBackdrop = new DesktopAcrylicBackdrop() };
        public readonly List<MenuFlyoutItemBase> Items = [];
        public Action Update = null!;

        public void ResetRows(int start)
        {
            Presenter.ItemsSource = null;
            Items.RemoveRange(start, Items.Count - start);
        }

        public void Refresh()
        {
            Update();
            Presenter.ItemsSource ??= Items;
        }

        public void FocusFirst(FocusState state)
        {
            Items.OfType<MenuFlyoutItem>().FirstOrDefault(item => item.Visibility == Visibility.Visible && item.IsEnabled)?.Focus(state);
        }
    }

    private readonly List<Level> _levels = [];
    private readonly DispatcherTimer _hover = new() { Interval = TimeSpan.FromMilliseconds(350) };
    private Window? _host;
    private Rect _work;
    private bool _above;
    private bool _left;
    private Action? _openBranch;

    public long HiddenAt { get; private set; }
    public bool IsOpen => _host != null;

    internal void Show(RectInt32 icon, ElementTheme theme)
    {
        Destroy();
        var area = DisplayArea.GetFromRect(icon, DisplayAreaFallback.Nearest);
        var work = area.WorkArea;
        var outer = area.OuterBounds;
        work.X += outer.X;
        work.Y += outer.Y;
        var x = Math.Clamp(icon.X + icon.Width / 2, work.X, work.X + work.Width - 1);
        var y = Math.Clamp(icon.Y + icon.Height / 2, work.Y, work.Y + work.Height - 1);
        _above = y >= work.Y + work.Height / 2;
        _left = x >= work.X + work.Width / 2;
        if (icon.Y >= work.Y && icon.Y + icon.Height <= work.Y + work.Height)
            y = _above ? icon.Y : icon.Y + icon.Height;
        var root = new Grid { RequestedTheme = theme };
        var host = new Window { Title = "sing-box", Content = root };
        host.AppWindow.SetPresenter(OverlappedPresenter.CreateForContextMenu());
        host.AppWindow.IsShownInSwitchers = false;
        var window = WindowNative.GetWindowHandle(host);
        const int gwlExStyle = -20;
        const nint wsExLayered = 0x80000, wsExToolWindow = 0x80;
        const uint lwaAlpha = 2;
        SetWindowLongPtr(window, gwlExStyle, GetWindowLongPtr(window, gwlExStyle) | wsExLayered | wsExToolWindow);
        SetLayeredWindowAttributes(window, 0, 0, lwaAlpha);
        host.AppWindow.MoveAndResize(new RectInt32(x, y, 1, 1));
        root.Loaded += (_, _) =>
        {
            if (_host != host) return;
            var scale = root.XamlRoot.RasterizationScale;
            _work = new Rect((work.X - x) / scale, (work.Y - y) / scale, work.Width / scale, work.Height / scale);
            ShowLevel(null, MainMenu);
        };
        host.Activated += (_, args) =>
        {
            if (_host == host && args.WindowActivationState == WindowActivationState.Deactivated) Hide();
        };
        _host = host;
        _runtime.Changed += Refresh;
        _runtime.GroupsUpdated += Refresh;
        _profiles.Changed += Refresh;
        _hover.Tick += Hover;
        host.Activate();
        SetForegroundWindow(window);
    }

    private void ShowLevel(Control? anchor, Action<Level> build, bool keyboard = false)
    {
        var level = new Level(anchor);
        var presenter = level.Presenter;
        var popup = level.Popup;
        var root = (FrameworkElement)_host!.Content;
        presenter.RequestedTheme = root.RequestedTheme;
        presenter.MaxHeight = _work.Height;
        var available = _work.Width;
        if (_levels.Count > 0)
        {
            var parent = _levels[^1];
            available = _left ? parent.Popup.HorizontalOffset - _work.Left
                : _work.Right - parent.Popup.HorizontalOffset - parent.Presenter.DesiredSize.Width;
        }
        presenter.MaxWidth = Math.Min(456, Math.Floor(available / (MaxDepth - _levels.Count)));
        build(level);
        level.Refresh();
        presenter.PreviewKeyDown += KeyDown;
        presenter.SizeChanged += (_, _) => Arrange();
        popup.XamlRoot = root.XamlRoot;
        popup.Child = presenter;
        if (keyboard) popup.Opened += (_, _) => level.FocusFirst(FocusState.Keyboard);
        if (anchor == null)
        {
            popup.IsLightDismissEnabled = true;
            popup.Opened += (_, _) => level.FocusFirst(FocusState.Programmatic);
            popup.Closed += (_, _) =>
            {
                if (_levels.Contains(level)) Hide();
            };
        }
        presenter.Measure(new Size(presenter.MaxWidth, presenter.MaxHeight));
        _levels.Add(level);
        Arrange();
        popup.IsOpen = true;
    }

    private void Arrange()
    {
        if (_levels.Count == 0) return;
        var root = _levels[0].Presenter.DesiredSize;
        var bottom = Math.Min(_work.Bottom, Math.Max(_work.Top + root.Height, _above ? 0 : root.Height));
        var reserve = Math.Min(_work.Width / MaxDepth, 192) * (MaxDepth - 1);
        var min = _work.Left + (_left ? reserve : 0);
        var max = _work.Right - root.Width - (_left ? 0 : reserve);
        var x = Math.Clamp(0, min, Math.Max(min, max));
        Level? parent = null;
        foreach (var level in _levels)
        {
            var presenter = level.Presenter;
            if (parent != null)
            {
                if (presenter.MaxHeight != bottom - _work.Top)
                {
                    presenter.MaxHeight = bottom - _work.Top;
                    presenter.Measure(new Size(presenter.MaxWidth, presenter.MaxHeight));
                }
                x += _left ? -presenter.DesiredSize.Width : parent.Presenter.DesiredSize.Width;
            }
            level.Popup.HorizontalOffset = x;
            level.Popup.VerticalOffset = bottom - presenter.DesiredSize.Height;
            parent = level;
        }
    }

    private MenuFlyoutItem Branch(Level level, string text, Action<Level> build, string? glyph = null)
    {
        var item = new MenuFlyoutItem { Text = text, Style = AppTheme.Style("TrayMenuBranchStyle") };
        if (glyph != null) item.Icon = AppIcons.Create(glyph);
        item.Click += (_, _) => Expand(level, item, build, item.FocusState == FocusState.Keyboard);
        double lastX = 0;
        item.PointerEntered += (_, args) =>
        {
            if (args.Pointer.PointerDeviceType == Microsoft.UI.Input.PointerDeviceType.Touch || IsExpanded(item)) return;
            lastX = args.GetCurrentPoint(level.Presenter).Position.X;
            _openBranch = () => Expand(level, item, build, false);
            _hover.Start();
        };
        item.PointerMoved += (_, args) =>
        {
            if (_openBranch == null || _levels[^1] == level) return;
            var x = args.GetCurrentPoint(level.Presenter).Position.X;
            if (_left ? x < lastX : x > lastX)
            {
                _hover.Stop();
                _hover.Start();
            }
            lastX = x;
        };
        item.PointerExited += (_, _) => CancelHover();
        item.PreviewKeyDown += (_, args) =>
        {
            if (args.Key != VirtualKey.Right) return;
            args.Handled = true;
            Expand(level, item, build, true);
        };
        level.Items.Add(item);
        return item;
    }

    private void Hover(object? sender, object e)
    {
        var open = _openBranch;
        CancelHover();
        open?.Invoke();
    }

    private void CancelHover()
    {
        _hover.Stop();
        _openBranch = null;
    }

    private bool IsExpanded(Control anchor) => _levels.Any(level => level.Anchor == anchor);

    private void Expand(Level parent, Control anchor, Action<Level> build, bool keyboard)
    {
        CancelHover();
        var index = _levels.IndexOf(parent) + 1;
        if (index == 0 || !anchor.IsLoaded || !anchor.IsEnabled || anchor.Visibility != Visibility.Visible) return;
        if (!IsExpanded(anchor))
        {
            if (!keyboard) anchor.Focus(FocusState.Pointer);
            CloseFrom(index);
            ShowLevel(anchor, build, keyboard);
            VisualStateManager.GoToState(anchor, "Expanded", false);
        }
        else if (keyboard) _levels[index].FocusFirst(FocusState.Keyboard);
    }

    private void KeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key != VirtualKey.Escape && args.Key != VirtualKey.Left) return;
        args.Handled = true;
        if (_levels.Count > 1)
        {
            var anchor = _levels[^1].Anchor!;
            CloseFrom(_levels.Count - 1);
            anchor.Focus(FocusState.Keyboard);
        }
        else if (args.Key == VirtualKey.Escape) Hide();
    }

    private void CloseFrom(int index)
    {
        CancelHover();
        while (_levels.Count > index)
        {
            var level = _levels[^1];
            _levels.RemoveAt(_levels.Count - 1);
            if (level.Anchor != null) VisualStateManager.GoToState(level.Anchor, "Collapsed", false);
            level.Popup.IsOpen = false;
        }
    }

    public void Hide()
    {
        if (_host is not { } host) return;
        DestroyState();
        host.DispatcherQueue.TryEnqueue(() => host.Close());
    }

    internal void Destroy()
    {
        if (_host is not { } host) return;
        DestroyState();
        host.Close();
    }

    private void DestroyState()
    {
        _host = null;
        HiddenAt = Environment.TickCount64;
        _runtime.Changed -= Refresh;
        _runtime.GroupsUpdated -= Refresh;
        _profiles.Changed -= Refresh;
        _refreshPending = false;
        _hover.Tick -= Hover;
        CloseFrom(0);
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetForegroundWindow(nint window);

    [LibraryImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static partial nint GetWindowLongPtr(nint window, int index);

    [LibraryImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static partial nint SetWindowLongPtr(nint window, int index, nint value);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetLayeredWindowAttributes(nint window, uint key, byte alpha, uint flags);
}
