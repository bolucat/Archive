using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using SagerNet;
using SFW.Profiles;
using WinRT.Interop;

namespace SFW.Services;

internal sealed unsafe partial class TrayIcon : IDisposable
{
    private const uint Add = 0, Modify = 1, Delete = 2, SetVersion = 4;
    private const uint Message = 1, Icon = 2, Tip = 4, Info = 0x10, ShowTip = 0x80;
    private const uint Select = 0x400, KeySelect = 0x401, BalloonClick = 0x405, ContextMenu = 0x7B;
    private const uint Disabled = 0x01, Checked = 0x08, Submenu = 0x10, Separator = 0x800;
    private const uint DoubleClick = 0x203;
    private const nuint SubclassId = 0x534657;
    private static readonly uint CallbackMessage = RegisterWindowMessageW("SagerNet.SFW.TrayIcon");
    private static readonly uint TaskbarCreated = RegisterWindowMessageW("TaskbarCreated");

    private readonly nint _window;
    private readonly DispatcherQueue _queue;
    private readonly RuntimeController _runtime;
    private readonly ProfileStore _profiles;
    private readonly Action _show;
    private readonly Action _toggle;
    private readonly Action _quit;
    private readonly nint _connected;
    private readonly nint _disconnected;
    private GCHandle _self;

    private bool _enabled;

    public bool IsVisible { get; private set; }
    public event Action<string>? NotificationOpened;
    public event Action<string>? Error;

