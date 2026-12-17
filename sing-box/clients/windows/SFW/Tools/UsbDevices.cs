using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using SagerNet;
using SFW.Settings;

namespace SFW.Tools;

internal sealed partial class ToolsPage
{
    private sealed class LocalUsbSession(ToolsPage page) : ToolSession, IUSBLocalProviderHandler
    {
        private Task<USBLocalProviderManager?>? _provider;
        public event Action? DevicesChanged;
        public event Action<string, string>? DeviceRemoved;

        public async Task<USBLocalProviderManager?> ProviderAsync()
        {
            _provider ??= StartAsync(Open, provider => provider.Close());
            var manager = await _provider;
            if (manager == null) _provider = null;
            return IsClosed ? null : manager;
        }

        private USBLocalProviderManager Open()
        {
            using var client = Libbox.NewStandaloneCommandClient()!;
            return client.NewUSBLocalProvider(this)!;
        }

        public override void OnError(string message) => Post(() => page.ShowError(message));
        public void OnLocalDevicesChanged() => Post(() => DevicesChanged?.Invoke());
        public void OnDeviceError(string serverTag, string deviceID, string message) =>
            Post(() => DeviceRemoved?.Invoke(serverTag, deviceID));
        public void OnSessionError(string serverTag, string message) => Post(() => page.CloseLocalUsb(this));
    }

    private LocalUsbSession? LocalUsb()
    {
        if (!LocalUsbAllowed()) return null;
        return _localUsb ??= new LocalUsbSession(this);
    }

    private bool LocalUsbAllowed() =>
        _local && _runtime.Remote == null && _runtime.LocalServiceAvailable && (_runtime.Running || _runtime.Busy);

    private void SyncLocalUsb()
    {
        if (_localUsb != null && !LocalUsbAllowed()) CloseLocalUsb(_localUsb);
    }

    private void CloseLocalUsb(LocalUsbSession session)
    {
        if (_localUsb != session) return;
        _localUsb = null;
        session.Dispose();
        LocalUsbChanged?.Invoke();
    }

    private static string UsbFormatVidPid(int vendorId, int productId) => $"{vendorId:x4}:{productId:x4}";

    private static string UsbDeviceName(USBSharedDevice device) =>
        device.Product.Length > 0 ? device.Product :
        (device.VendorID != 0 || device.ProductID != 0) ? UsbFormatVidPid(device.VendorID, device.ProductID) :
        device.BusID;

    private static string UsbBcdVersion(int bcd) =>
        $"{(bcd >> 8) & 0xFF}.{(bcd >> 4) & 0x0F}{bcd & 0x0F}";

    private static string? UsbSpeedLabel(int speed) => speed switch
    {
        1 => "Low Speed",
        2 => "Full Speed",
        3 => "High Speed",
        4 => "Wireless",
        5 => "SuperSpeed",
        6 => "SuperSpeed+",
        _ => null,
    };

    private static string? UsbBackendLabel(int backend) => backend switch
    {
        Libbox.USBBackendLinuxSysfs => "linux-sysfs",
        Libbox.USBBackendDynamic => "dynamic",
        Libbox.USBBackendDarwinIOKit => "darwin-iokit",
        Libbox.USBBackendWindowsVBoxUSB => "windows-vboxusb",
        _ => null,
    };

    private static string UsbClassName(int code) => code switch
    {
        0x01 => "Audio",
        0x02 => "CDC Control",
        0x03 => "HID",
        0x05 => "Physical",
        0x06 => "Image",
        0x07 => "Printer",
        0x08 => "Mass Storage",
        0x09 => "Hub",
        0x0A => "CDC Data",
        0x0B => "Smart Card",
        0x0D => "Content Security",
        0x0E => "Video",
        0x0F => "Personal Healthcare",
        0x10 => "Audio/Video",
        0x11 => "Billboard",
        0x12 => "USB-C Bridge",
        0xDC => "Diagnostic",
        0xE0 => "Wireless",
        0xEF => "Miscellaneous",
        0xFE => "Application Specific",
        0xFF => "Vendor Specific",
        _ => $"0x{code:x2}",
    };

    private static string UsbClassTriplet(int deviceClass, int subClass, int protocol)
    {
        var name = UsbClassName(deviceClass);
        return subClass > 0 || protocol > 0
            ? $"{name} · 0x{subClass:x2} · 0x{protocol:x2}"
            : name;
    }

