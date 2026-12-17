using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using SFW.Profiles;
using SFW.Services;
using SFW.Settings;
using Windows.Graphics;
using WinRT.Interop;

namespace SFW.Tray;

internal sealed unsafe partial class TrayIcon : IDisposable
{
    private const uint Add = 0, Modify = 1, Delete = 2, SetVersion = 4;
    private const uint Message = 1, Icon = 2, Tip = 4, ShowTip = 0x80;
    private const uint Select = 0x400, KeySelect = 0x401, ContextMenu = 0x7B, DoubleClick = 0x203;
    private const nuint SubclassId = 0x534657;
    private static readonly uint CallbackMessage = RegisterWindowMessageW("SagerNet.SFW.TrayIcon");
    private static readonly uint TaskbarCreated = RegisterWindowMessageW("TaskbarCreated");

    private readonly nint _window;
    private readonly DispatcherQueue _queue;
    private readonly RuntimeController _runtime;
    private readonly ProfileStore _profiles;
    private readonly Preferences _preferences;
    private readonly Action<RemoteServer?> _selectServer;
    private readonly Action _open;
    private readonly Action _toggleService;
    private readonly Action _quit;
    private readonly Func<ElementTheme> _theme;
    private readonly nint _connected;
    private readonly nint _disconnected;
    private GCHandle _self;
    private TrayMenu? _menu;
    private long _doubleClickedAt;

    private bool _enabled;

    public bool IsVisible { get; private set; }
    public event Action<string>? NotificationOpened;

    public TrayIcon(Window window, RuntimeController runtime, ProfileStore profiles, Preferences preferences, Action open,
        Action toggleService, Action<RemoteServer?> selectServer, Action quit, Func<ElementTheme> theme)
    {
        _window = WindowNative.GetWindowHandle(window);
        _queue = window.DispatcherQueue;
        _runtime = runtime;
        _profiles = profiles;
        _preferences = preferences;
        _selectServer = selectServer;
        _open = open;
        _toggleService = toggleService;
        _quit = quit;
        _theme = theme;
        var assets = Path.Combine(AppContext.BaseDirectory, "Assets");
        _connected = LoadImageW(0, Path.Combine(assets, "tray.ico"), 1, 0, 0, 0x50);
        _disconnected = LoadImageW(0, Path.Combine(assets, "trayStopped.ico"), 1, 0, 0, 0x50);
        _self = GCHandle.Alloc(this);
        if (_connected == 0 || _disconnected == 0 ||
            SetWindowSubclass(_window, &WindowProc, SubclassId, (nuint)GCHandle.ToIntPtr(_self)) == 0)
        {
            Dispose();
            return;
        }
        _runtime.Changed += Update;
    }

    public void SetEnabled(bool value)
    {
        _enabled = value;
        if (value) Update();
        else
        {
            _menu?.Hide();
            if (!IsVisible) return;
            var data = Data(0);
            Shell_NotifyIconW(Delete, &data);
            IsVisible = false;
        }
    }

    private IconData Data(uint flags) => new()
    {
        Size = (uint)sizeof(IconData),
        Window = _window,
        Id = 1,
        Flags = flags,
    };

    private void Update()
    {
        if (!_enabled || !_self.IsAllocated) return;
        var data = Data(Message | Icon | Tip | ShowTip);
        data.Callback = CallbackMessage;
        data.Icon = _runtime.Local.Running ? _connected : _disconnected;
        CopyText(data.Tip, 128, "sing-box");
        if (IsVisible && Shell_NotifyIconW(Modify, &data) != 0) return;
        IsVisible = Shell_NotifyIconW(Add, &data) != 0;
        if (IsVisible)
        {
            data.Version = 4;
            Shell_NotifyIconW(SetVersion, &data);
        }
    }

