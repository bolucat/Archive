using System.Runtime.InteropServices;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using SFW.Services;
using SFW.Settings;
using Windows.Graphics;
using Windows.System;
using Windows.UI.Core;
using WinRT.Interop;

namespace SFW.Terminal;

public sealed partial class TerminalWindow : Window
{
    private const double DefaultWidthDips = 960;
    private const double DefaultHeightDips = 640;
    private const double MinimumWidthDips = 480;
    private const double MinimumHeightDips = 320;

    private readonly Preferences _preferences;
    private readonly Func<SshTarget, IEnumerable<SshTarget>> _quickTargets;
    private readonly Action<SshTarget> _open;
    private bool _active;
    private bool _focusPending;
    private bool _closed;

    private TerminalSession? SelectedSession => (Tabs.SelectedItem as TabViewItem)?.Tag as TerminalSession;

    public event Action<string, string>? Notification;

    internal TerminalWindow(SshTarget target, Preferences preferences, ElementTheme theme,
        Func<SshTarget, IEnumerable<SshTarget>> quickTargets, Action<SshTarget> open)
    {
        _preferences = preferences;
        _quickTargets = quickTargets;
        _open = open;
        InitializeComponent();

        AppTheme.SetTitleBar(this, WindowTitleBar);
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "icon.ico"));
        var scale = DpiScale();
        AppWindow.Resize(new SizeInt32((int)Math.Round(DefaultWidthDips * scale), (int)Math.Round(DefaultHeightDips * scale)));
        WindowPlacement.SetMinimumSize(this, MinimumWidthDips, MinimumHeightDips);

        ApplyAppearance(theme);
        Root.Loaded += (_, _) => AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Root.ActualTheme);
        Root.ActualThemeChanged += (_, _) =>
        {
            if (!_closed) AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Root.ActualTheme);
        };
        Activated += (_, args) =>
        {
            _active = args.WindowActivationState != WindowActivationState.Deactivated;
            if (_active && _focusPending) DispatcherQueue.TryEnqueue(FocusSelected);
        };
        NewTabMenu.Closed += (_, _) =>
        {
            if (_focusPending) DispatcherQueue.TryEnqueue(FocusSelected);
        };
        Closed += (_, _) =>
        {
            _closed = true;
            foreach (TerminalSession session in Stage.Children) session.Dispose();
        };
        OpenTab(target);
    }

    private double DpiScale()
    {
        var hwnd = WindowNative.GetWindowHandle(this);
        var dpi = hwnd == 0 ? 0u : GetDpiForWindow(hwnd);
        return dpi > 0 ? dpi / 96.0 : 1.0;
    }

    [LibraryImport("user32.dll")]
    private static partial uint GetDpiForWindow(nint hwnd);

    internal void ApplyAppearance(ElementTheme theme)
    {
        if (_closed) return;
        Root.RequestedTheme = theme;
        AppTheme.ApplyCaptionButtonColors(AppWindow.TitleBar, Root.ActualTheme);
        foreach (TerminalSession session in Stage.Children) session.ApplyAppearance();
    }

    private void OpenTab(SshTarget target)
    {
        var session = new TerminalSession(target, _preferences);
        var tab = new TabViewItem { Header = session.Title, Tag = session, AllowFocusOnInteraction = false };
        session.TitleChanged += () =>
        {
            tab.Header = session.Title;
            if (session == SelectedSession) Title = session.Title;
        };
        session.CloseRequested += () => CloseTab(tab);
        session.Notification += (title, message) => Notification?.Invoke(title, message);
        session.Loaded += (_, _) =>
        {
            if (session != SelectedSession) return;
            _focusPending = true;
            DispatcherQueue.TryEnqueue(FocusSelected);
        };
        Stage.Children.Add(session);
        Tabs.TabItems.Add(tab);
        Tabs.SelectedItem = tab;
    }

    private void CloseTab(TabViewItem tab)
    {
        if (_closed || tab.Tag is not TerminalSession session) return;
        if (Tabs.TabItems.Count == 1)
        {
            Close();
            return;
        }
        Tabs.TabItems.Remove(tab);
        Stage.Children.Remove(session);
        session.Dispose();
        tab.Tag = null;
    }

    private void OnTabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args) => CloseTab(args.Tab);

    private void OnAddTab(TabView sender, object args)
    {
        if (SelectedSession is { } session) OpenTab(session.Target);
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs args)
    {
        if (_closed || SelectedSession is not { } selected) return;
        Title = selected.Title;
        foreach (TerminalSession session in Stage.Children)
            session.Visibility = session == selected ? Visibility.Visible : Visibility.Collapsed;
        _focusPending = true;
        if (selected.IsLoaded) DispatcherQueue.TryEnqueue(FocusSelected);
    }

    private void FocusSelected()
    {
        if (_closed || !_active || !_focusPending || NewTabMenu.IsOpen ||
            SelectedSession is not { IsLoaded: true } session) return;
        _focusPending = false;
        session.FocusTerminal();
    }

    private void OnNewTabMenuOpening(object? sender, object args)
    {
        NewTabMenu.Items.Clear();
        if (SelectedSession is not { } session) return;
        var current = session.Target;
        foreach (var target in _quickTargets(current).Prepend(current))
        {
            var item = new MenuFlyoutItem
            {
                Text = target.Title,
                Icon = AppIcons.Create(AppIcons.WindowConsole),
                KeyboardAcceleratorTextOverride = target == current ? "Ctrl+Shift+T" : "",
            };
            item.Click += (_, _) => OpenTab(target);
            NewTabMenu.Items.Add(item);
        }
        NewTabMenu.Items.Add(new MenuFlyoutSeparator());
        var window = new MenuFlyoutItem
        {
            Text = "New window",
            Icon = AppIcons.Create(AppIcons.Open),
            KeyboardAcceleratorTextOverride = "Ctrl+Shift+N",
        };
        window.Click += (_, _) => _open(current);
        NewTabMenu.Items.Add(window);
    }

    private void OnRootPreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        static bool Held(VirtualKey key) => (InputKeyboardSource.GetKeyStateForCurrentThread(key) & CoreVirtualKeyStates.Down) != 0;
        if (e.Handled || !Held(VirtualKey.Control) || Held(VirtualKey.Menu) ||
            Tabs.SelectedItem is not TabViewItem { Tag: TerminalSession session } tab) return;
        var shift = Held(VirtualKey.Shift);
        switch (e.Key)
        {
            case VirtualKey.T when shift: OpenTab(session.Target); break;
            case VirtualKey.N when shift: _open(session.Target); break;
            case VirtualKey.W when shift:
            case VirtualKey.F4 when !shift: CloseTab(tab); break;
            case VirtualKey.Tab:
                var count = Tabs.TabItems.Count;
                Tabs.SelectedIndex = (Tabs.SelectedIndex + (shift ? -1 : 1) + count) % count;
                break;
            case VirtualKey.Add or (VirtualKey)0xBB: session.Zoom(1); break;
            case VirtualKey.Subtract or (VirtualKey)0xBD: session.Zoom(-1); break;
            case VirtualKey.Number0 or VirtualKey.NumberPad0: session.Zoom(0); break;
            default: return;
        }
        e.Handled = true;
    }
}
