using Microsoft.UI.Dispatching;
using SagerNet;
using SFW.Activity;
using SFW.Profiles;
using SFW.Settings;

namespace SFW.Services;

internal enum ServicePhase
{
    Connecting,
    NotInstalled,
    NotRunning,
    OwnedByOtherUser,
    Unavailable,
    Connected,
}

internal sealed class RuntimeController : IDisposable
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan RestartDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan MaximumBackoff = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(30);

    private readonly DispatcherQueue _queue = DispatcherQueue.GetForCurrentThread();
    private readonly ProfileStore _profiles;
    private readonly Preferences _preferences;
    private readonly DispatcherQueueTimer _retry;
    private readonly DispatcherQueueTimer _streamRetry;
    private readonly bool _trayOnly;
    private RuntimeController? _local;
    private StatusObserver? _observer;
    private DataStream? _stream;
    private LogStream? _logs;
    private TaskCompletionSource<bool>? _connected;
    private int _generation;
    private int _attempt;
    private bool _disposed;
    private bool _applying;
    private bool _pendingReload;
    private string? _selectedId;
    public RuntimeController Local => _local ?? this;
    public RemoteServer? Remote { get; private set; }
    public CommandClient? Client => _stream?.ConnectedClient;
    public ServicePhase Phase { get; private set; } = ServicePhase.Connecting;
    public string? PhaseError { get; private set; }
    public int State { get; private set; }
    public bool Running => State == Libbox.ServiceStatusStarted;
    public bool Busy => _applying || State is Libbox.ServiceStatusStarting or Libbox.ServiceStatusStopping;
    public DateTimeOffset? StartedAt { get; private set; }
    public StatusMessage Status { get; private set; }
    public OutboundGroup[] Groups { get; private set; } = [];
    public string[] Modes { get; private set; } = [];
    public string Mode { get; private set; } = "";
    public bool? SystemProxy { get; private set; }
    public List<LogLine> Logs { get; } = [];
    public long LogsWritten { get; private set; }
    public int DefaultLevel { get; private set; } = 4;

    public event Action? Changed;
    public event Action? ServerChanged;
    public event Action? StatusUpdated;
    public event Action? LocalStatusUpdated;
    public event Action? GroupsUpdated;
    public event Action? LogsUpdated;
    public event Action<CommandClient?>? ClientChanged;
    public event Action<string>? Error;
    public event Action<ServiceNotification>? Notification;
    public event Action<string, int>? NotificationCancelled;

    public RuntimeController(ProfileStore profiles, Preferences preferences, bool trayOnly = false)
    {
        _profiles = profiles;
        _preferences = preferences;
        _trayOnly = trayOnly;
        _selectedId = profiles.Selected?.Id;
        _profiles.SelectedContentChanged += ProfileChanged;
        _profiles.Changed += ProfilesChanged;
        _retry = _queue.CreateTimer();
        _retry.IsRepeating = false;
        _retry.Tick += (_, _) => Probe();
        _streamRetry = _queue.CreateTimer();
        _streamRetry.Interval = RetryDelay;
        _streamRetry.IsRepeating = false;
        _streamRetry.Tick += (_, _) => RestartStreams();
        if (!trayOnly)
        {
            var active = preferences.Read("desktop-active-server", "local");
            if (active != "local")
            {
                Remote = preferences.Servers.Find(s => s.Id == active);
                if (Remote == null) preferences.Write("desktop-active-server", "local");
            }
        }
    }

    public void Select(RemoteServer? server)
    {
        _preferences.Write("desktop-active-server", server?.Id ?? "local");
        Remote = server;
        Logs.Clear();
        LogsUpdated?.Invoke();
        Reconnect();
        ServerChanged?.Invoke();
    }

    public void Reconnect()
    {
        if (_disposed) return;
        _retry.Stop();
        StopObserving();
        PhaseError = null;
        if (Remote != null)
        {
            if (_local == null)
            {
                _local = new RuntimeController(_profiles, _preferences, trayOnly: true);
                _local.Changed += () => Changed?.Invoke();
                _local.StatusUpdated += () => LocalStatusUpdated?.Invoke();
                _local.Error += message => Error?.Invoke(message);
                _local.Notification += message => Notification?.Invoke(message);
                _local.NotificationCancelled += (id, type) => NotificationCancelled?.Invoke(id, type);
                _local.Reconnect();
            }
            Phase = ServicePhase.Connecting;
            State = Libbox.ServiceStatusStarting;
            Changed?.Invoke();
            Observe();
            return;
        }
        if (_local != null)
        {
            _local.Dispose();
            _local = null;
        }
        _attempt = 0;
        Phase = ServicePhase.Connecting;
        Changed?.Invoke();
        Probe();
    }

    private void SetPhase(ServicePhase phase, string? error = null)
    {
        Phase = phase;
        PhaseError = error;
        if (phase != ServicePhase.Connected) State = Libbox.ServiceStatusIdle;
        Changed?.Invoke();
    }

    private void ScheduleProbe(TimeSpan delay)
    {
        if (_disposed || Remote != null) return;
        _retry.Interval = delay;
        _retry.Start();
    }

    private async void Probe()
    {
        if (_disposed || Remote != null) return;
        _retry.Stop();
        var generation = ++_generation;
        var (phase, error) = await Task.Run(ProbeService);
        if (_disposed || generation != _generation || Remote != null) return;
        if (phase == ServicePhase.Connected)
        {
            _attempt = 0;
            SetPhase(ServicePhase.Connected);
            Observe();
            return;
        }
        SetPhase(phase, error);
        if (phase == ServicePhase.OwnedByOtherUser)
        {
            _connected?.TrySetResult(false);
            _attempt = 0;
            ScheduleProbe(RetryDelay);
        }
        else
        {
            _attempt++;
            ScheduleProbe(TimeSpan.FromSeconds(Math.Min(_attempt, MaximumBackoff.TotalSeconds)));
        }
    }

    private static (ServicePhase Phase, string? Error) ProbeService()
    {
        try
        {
            using var client = Libbox.NewStandaloneCommandClient()!;
            var ownership = client.GetServiceOwnership();
            if (ownership == Libbox.DaemonOwnershipOther) return (ServicePhase.OwnedByOtherUser, null);
            if (ownership == Libbox.DaemonOwnershipAvailable) client.ClaimService();
            return (ServicePhase.Connected, null);
        }
        catch (Exception error)
        {
            if (!WindowsService.IsInstalled) return (ServicePhase.NotInstalled, null);
            if (!WindowsService.IsRunning) return (ServicePhase.NotRunning, null);
            return (ServicePhase.Unavailable, error.Message);
        }
    }

    private void StopObserving()
    {
        _generation++;
        _streamRetry.Stop();
        var observer = _observer;
        _observer = null;
        observer?.Dispose();
        State = Libbox.ServiceStatusIdle;
        CloseLogs();
        Disconnect();
    }

    private async void Observe()
    {
        _retry.Stop();
        StatusObserver observer;
        try
        {
            observer = new StatusObserver(this, NewStandaloneClient());
        }
        catch (Exception error)
        {
            LostConnection(error.Message);
            return;
        }
        _observer = observer;
        try
        {
            var subscription = await Task.Run(() => observer.Client.SubscribeServiceStatus(observer));
            if (_observer != observer)
            {
                subscription?.Close();
                subscription?.Dispose();
                return;
            }
            observer.Subscription = subscription;
            OpenLogs();
            if (Remote != null) return;
            var notifications = await Task.Run(() => observer.Client.SubscribeNotifications(observer));
            if (_observer == observer) observer.Notifications = notifications;
            else
            {
                notifications?.Close();
                notifications?.Dispose();
            }
        }
        catch (Exception error)
        {
            if (observer == _observer) LostConnection(error.Message);
        }
    }

    private CommandClient NewStandaloneClient()
    {
        if (Remote is not { } server) return Libbox.NewStandaloneCommandClient()!;
        using var remote = Libbox.NewRemoteConnectionOptions();
        remote.URL = server.ConnectUrl;
        remote.Secret = server.Secret;
        return Libbox.NewStandaloneRemoteCommandClient(remote)!;
    }

    private void LostConnection(string message)
    {
        if (Remote is { } server)
        {
            var reason = Phase == ServicePhase.Connected ? $"Disconnected from {server.DisplayName}" : $"Failed to connect to {server.DisplayName}";
            Select(null);
            Error?.Invoke(message.Length == 0 ? reason : $"{reason}\n{message}");
            return;
        }
        StopObserving();
        SetPhase(ServicePhase.Connecting);
        _attempt = 0;
        ScheduleProbe(RestartDelay);
    }

    private void OnServiceStatus(int state, string message)
    {
        if (Remote != null && Phase != ServicePhase.Connected) Phase = ServicePhase.Connected;
        State = state;
        if (Running)
        {
            Changed?.Invoke();
            if (_stream == null) Connect();
        }
        else
        {
            Disconnect();
            if (message.Length > 0) Error?.Invoke(message);
        }
        if (Phase == ServicePhase.Connected) _connected?.TrySetResult(true);
    }

    private void OpenLogs()
    {
        if (_trayOnly || _logs != null) return;
        var logs = new LogStream(this);
        _logs = logs;
        OpenLogsAsync(logs);
    }

    private async void OpenLogsAsync(LogStream logs)
    {
        try
        {
            var client = logs.Open();
            await Task.Run(client.Connect);
        }
        catch (Exception)
        {
            if (logs != _logs) return;
            logs.Failed = true;
            StreamFailed();
        }
    }

    private void CloseLogs()
    {
        var logs = _logs;
        _logs = null;
        logs?.Dispose();
    }

    private void StreamFailed()
    {
        if (_observer == null || _disposed) return;
        _streamRetry.Stop();
        _streamRetry.Start();
    }

    private void RestartStreams()
    {
        if (_observer?.Subscription == null || _disposed) return;
        if (_logs?.Failed == true) CloseLogs();
        OpenLogs();
        if (Running && _stream == null) Connect();
    }

    private async void Connect()
    {
        var stream = new DataStream(this);
        _stream = stream;
        try
        {
            var client = stream.Open();
            await Task.Run(client.Connect);
            if (stream != _stream) return;
            stream.ConnectedClient = client;
            ClientChanged?.Invoke(client);
            Changed?.Invoke();
            var started = await Task.Run(client.GetStartedAt);
            if (stream != _stream) return;
            if (started > 0)
            {
                StartedAt = DateTimeOffset.FromUnixTimeMilliseconds(started);
                Changed?.Invoke();
            }
            if (Remote == null) await RefreshProxyAsync(client);
        }
        catch (Exception)
        {
            if (stream != _stream) return;
            Disconnect();
            StreamFailed();
        }
    }

    private void Disconnect()
    {
        var stream = _stream;
        _stream = null;
        if (stream != null)
        {
            ClientChanged?.Invoke(null);
            stream.Dispose();
        }
        StartedAt = null;
        Status = default;
        SystemProxy = null;
        Groups = [];
        Mode = "";
        Modes = [];
        GroupsUpdated?.Invoke();
        Changed?.Invoke();
    }

    public CommandClient NewCommandClient(ICommandClientHandler handler, int[] commands)
    {
        var options = new CommandClientOptions(commands, 1_000_000_000);
        if (Remote is not { } server) return Libbox.NewCommandClient(handler, options)!;
        using var remote = Libbox.NewRemoteConnectionOptions();
        remote.URL = server.ConnectUrl;
        remote.Secret = server.Secret;
        return Libbox.NewRemoteCommandClient(handler, options, remote)!;
    }

    public async Task<bool> RunAsync(Action<CommandClient> operation)
    {
        if (Client is not { } client) return false;
        try
        {
            await Task.Run(() => operation(client));
            return client == Client;
        }
        catch (Exception error)
        {
            if (client == Client) Error?.Invoke(error.Message);
            return false;
        }
    }

    private async Task RefreshProxyAsync(CommandClient client)
    {
        try
        {
            using var proxy = await Task.Run(client.GetSystemProxyStatus);
            if (Client != client) return;
            SystemProxy = proxy is { Available: true } ? proxy.Enabled : null;
            Changed?.Invoke();
        }
        catch (Exception error)
        {
            if (client == Client) Error?.Invoke(error.Message);
        }
    }

    public async Task ToggleProxyAsync(bool enabled)
    {
        if (Client is not { } client) return;
        await RunAsync(c => c.SetSystemProxyEnabled(enabled));
        if (client == Client) await RefreshProxyAsync(client);
    }

    private void ProfilesChanged()
    {
        var deleted = _selectedId != null && _profiles.Items.All(profile => profile.Id != _selectedId);
        _selectedId = _profiles.Selected?.Id;
        if (deleted) ProfileChanged();
    }

    private void ProfileChanged()
    {
        if (Remote != null) return;
        if (_applying) _pendingReload = true;
        else if (Running) _ = ApplyAsync(_profiles.Selected != null);
    }

    public async Task<bool> RepairAsync()
    {
        if (Phase is ServicePhase.NotInstalled or ServicePhase.NotRunning && !await WindowsService.InstallAsync())
        {
            return false;
        }
        if (!_disposed) Reconnect();
        return true;
    }

    public async Task TakeOverAsync()
    {
        await Task.Run(() =>
        {
            using var client = Libbox.NewStandaloneCommandClient()!;
            client.TakeOverService();
        });
        if (!_disposed) Reconnect();
    }

    private async Task<bool> WaitConnectedAsync()
    {
        if (Phase == ServicePhase.Connected && _observer?.Subscription != null) return true;
        var completion = _connected ??= new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            return await completion.Task.WaitAsync(ConnectTimeout);
        }
        catch (TimeoutException)
        {
            return false;
        }
        finally
        {
            if (_connected == completion) _connected = null;
        }
    }

    public async Task ApplyAsync(bool start)
    {
        if (_applying || Remote != null) return;
        if (Phase != ServicePhase.Connected && !start) return;
        _applying = true;
        Changed?.Invoke();
        try
        {
            if (Phase != ServicePhase.Connected)
            {
                if (!await RepairAsync()) return;
                if (_disposed || !await WaitConnectedAsync())
                {
                    if (!_disposed && Phase != ServicePhase.Connected)
                    {
                        Error?.Invoke(PhaseError ?? "Could not connect to the sing-box service.");
                    }
                    return;
                }
            }
            do
            {
                _pendingReload = false;
                using var control = Libbox.NewStandaloneCommandClient()!;
                if (start && _profiles.Selected != null)
                {
                    var config = await _profiles.ReadSelectedAsync();
                    if (!Running)
                    {
                        var current = await Task.Run(control.GetReportSettings);
                        if (_disposed) return;
                        var settings = _preferences.ReadReportSettings(current);
                        if (current != settings) await Task.Run(() => control.SetReportSettings(settings));
                    }
                    await Task.Run(() => control.StartOrReloadService(config));
                }
                else await Task.Run(control.ServiceClose);
            } while (start && _pendingReload && !_disposed);
        }
        catch (Exception error)
        {
            Error?.Invoke(error.Message);
        }
        finally
        {
            _applying = false;
            Changed?.Invoke();
        }
    }

    public void Dispose()
    {
        _disposed = true;
        _profiles.SelectedContentChanged -= ProfileChanged;
        _profiles.Changed -= ProfilesChanged;
        _retry.Stop();
        _streamRetry.Stop();
        _connected?.TrySetResult(false);
        _local?.Dispose();
        StopObserving();
    }

    private sealed class StatusObserver(RuntimeController owner, CommandClient client) : IServiceStatusHandler, INotificationHandler, IDisposable
    {
        public CommandClient Client { get; } = client;
        public ServiceStatusSubscription? Subscription { get; set; }
        public NotificationSubscription? Notifications { get; set; }

        public void OnNotification(ServiceNotification notification) => owner._queue.TryEnqueue(() =>
        {
            if (owner._observer == this) owner.Notification?.Invoke(notification);
        });

        public void OnCancel(string identifier, int typeID) => owner._queue.TryEnqueue(() =>
        {
            if (owner._observer == this) owner.NotificationCancelled?.Invoke(identifier, typeID);
        });

        public void OnStatusUpdate(int status, string errorMessage) => owner._queue.TryEnqueue(() =>
        {
            if (owner._observer == this) owner.OnServiceStatus(status, errorMessage);
        });

        public void OnError(string message) => owner._queue.TryEnqueue(() =>
        {
            if (owner._observer == this) owner.LostConnection(message);
        });

        public void Dispose()
        {
            Notifications?.Close();
            Notifications?.Dispose();
            Subscription?.Close();
            Subscription?.Dispose();
            Client.Disconnect();
            Client.Dispose();
        }
    }

    private sealed class LogStream(RuntimeController owner) : ICommandClientHandler, IDisposable
    {
        private CommandClient? _client;
        public bool Failed { get; set; }

        public CommandClient Open() => _client = owner.NewCommandClient(this, [Libbox.CommandLog]);

        private void Post(Action action) => owner._queue.TryEnqueue(() =>
        {
            if (owner._logs == this) action();
        });

        public void Connected() { }

        public void Disconnected(string message) => Post(() =>
        {
            Failed = true;
            owner.StreamFailed();
        });

        public void WriteStatus(StatusMessage message) { }
        public void WriteGroups(OutboundGroup[] groups) { }
        public void WriteOutbounds(OutboundGroupItem[] items) { }
        public void InitializeClashMode(string[] modes, string current) { }
        public void UpdateClashMode(string mode) { }
        public void WriteConnectionEvents(ConnectionEvents? events) => events?.Dispose();

        public void SetDefaultLogLevel(int level) => Post(() =>
        {
            owner.DefaultLevel = level;
            owner.LogsUpdated?.Invoke();
        });

        public void ClearLogs() => Post(() =>
        {
            owner.Logs.Clear();
            owner.LogsUpdated?.Invoke();
        });

        public void WriteLogs(LogEntry[] messages) => Post(() =>
        {
            foreach (var message in messages) owner.Logs.Add(new LogLine(message, owner.LogsWritten++));
            if (owner.Logs.Count > 3000) owner.Logs.RemoveRange(0, owner.Logs.Count - 3000);
            owner.LogsUpdated?.Invoke();
        });

        public void Dispose()
        {
            _client?.Disconnect();
            _client?.Dispose();
        }
    }

    private sealed class DataStream(RuntimeController owner) : ICommandClientHandler, IDisposable
    {
        private CommandClient? _client;
        public CommandClient? ConnectedClient { get; set; }

        public CommandClient Open() => _client = owner.NewCommandClient(this,
            [Libbox.CommandStatus, Libbox.CommandGroup, Libbox.CommandClashMode]);

        private void Post(Action action) => owner._queue.TryEnqueue(() =>
        {
            if (owner._stream == this) action();
        });

        public void Connected() { }

        public void Disconnected(string message) => Post(() =>
        {
            owner.Disconnect();
            owner.StreamFailed();
        });

        public void WriteStatus(StatusMessage message) => Post(() =>
        {
            owner.Status = message;
            owner.StatusUpdated?.Invoke();
            if (owner.Remote == null) owner.LocalStatusUpdated?.Invoke();
        });

        public void WriteGroups(OutboundGroup[] groups) => Post(() =>
        {
            owner.Groups = groups;
            owner.GroupsUpdated?.Invoke();
        });

        public void WriteOutbounds(OutboundGroupItem[] items) { }

        public void InitializeClashMode(string[] modes, string current) => Post(() =>
        {
            owner.Modes = modes;
            owner.Mode = current;
            owner.Changed?.Invoke();
        });

        public void UpdateClashMode(string mode) => Post(() =>
        {
            owner.Mode = mode;
            owner.Changed?.Invoke();
        });

        public void WriteConnectionEvents(ConnectionEvents? events) => events?.Dispose();

        public void SetDefaultLogLevel(int level) { }

        public void ClearLogs() { }

        public void WriteLogs(LogEntry[] messages) { }

        public void Dispose()
        {
            _client?.Disconnect();
            _client?.Dispose();
        }
    }
}
