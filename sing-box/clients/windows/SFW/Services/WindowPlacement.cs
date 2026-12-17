using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using SFW.Settings;
using Windows.Graphics;
using WinRT.Interop;

namespace SFW.Services;

internal sealed unsafe partial class WindowPlacement : IDisposable
{
    private const string Key = "main_window_state";
    private const double DefaultWidthDips = 1100;
    private const double DefaultHeightDips = 780;
    private const double MinWidthDips = 680;
    private const double MinHeightDips = 480;
    private const nuint MinimumSizeSubclassId = 0x5346_574Du;
    private const uint WmGetMinMaxInfo = 0x0024;

    private readonly Window _host;
    private readonly AppWindow _window;
    private readonly Preferences _preferences;
    private readonly DispatcherQueueTimer _save;
    private RectInt32? _bounds;
    private RectInt32? _displayOuterBounds;
    private ulong _displayId;
    private bool _maximized;
    private bool _pendingMaximize;
    private bool _shown;

    public WindowPlacement(Window window, Preferences preferences)
    {
        _host = window;
        _window = window.AppWindow;
        _preferences = preferences;
        _save = window.DispatcherQueue.CreateTimer();
        _save.IsRepeating = false;
        _save.Interval = TimeSpan.FromMilliseconds(400);
        _save.Tick += (_, _) => Save();

        SetMinimumSize(window, MinWidthDips, MinHeightDips);
        Restore();
        _window.Changed += OnChanged;
    }

    public static void SetMinimumSize(Window window, double minWidthDips, double minHeightDips)
    {
        var hwnd = WindowNative.GetWindowHandle(window);
        if (hwnd == 0) return;
        var handle = GCHandle.Alloc(new MinimumSize(minWidthDips, minHeightDips));
        if (!SetWindowSubclass(hwnd, &MinimumSizeSubclassProc, MinimumSizeSubclassId, (nuint)GCHandle.ToIntPtr(handle)))
        {
            handle.Free();
            return;
        }
        window.Closed += (_, _) =>
        {
            _ = RemoveWindowSubclass(hwnd, &MinimumSizeSubclassProc, MinimumSizeSubclassId);
            if (handle.IsAllocated) handle.Free();
        };
    }

    public void OnShown()
    {
        if (_shown) return;
        _shown = true;
        if (_pendingMaximize)
        {
            _pendingMaximize = false;
            if (_window.Presenter is OverlappedPresenter presenter) presenter.Maximize();
        }
    }

    private void Restore()
    {
        var saved = _preferences.ReadJson(Key);
        if (saved is { ValueKind: JsonValueKind.Object } state && TryParseSaved(state, out var placement))
        {
            if (ResolveDisplayArea(placement) is { } display)
            {
                var work = display.WorkArea;
                var scale = Scale(display);
                var minWidthPx = Math.Min((int)Math.Round(MinWidthDips * scale), work.Width);
                var minHeightPx = Math.Min((int)Math.Round(MinHeightDips * scale), work.Height);
                var width = Math.Clamp(placement.Width, minWidthPx, work.Width);
                var height = Math.Clamp(placement.Height, minHeightPx, work.Height);

                var intersectsWork =
                    placement.X < (long)work.X + work.Width &&
                    (long)placement.X + placement.Width > work.X &&
                    placement.Y < (long)work.Y + work.Height &&
                    (long)placement.Y + placement.Height > work.Y;
                var x = intersectsWork
                    ? Math.Clamp(placement.X, work.X, work.X + work.Width - width)
                    : work.X + (work.Width - width) / 2;
                var y = intersectsWork
                    ? Math.Clamp(placement.Y, work.Y, work.Y + work.Height - height)
                    : work.Y + (work.Height - height) / 2;

                var restored = new RectInt32(x, y, width, height);
                _window.MoveAndResize(restored);
                _bounds = restored;
                _maximized = placement.Maximized;
                _pendingMaximize = placement.Maximized;
                _displayOuterBounds = display.OuterBounds;
                _displayId = display.DisplayId.Value;
                return;
            }
        }

        var defaultDisplay = DisplayArea.GetFromWindowId(_window.Id, DisplayAreaFallback.Primary);
        var defaultScale = defaultDisplay != null ? Scale(defaultDisplay) : WindowDpiScale(WindowNative.GetWindowHandle(_host));
        var widthPx = (int)Math.Round(DefaultWidthDips * defaultScale);
        var heightPx = (int)Math.Round(DefaultHeightDips * defaultScale);
        if (defaultDisplay != null)
        {
            var work = defaultDisplay.WorkArea;
            var width = Math.Min(widthPx, work.Width);
            var height = Math.Min(heightPx, work.Height);
            var restored = new RectInt32(
                work.X + (work.Width - width) / 2,
                work.Y + (work.Height - height) / 2,
                width,
                height);
            _window.MoveAndResize(restored);
            _bounds = restored;
            _displayOuterBounds = defaultDisplay.OuterBounds;
            _displayId = defaultDisplay.DisplayId.Value;
        }
        else
        {
            _window.Resize(new SizeInt32(widthPx, heightPx));
        }
    }

