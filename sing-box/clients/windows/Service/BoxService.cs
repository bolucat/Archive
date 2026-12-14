using System.Diagnostics;
using System.ServiceProcess;
using SagerNet;
using SFW.Services;

namespace SFW.Service;

internal sealed class BoxService : ServiceBase
{
    private readonly Lock _gate = new();
    private WindowsCommandServer? _server;

    internal BoxService()
    {
        ServiceName = WindowsService.Name;
        CanShutdown = true;
        CanHandlePowerEvent = true;
        CanHandleSessionChangeEvent = true;
    }

    protected override void OnStart(string[] args)
    {
        using var options = Libbox.NewSetupOptions();
        var root = ServiceData.Prepare(args);
        options.BasePath = root;
        options.WorkingPath = root;
        options.TempPath = root;
        options.LogMaxLines = 3000;
        options.CrashReportSource = "Service";
#if DEBUG
        options.Debug = true;
#endif
        options.AppVersion = BuildInfo.Build;
        options.AppMarketingVersion = BuildInfo.Version;
        Directory.SetCurrentDirectory(options.WorkingPath);
        Libbox.Setup(options);
        Libbox.PromoteOOMDraft();
        Libbox.DiscardPowerReportDraft();

        var server = Libbox.NewWindowsCommandServer(root)!;
        _server = server;
        CrashReport.Configure(server.BasePath, server.WorkingPath);
        try
        {
            _server.Start();
        }
        catch
        {
            OnStop();
            throw;
        }
    }

    protected override void OnStop()
    {
        lock (_gate)
        {
            using var server = _server;
            _server = null;
            try
            {
                server?.Close();
            }
            catch (GoException error)
            {
                EventLog.WriteEntry(error.Message, EventLogEntryType.Error);
            }
        }
    }

    protected override void OnShutdown() => OnStop();

    protected override bool OnPowerEvent(PowerBroadcastStatus status)
    {
        lock (_gate)
        {
            if (status == PowerBroadcastStatus.Suspend)
            {
                _server?.Pause();
            }
            else if (status is PowerBroadcastStatus.ResumeAutomatic or PowerBroadcastStatus.ResumeSuspend or PowerBroadcastStatus.ResumeCritical)
            {
                _server?.Wake();
            }
        }
        return true;
    }

    protected override void OnSessionChange(SessionChangeDescription change)
    {
        var signedIn = change.Reason switch
        {
            SessionChangeReason.SessionLogon or SessionChangeReason.ConsoleConnect or
                SessionChangeReason.RemoteConnect or SessionChangeReason.SessionUnlock => true,
            SessionChangeReason.SessionLogoff => false,
            _ => (bool?)null,
        };
        if (signedIn is null)
        {
            return;
        }
        try
        {
            lock (_gate)
            {
                _server?.SessionChanged(change.SessionId, signedIn.Value);
            }
        }
        catch (GoException error)
        {
            EventLog.WriteEntry(error.Message, EventLogEntryType.Error);
        }
    }
}