    private static (string Label, StatusTone Tone) UsbStateInfo(int state) => state switch
    {
        Libbox.USBDeviceStateIdle => ("Idle", StatusTone.Good),
        Libbox.USBDeviceStateAttached => ("Attached", StatusTone.Caution),
        Libbox.USBDeviceStateUnavailable => ("Unavailable", StatusTone.Bad),
        _ => ("Unknown", StatusTone.Neutral),
    };

    private static string UsbLocalDeviceId(USBLocalDeviceInfo device) =>
        device.StableID.Length > 0 ? device.StableID : device.BusID;

    private static string FormatLocalUsbLabel(USBLocalDeviceInfo device)
    {
        var vidPid = UsbFormatVidPid(device.VendorID, device.ProductID);
        if (device.Product.Length > 0) return $"{device.Product} ({vidPid})";
        return device.VendorID != 0 || device.ProductID != 0 ? vidPid : device.BusID;
    }

    private USBIPServerStatus? FindUsbServer(string tag)
    {
        foreach (var item in _usbServers)
            if (item.ServerTag == tag) return item;
        return null;
    }

    private sealed class UsbServerPage : ToolSubView
    {
        private readonly ToolsPage _page;
        private readonly string _tag;
        private readonly bool _canShare;
        private readonly ScrollViewer _scroll;
        private readonly SettingsGroup _devicesGroup = new();
        private readonly MenuFlyout _addMenu = new() { Placement = FlyoutPlacementMode.BottomEdgeAlignedRight };
        private readonly List<(string DeviceId, string Name)> _pending = [];
        private LocalUsbSession? _subscribedSession;
        private USBLocalDeviceInfo[] _localDevices = [];
        private bool _localDevicesLoaded;
        private int _loadRevision;
        private bool _disposed;
        private string _signature = "";

        public override UIElement View => _scroll;

        public UsbServerPage(ToolsPage page, string tag)
            : base(page._usbServers.Length > 1 && tag.Length > 0 ? $"USB/IP: {tag}" : "USB/IP")
        {
            _page = page;
            _tag = tag;
            var readOnly = page.FindUsbServer(tag) is { ReadOnly: true };
            _canShare = page._local && !readOnly;
            if (_canShare)
            {
                _addMenu.Opening += (_, _) =>
                {
                    PopulateAddMenu();
                    _ = ReloadLocalDevicesAsync();
                };
                Actions = ToolUI.HeaderIconButton(AppIcons.Add, "Share USB device", flyout: _addMenu);
                _page.LocalUsbChanged += OnLocalUsbChanged;
                _ = ReloadLocalDevicesAsync();
            }

            var root = ToolUI.PageStack();
            root.Children.Add(ToolUI.SectionHeading("Devices", first: true));
            root.Children.Add(_devicesGroup);
            if (!readOnly)
            {
                root.Children.Add(ToolUI.SectionFooter(_page._local
                    ? "Use the + button to share a local USB device from this PC."
                    : "To provide devices, use a Chromium-based browser with the sing-box dashboard, or the sing-box graphical client on macOS, Windows, or Android."));
            }
            _scroll = ToolUI.PageScroll(root);

            _page.UsbUpdated += Refresh;
            Refresh();
        }

        private void OnLocalDevicesChanged() => _ = ReloadLocalDevicesAsync();

        private void OnDeviceRemoved(string serverTag, string deviceId)
        {
            if (serverTag == _tag && _pending.RemoveAll(p => p.DeviceId == deviceId) > 0) Refresh();
        }

        private void OnLocalUsbChanged()
        {
            Unsubscribe();
            _pending.Clear();
            _localDevices = [];
            _localDevicesLoaded = false;
            _signature = "";
            Refresh();
        }

        private LocalUsbSession? Session()
        {
            if (_page.LocalUsb() is not { } session) return null;
            if (_subscribedSession != session)
            {
                Unsubscribe();
                _subscribedSession = session;
                session.DevicesChanged += OnLocalDevicesChanged;
                session.DeviceRemoved += OnDeviceRemoved;
            }
            return session;
        }

        private void Unsubscribe()
        {
            if (_subscribedSession == null) return;
            _subscribedSession.DevicesChanged -= OnLocalDevicesChanged;
            _subscribedSession.DeviceRemoved -= OnDeviceRemoved;
            _subscribedSession = null;
        }

        private async Task ReloadLocalDevicesAsync()
        {
            if (_disposed || !_canShare || Session() is not { } session) return;
            var revision = ++_loadRevision;
            try
            {
                if (await session.ProviderAsync() is not { } provider) return;
                var entries = await Task.Run(provider.ListDevices);
                if (_disposed || revision != _loadRevision || session.IsClosed) return;
                _localDevices = entries;
                _localDevicesLoaded = true;
                if (_addMenu.IsOpen) PopulateAddMenu();
                _signature = "";
                Refresh();
            }
            catch (Exception error)
            {
                if (!_disposed && revision == _loadRevision && !session.IsClosed)
                    _page.ShowError(error.Message);
            }
        }

