using Microsoft.UI.Dispatching;
using SagerNet;

namespace SFW.Services;

internal sealed class CommandSubscription(RuntimeController runtime, int command) : IDisposable
{
    private readonly DispatcherQueue _queue = DispatcherQueue.GetForCurrentThread();
    private Handler? _handler;

    public event Action<ConnectionEvents>? ConnectionEvents;
    public event Action<OutboundGroupItem[]>? Outbounds;

    public void Restart()
    {
        Dispose();
        if (runtime.Client == null) return;
        var handler = new Handler(this);
        _handler = handler;
        handler.Open(runtime.NewCommandClient(handler, [command]));
    }

    public void Dispose()
    {
        _handler?.Close();
        _handler = null;
    }

    private sealed class Handler(CommandSubscription owner) : ICommandClientHandler
    {
        private CommandClient? _client;

        public async void Open(CommandClient client)
        {
            _client = client;
            try
            {
                await Task.Run(client.Connect);
            }
            catch
            {
            }
        }

        public void Close()
        {
            _client?.Disconnect();
            _client?.Dispose();
            _client = null;
        }

        public void WriteConnectionEvents(ConnectionEvents? events)
        {
            if (events == null) return;
            if (!owner._queue.TryEnqueue(() =>
            {
                using (events)
                {
                    if (owner._handler == this) owner.ConnectionEvents?.Invoke(events);
                }
            })) events.Dispose();
        }

        public void WriteOutbounds(OutboundGroupItem[] items) => owner._queue.TryEnqueue(() =>
        {
            if (owner._handler == this) owner.Outbounds?.Invoke(items);
        });

        public void Connected() { }
        public void Disconnected(string message) { }
        public void SetDefaultLogLevel(int level) { }
        public void ClearLogs() { }
        public void WriteLogs(LogEntry[] messages) { }
        public void WriteStatus(StatusMessage message) { }
        public void WriteGroups(OutboundGroup[] groups) { }
        public void InitializeClashMode(string[] modes, string current) { }
        public void UpdateClashMode(string mode) { }
    }
}