    private bool TryParseSaved(JsonElement state, out SavedPlacement placement)
    {
        placement = default;
        if (!TryInt(state, "x", out var x) ||
            !TryInt(state, "y", out var y) ||
            !TryInt(state, "width", out var width) || width <= 0 ||
            !TryInt(state, "height", out var height) || height <= 0)
        {
            return false;
        }
        if (!TryInt(state, "displayWidth", out var displayWidth) || !TryInt(state, "displayHeight", out var displayHeight) ||
            displayWidth <= 0 || displayHeight <= 0)
        {
            // Electron saved the window rectangle in device-independent pixels without the display it was on.
            var scale = Scale(DisplayArea.Primary);
            x = (int)Math.Round(x * scale);
            y = (int)Math.Round(y * scale);
            width = (int)Math.Round(width * scale);
            height = (int)Math.Round(height * scale);
            displayWidth = displayHeight = 0;
        }
        TryInt(state, "displayX", out var displayX);
        TryInt(state, "displayY", out var displayY);
        var displayId = state.TryGetProperty("displayId", out var idElement) && idElement.ValueKind == JsonValueKind.Number &&
            idElement.TryGetUInt64(out var parsedId) ? parsedId : 0UL;
        var maximized = state.TryGetProperty("maximized", out var maxElement) && maxElement.ValueKind == JsonValueKind.True;
        placement = new SavedPlacement(x, y, width, height, maximized, displayX, displayY, displayWidth, displayHeight, displayId);
        return true;
    }