        private void PopulateAddMenu()
        {
            _addMenu.Items.Clear();
            if (!_localDevicesLoaded)
            {
                _addMenu.Items.Add(new MenuFlyoutItem { Text = "Loading…", IsEnabled = false });
                return;
            }
            var server = _page.FindUsbServer(_tag);
            var available = _localDevices.Where(d =>
            {
                var id = UsbLocalDeviceId(d);
                if (d.DeviceClass == 9 || id.Length == 0) return false;
                if (_pending.Any(p => p.DeviceId == id)) return false;
                return server is not { } s || !s.Devices.Any(item => IsSameDevice(d, item));
            }).ToArray();

            if (available.Length == 0)
            {
                _addMenu.Items.Add(new MenuFlyoutItem { Text = "No local devices available", IsEnabled = false });
                return;
            }
            foreach (var device in available)
            {
                var chosen = device;
                var item = new MenuFlyoutItem { Text = FormatLocalUsbLabel(chosen) };
                item.Click += (_, _) => _ = AttachDeviceAsync(chosen);
                _addMenu.Items.Add(item);
            }
        }

        private static bool IsSameDevice(USBLocalDeviceInfo local, USBSharedDevice shared) =>
            (local.StableID.Length > 0 && shared.StableID == local.StableID) ||
            (local.BusID.Length > 0 && shared.BusID == local.BusID);

        private async Task AttachDeviceAsync(USBLocalDeviceInfo chosen)
        {
            if (Session() is not { } session) return;
            var deviceId = UsbLocalDeviceId(chosen);
            var displayName = chosen.Product.Length > 0 ? chosen.Product : UsbFormatVidPid(chosen.VendorID, chosen.ProductID);
            _pending.Add((deviceId, displayName));
            _signature = "";
            Refresh();
            try
            {
                if (await session.ProviderAsync() is not { } provider)
                {
                    _pending.RemoveAll(p => p.DeviceId == deviceId);
                    _signature = "";
                    Refresh();
                    return;
                }
                await Task.Run(() => provider.Attach(_tag, deviceId));
            }
            catch (Exception error)
            {
                _pending.RemoveAll(p => p.DeviceId == deviceId);
                _signature = "";
                Refresh();
                if (!session.IsClosed) _page.ShowError(error.Message);
            }
        }