    public TrayIcon(Window window, RuntimeController runtime, ProfileStore profiles, Action show, Action toggle, Action quit)
    {
        _window = WindowNative.GetWindowHandle(window);
        _queue = window.DispatcherQueue;
        _runtime = runtime;
        _profiles = profiles;
        _show = show;
        _toggle = toggle;
        _quit = quit;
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
        else if (IsVisible)
        {
            var data = Data(0);
            Shell_NotifyIconW(Delete, &data);
            IsVisible = false;
            _balloon = null;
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
        var runtime = _runtime.Local;
        var data = Data(Message | Icon | Tip | ShowTip);
        data.Callback = CallbackMessage;
        data.Icon = runtime.Running ? _connected : _disconnected;
        var state = runtime.State switch
        {
            Libbox.ServiceStatusStarting => "Connecting…",
            Libbox.ServiceStatusStopping => "Disconnecting…",
            Libbox.ServiceStatusStarted => "Connected",
            _ => "Disconnected",
        };
        CopyText(data.Tip, 128, $"sing-box · {state}");
        if (IsVisible && Shell_NotifyIconW(Modify, &data) != 0) return;
        IsVisible = Shell_NotifyIconW(Add, &data) != 0;
        if (IsVisible)
        {
            data.Version = 4;
            Shell_NotifyIconW(SetVersion, &data);
        }
    }

    private void HideBalloon()
    {
        var data = Data(Info);
        Shell_NotifyIconW(Modify, &data);
    }

    private void ShowBalloon(ServiceNotification notification)
    {
        if (!IsVisible) return;
        _balloon = notification;
        var body = notification.Subtitle.Length == 0 ? notification.Body : $"{notification.Subtitle}\n{notification.Body}";
        var data = Data(Info);
        data.InfoFlags = 0x81;
        CopyText(data.Title, 64, notification.Title);
        CopyText(data.Info, 256, body);
        Shell_NotifyIconW(Modify, &data);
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
                case BalloonClick:
                    var url = tray._balloon?.OpenURL ?? "";
                    tray._balloon = null;
                    tray._queue.TryEnqueue(() => tray.NotificationOpened?.Invoke(url));
                    break;
                case DoubleClick:
                    tray._queue.TryEnqueue(() => tray._show());
                    break;
                case Select or KeySelect or ContextMenu:
                    tray.OpenMenu((short)wParam, (short)(wParam >> 16));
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

    private void OpenMenu(int x, int y)
    {
        var menu = CreatePopupMenu();
        if (menu == 0) return;
        var runtime = _runtime.Local;
        var client = runtime.Client;
        var running = runtime.Running;
        var callbacks = new List<Action>();

        void Item(nint parent, string label, Action callback, uint flags = 0)
        {
            callbacks.Add(callback);
            AppendMenuW(parent, flags, (nuint)callbacks.Count, label.Replace("&", "&&"));
        }

        nint Child(nint parent, string title)
        {
            var child = CreatePopupMenu();
            AppendMenuW(parent, Submenu, (nuint)child, title.Replace("&", "&&"));
            return child;
        }

        bool Current() => runtime == _runtime.Local && client == runtime.Client;

        uint command;
        try
        {
            Item(menu, "Open", _show);
            SetMenuDefaultItem(menu, 1, 0);
            AppendMenuW(menu, Separator, 0, null);
            Item(menu, running ? "Stop" : "Start", () =>
            {
                if (Current() && !runtime.Busy && running == runtime.Running) _toggle();
            }, runtime.Busy || runtime.Phase == ServicePhase.OwnedByOtherUser || (!running && _profiles.Selected == null) ? Disabled : 0);
            if (_profiles.Items.Count > 0)
            {
                var profiles = Child(menu, "Profiles");
                foreach (var profile in _profiles.Items)
                {
                    Item(profiles, profile.Name, () =>
                    {
                        if (_profiles.Items.Any(p => p.Id == profile.Id)) _profiles.Select(profile.Id);
                    }, _profiles.Selected?.Id == profile.Id ? Checked : 0);
                }
            }
            if (runtime.SystemProxy is { } proxy)
            {
                Item(menu, "System proxy", () =>
                {
                    if (Current() && runtime.SystemProxy == proxy) _ = runtime.ToggleProxyAsync(!proxy);
                }, proxy ? Checked : 0);
            }
            if (runtime.Modes.Length > 0)
            {
                var modes = Child(menu, "Mode");
                foreach (var mode in runtime.Modes)
                {
                    Item(modes, mode, () =>
                    {
                        if (Current()) _ = runtime.RunAsync(c => c.SetClashMode(mode));
                    }, mode == runtime.Mode ? Checked : 0);
                }
            }
            if (client != null)
            {
                var groups = runtime.Groups.Where(group => group.Selectable).ToArray();
                if (groups.Length > 0)
                {
                    var outbounds = Child(menu, "Groups");
                    Item(outbounds, "Test all", () =>
                    {
                        if (!Current()) return;
                        foreach (var group in groups) _ = runtime.RunAsync(c => c.URLTest(group.Tag));
                    });
                    AppendMenuW(outbounds, Separator, 0, null);
                    foreach (var group in groups)
                    {
                        var entries = Child(outbounds, $"{group.Tag}\t{group.Selected}");
                        Item(entries, "Test latency", () =>
                        {
                            if (Current()) _ = runtime.RunAsync(c => c.URLTest(group.Tag));
                        });
                        AppendMenuW(entries, Separator, 0, null);
                        foreach (var outbound in group.Items)
                        {
                            var delay = outbound.URLTestDelay > 0 ? $"\t{outbound.URLTestDelay} ms" :
                                outbound.URLTestTime > 0 ? "\tTimeout" : "";
                            Item(entries, outbound.Tag + delay, () =>
                            {
                                if (Current()) _ = runtime.RunAsync(c => c.SelectOutbound(group.Tag, outbound.Tag));
                            }, group.Selected == outbound.Tag ? Checked : 0);
                        }
                    }
                }
                Item(menu, "Close all connections", () =>
                {
                    if (Current()) _ = runtime.RunAsync(c => c.CloseConnections());
                });
            }
            AppendMenuW(menu, Separator, 0, null);
            Item(menu, "Quit", _quit);
            SetForegroundWindow(_window);
            command = TrackPopupMenuEx(menu, 0x182, x, y, _window, 0);
            PostMessageW(_window, 0, 0, 0);
        }
        finally
        {
            DestroyMenu(menu);
        }
        if (command == 0) return;
        _queue.TryEnqueue(() =>
        {
            if (!_self.IsAllocated) return;
            try { callbacks[(int)command - 1](); }
            catch (Exception error) { Error?.Invoke(error.Message); }
        });
    }

    public void Dispose()
    {
        if (!_self.IsAllocated) return;
        _runtime.Changed -= Update;
        SetEnabled(false);
        RemoveWindowSubclass(_window, &WindowProc, SubclassId);
        _self.Free();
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
    [LibraryImport("user32.dll")]
    private static partial nint CreatePopupMenu();
    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int AppendMenuW(nint menu, uint flags, nuint id, string? text);
    [LibraryImport("user32.dll")]
    private static partial int SetMenuDefaultItem(nint menu, uint item, int byPosition);
    [LibraryImport("user32.dll")]
    private static partial uint TrackPopupMenuEx(nint menu, uint flags, int x, int y, nint owner, nint parameters);
    [LibraryImport("user32.dll")]
    private static partial int DestroyMenu(nint menu);
    [LibraryImport("user32.dll")]
    private static partial int SetForegroundWindow(nint window);
    [LibraryImport("user32.dll")]
    private static partial int PostMessageW(nint window, uint message, nuint wParam, nint lParam);
}