    private static bool TryInt(JsonElement state, string name, out int value)
    {
        value = 0;
        return state.TryGetProperty(name, out var item) && item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out value);
    }

    private static DisplayArea? ResolveDisplayArea(SavedPlacement placement)
    {
        var areas = DisplayArea.FindAll();
        if (placement.DisplayId != 0)
        {
            for (var i = 0; i < areas.Count; i++)
            {
                if (areas[i].DisplayId.Value == placement.DisplayId) return areas[i];
            }
        }
        if (placement.DisplayWidth > 0 && placement.DisplayHeight > 0)
        {
            for (var i = 0; i < areas.Count; i++)
            {
                var outer = areas[i].OuterBounds;
                if (outer.X == placement.DisplayX &&
                    outer.Y == placement.DisplayY &&
                    outer.Width == placement.DisplayWidth &&
                    outer.Height == placement.DisplayHeight)
                {
                    return areas[i];
                }
            }
            var displayRect = new RectInt32(placement.DisplayX, placement.DisplayY, placement.DisplayWidth, placement.DisplayHeight);
            if (DisplayArea.GetFromRect(displayRect, DisplayAreaFallback.Nearest) is { } nearestDisplay) return nearestDisplay;
        }
        var savedRect = new RectInt32(placement.X, placement.Y, placement.Width, placement.Height);
        return DisplayArea.GetFromRect(savedRect, DisplayAreaFallback.Nearest) ?? DisplayArea.Primary;
    }

    private void OnChanged(AppWindow window, AppWindowChangedEventArgs args)
    {
        if (!_shown || _pendingMaximize || !(args.DidSizeChange || args.DidPositionChange || args.DidPresenterChange)) return;
        if (!Track()) return;
        _save.Stop();
        _save.Start();
    }

    private bool Track()
    {
        if (_window.Presenter is not OverlappedPresenter presenter || presenter.State == OverlappedPresenterState.Minimized) return false;
        _maximized = presenter.State == OverlappedPresenterState.Maximized;
        if (presenter.State == OverlappedPresenterState.Restored)
        {
            var size = _window.Size;
            if (size.Width <= 0 || size.Height <= 0) return false;
            var pos = _window.Position;
            _bounds = new RectInt32(pos.X, pos.Y, size.Width, size.Height);
        }
        if (DisplayArea.GetFromWindowId(_window.Id, DisplayAreaFallback.Nearest) is { } display)
        {
            _displayOuterBounds = display.OuterBounds;
            _displayId = display.DisplayId.Value;
        }
        return true;
    }

    private void Save()
    {
        if (_bounds is not { Width: > 0, Height: > 0 } bounds) return;
        var display = _displayOuterBounds ?? default;
        _preferences.WriteJson(Key, writer =>
        {
            writer.WriteStartObject();
            writer.WriteNumber("x", bounds.X);
            writer.WriteNumber("y", bounds.Y);
            writer.WriteNumber("width", bounds.Width);
            writer.WriteNumber("height", bounds.Height);
            writer.WriteBoolean("maximized", _maximized);
            writer.WriteNumber("displayX", display.X);
            writer.WriteNumber("displayY", display.Y);
            writer.WriteNumber("displayWidth", display.Width);
            writer.WriteNumber("displayHeight", display.Height);
            writer.WriteNumber("displayId", _displayId);
            writer.WriteEndObject();
        });
    }

    public void Dispose()
    {
        _window.Changed -= OnChanged;
        _save.Stop();
        if (_shown)
        {
            try { Track(); }
            catch { }
            Save();
        }
    }

    private double Scale(DisplayArea display)
    {
        var monitor = Win32Interop.GetMonitorFromDisplayId(display.DisplayId);
        if (monitor != 0 && GetDpiForMonitor(monitor, 0, out var dpi, out _) == 0 && dpi > 0) return dpi / 96.0;
        return WindowDpiScale(WindowNative.GetWindowHandle(_host));
    }

    private static double WindowDpiScale(nint hwnd)
    {
        var dpi = hwnd == 0 ? 0u : GetDpiForWindow(hwnd);
        return dpi > 0 ? dpi / 96.0 : 1.0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static nint MinimumSizeSubclassProc(nint hwnd, uint message, nuint wParam, nint lParam, nuint subclassId, nuint referenceData)
    {
        if (message == WmGetMinMaxInfo && lParam != 0 && referenceData != 0 &&
            GCHandle.FromIntPtr((nint)referenceData).Target is MinimumSize size)
        {
            var scale = WindowDpiScale(hwnd);
            var info = (MinMaxInfo*)lParam;
            info->MinTrackSize.X = Math.Max(info->MinTrackSize.X, (int)Math.Round(size.Width * scale));
            info->MinTrackSize.Y = Math.Max(info->MinTrackSize.Y, (int)Math.Round(size.Height * scale));
        }
        return DefSubclassProc(hwnd, message, wParam, lParam);
    }

    private readonly record struct SavedPlacement(
        int X, int Y, int Width, int Height, bool Maximized,
        int DisplayX, int DisplayY, int DisplayWidth, int DisplayHeight, ulong DisplayId);

    private sealed record MinimumSize(double Width, double Height);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MinMaxInfo
    {
        public NativePoint Reserved;
        public NativePoint MaxSize;
        public NativePoint MaxPosition;
        public NativePoint MinTrackSize;
        public NativePoint MaxTrackSize;
    }

    [LibraryImport("shcore.dll")]
    private static partial int GetDpiForMonitor(nint monitor, int type, out uint x, out uint y);

    [LibraryImport("user32.dll")]
    private static partial uint GetDpiForWindow(nint window);

    [LibraryImport("comctl32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetWindowSubclass(
        nint window,
        delegate* unmanaged[Stdcall]<nint, uint, nuint, nint, nuint, nuint, nint> subclassProc,
        nuint subclassId,
        nuint referenceData);

    [LibraryImport("comctl32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool RemoveWindowSubclass(
        nint window,
        delegate* unmanaged[Stdcall]<nint, uint, nuint, nint, nuint, nuint, nint> subclassProc,
        nuint subclassId);

    [LibraryImport("comctl32.dll")]
    private static partial nint DefSubclassProc(nint window, uint message, nuint wParam, nint lParam);
}