        private static Grid BuildDeviceRowContent(string name, string stateLabel, StatusTone tone)
        {
            var grid = new Grid
            {
                ColumnSpacing = 8,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                },
                Children = { ToolUI.StatusDot(tone) },
            };
            var textRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    new TextBlock { Text = $"{name}:", TextTrimming = TextTrimming.CharacterEllipsis },
                    new TextBlock
                    {
                        Text = stateLabel,
                        Foreground = ToolUI.Brush("TextFillColorSecondaryBrush"),
                    },
                },
            };
            Grid.SetColumn(textRow, 1);
            grid.Children.Add(textRow);
            return grid;
        }

        private void Refresh()
        {
            if (_page.FindUsbServer(_tag) is not { } server)
            {
                _page.PopIfCurrent(this);
                return;
            }
            Title = _page._usbServers.Length > 1 && _tag.Length > 0 ? $"USB/IP: {_tag}" : "USB/IP";

            _pending.RemoveAll(p => server.Devices.Any(d =>
                (d.StableID.Length > 0 && d.StableID == p.DeviceId) ||
                (d.BusID.Length > 0 && d.BusID == p.DeviceId) ||
                (d.DeviceID.Length > 0 && d.DeviceID == p.DeviceId)));

            var sig = string.Join(";", server.Devices.Select(d => $"{d.StableID}|{d.BusID}|{d.State}|{d.Backend}|{d.Product}")) +
                "||" + string.Join(";", _pending.Select(p => $"{p.DeviceId}|{p.Name}"));
            if (sig == _signature) return;
            _signature = sig;

            _devicesGroup.Items.Clear();
            if (server.Devices.Length == 0 && _pending.Count == 0)
            {
                _devicesGroup.Items.Add(ToolUI.EmptyCard("No devices shared yet."));
                return;
            }

            foreach (var device in server.Devices)
            {
                var current = device;
                var name = UsbDeviceName(current);
                var (stateLabel, stateTone) = UsbStateInfo(current.State);

                var card = new SettingsCard
                {
                    Style = AppTheme.Style("SettingsNavigationCardStyle"),
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Content = BuildDeviceRowContent(name, stateLabel, stateTone),
                };
                AutomationProperties.SetName(card, name);
                card.Click += (_, _) => _page.Push(new UsbDeviceDetailPage(current));

                if (_canShare && current.Backend == Libbox.USBBackendDynamic && _localDevices.Any(local => IsSameDevice(local, current)))
                {
                    card.TrailingContent = ToolUI.InlineIconButton(AppIcons.Dismiss, "Stop sharing", destructive: true, onClick: async () =>
                    {
                        if (Session() is not { } session) return;
                        try
                        {
                            if (await session.ProviderAsync() is not { } manager) return;
                            await Task.Run(() => manager.Detach(current.BusID));
                        }
                        catch (Exception error)
                        {
                            if (!session.IsClosed) _page.ShowError(error.Message);
                        }
                    });
                }
                _devicesGroup.Items.Add(card);
            }

            foreach (var (_, pendingName) in _pending)
            {
                _devicesGroup.Items.Add(new SettingsCard
                {
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Content = BuildDeviceRowContent(pendingName, "Preparing", StatusTone.Neutral),
                });
            }
        }

        public override void Dispose()
        {
            _disposed = true;
            _page.UsbUpdated -= Refresh;
            if (_canShare) _page.LocalUsbChanged -= OnLocalUsbChanged;
            Unsubscribe();
        }
    }

    private sealed class UsbDeviceDetailPage : ToolSubView
    {
        private readonly ScrollViewer _scroll;

        public override UIElement View => _scroll;

        public UsbDeviceDetailPage(USBSharedDevice device) : base(UsbDeviceName(device))
        {
            var root = ToolUI.PageStack();

            root.Children.Add(ToolUI.SectionHeading("Identity", first: true));
            var identity = new SettingsGroup();
            if (device.Product.Length > 0) identity.Items.Add(ToolUI.KeyValueCard("Product", device.Product));
            identity.Items.Add(ToolUI.KeyValueCard("VID:PID", UsbFormatVidPid(device.VendorID, device.ProductID), mono: true));
            if (device.Serial.Length > 0) identity.Items.Add(ToolUI.KeyValueCard("Serial number", device.Serial, mono: true));
            if (device.BCDDevice > 0) identity.Items.Add(ToolUI.KeyValueCard("Version", UsbBcdVersion(device.BCDDevice), mono: true));
            root.Children.Add(identity);

            var connection = new SettingsGroup();
            if (device.BusID.Length > 0) connection.Items.Add(ToolUI.KeyValueCard("Bus ID", device.BusID, mono: true));
            if (UsbBackendLabel(device.Backend) is { } backend) connection.Items.Add(ToolUI.KeyValueCard("Backend", backend, mono: true));
            if (UsbSpeedLabel(device.Speed) is { } speed) connection.Items.Add(ToolUI.KeyValueCard("Speed", speed));
            if (device.BusNum > 0 || device.DevNum > 0)
                connection.Items.Add(ToolUI.KeyValueCard("Bus / Device", $"{device.BusNum} · {device.DevNum}", mono: true));
            if (connection.Items.Count > 0)
            {
                root.Children.Add(ToolUI.SectionHeading("Connection"));
                root.Children.Add(connection);
            }

            root.Children.Add(ToolUI.SectionHeading("Class & interfaces"));
            var classes = new SettingsGroup();
            var deviceClassText = device.DeviceClass == 0
                ? "Defined at interface level"
                : UsbClassTriplet(device.DeviceClass, device.DeviceSubClass, device.DeviceProtocol);
            classes.Items.Add(ToolUI.KeyValueCard("Device class", deviceClassText, mono: device.DeviceClass != 0));
            if (device.NumConfigurations > 0)
            {
                var configs = device.ConfigurationValue > 0
                    ? $"{device.NumConfigurations} (active #{device.ConfigurationValue})"
                    : device.NumConfigurations.ToString();
                classes.Items.Add(ToolUI.KeyValueCard("Configurations", configs, mono: true));
            }
            for (var i = 0; i < device.Interfaces.Length; i++)
            {
                var iface = device.Interfaces[i];
                classes.Items.Add(ToolUI.KeyValueCard($"Interface {i + 1}",
                    UsbClassTriplet(iface.InterfaceClass, iface.InterfaceSubClass, iface.InterfaceProtocol), mono: true));
            }
            root.Children.Add(classes);

            _scroll = ToolUI.PageScroll(root);
        }
    }
}
