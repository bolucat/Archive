using Microsoft.UI.Dispatching;

namespace SFW.Tools;

internal abstract class ToolSession : IDisposable
{
    private readonly DispatcherQueue _dispatcher = DispatcherQueue.GetForCurrentThread();
    private readonly List<Action> _closers = [];
    public bool IsClosed { get; private set; }

    protected void Post(Action update)
    {
        _dispatcher.TryEnqueue(() =>
        {
            if (!IsClosed) update();
        });
    }

    protected async Task<T?> StartAsync<T>(Func<T> open, Action<T> close) where T : class, IDisposable
    {
        try
        {
            var session = await Task.Run(open);
            void Release()
            {
                using (session) close(session);
            }
            if (IsClosed) await Task.Run(Release);
            else
            {
                _closers.Add(Release);
                return session;
            }
        }
        catch (Exception error)
        {
            OnError(error.Message);
        }
        return null;
    }

    public abstract void OnError(string message);

    public void Dispose()
    {
        if (IsClosed) return;
        IsClosed = true;
        foreach (var close in _closers) _ = Task.Run(close);
        _closers.Clear();
    }
}