    private static void CopyText(char* target, int capacity, string text)
    {
        var count = Math.Min(text.Length, capacity - 1);
        if (count != 0 && char.IsHighSurrogate(text[count - 1])) count--;
        text.AsSpan(0, count).CopyTo(new Span<char>(target, capacity));
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static nint WindowProc(nint window, uint message, nuint wParam, nint lParam, nuint id, nuint reference)
    {
        var tray = (TrayIcon)GCHandle.FromIntPtr((nint)reference).Target!;
        if (message == CallbackMessage)
        {
            switch ((uint)lParam & 0xffff)
            {
                case Select or KeySelect or ContextMenu:
                    tray._queue.TryEnqueue(tray.ToggleMenu);
                    break;
                case DoubleClick:
                    tray._doubleClickedAt = Environment.TickCount64;
                    tray._queue.TryEnqueue(tray.OpenWindow);
                    break;
            }
            return 0;
        }
        if (message == TaskbarCreated)
        {
            tray.IsVisible = false;
            tray.Update();
        }
        else if (message == 0x82)
        {
            tray.Dispose();
        }
        return DefSubclassProc(window, message, wParam, lParam);
    }

    private void ToggleMenu()
    {
        if (!_self.IsAllocated || !IsVisible) return;
        if (_menu?.IsOpen == true)
        {
            _menu.Hide();
            return;
        }
        var now = Environment.TickCount64;
        if (now - _doubleClickedAt < GetDoubleClickTime()) return;
        var identifier = new IconIdentifier { Size = (uint)sizeof(IconIdentifier), Window = _window, Id = 1 };
        GetCursorPos(out var cursor);
        RectInt32 anchor;
        if (Shell_NotifyIconGetRect(&identifier, out var rect) == 0)
        {
            anchor = new RectInt32(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
            if (_menu != null && now - _menu.HiddenAt < GetDoubleClickTime() &&
                cursor.X >= rect.Left && cursor.X < rect.Right && cursor.Y >= rect.Top && cursor.Y < rect.Bottom) return;
        }
        else anchor = new RectInt32(cursor.X, cursor.Y, 1, 1);
        _menu ??= new TrayMenu(_runtime, _profiles, _preferences, _open, _toggleService, _selectServer, _quit);
        _menu.Show(anchor, _theme());
    }

    private void OpenWindow()
    {
        if (!_self.IsAllocated) return;
        _menu?.Hide();
        _open();
    }

    public void Dispose()
    {
        if (!_self.IsAllocated) return;
        _runtime.Changed -= Update;
        SetEnabled(false);
        RemoveWindowSubclass(_window, &WindowProc, SubclassId);
        _self.Free();
        _menu?.Destroy();
        _menu = null;
        if (_connected != 0) DestroyIcon(_connected);
        if (_disconnected != 0) DestroyIcon(_disconnected);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct IconData
    {
        public uint Size;
        public nint Window;
        public uint Id, Flags, Callback;
        public nint Icon;
        public fixed char Tip[128];
        public uint State, StateMask;
        public fixed char Info[256];
        public uint Version;
        public fixed char Title[64];
        public uint InfoFlags;
        public Guid Guid;
        public nint BalloonIcon;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct IconIdentifier
    {
        public uint Size;
        public nint Window;
        public uint Id;
        public Guid Guid;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X, Y;
    }

    [LibraryImport("comctl32.dll")]
    private static partial int SetWindowSubclass(nint window, delegate* unmanaged[Stdcall]<nint, uint, nuint, nint, nuint, nuint, nint> proc, nuint id, nuint reference);
    [LibraryImport("comctl32.dll")]
    private static partial int RemoveWindowSubclass(nint window, delegate* unmanaged[Stdcall]<nint, uint, nuint, nint, nuint, nuint, nint> proc, nuint id);
    [LibraryImport("comctl32.dll")]
    private static partial nint DefSubclassProc(nint window, uint message, nuint wParam, nint lParam);
    [LibraryImport("shell32.dll")]
    private static partial int Shell_NotifyIconW(uint operation, IconData* data);
    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessageW(string name);
    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint LoadImageW(nint instance, string name, uint type, int width, int height, uint flags);
    [LibraryImport("user32.dll")]
    private static partial int DestroyIcon(nint icon);
    [LibraryImport("shell32.dll")]
    private static partial int Shell_NotifyIconGetRect(IconIdentifier* identifier, out Rect rect);
    [LibraryImport("user32.dll")]
    private static partial uint GetDoubleClickTime();
    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out Point point);
}
