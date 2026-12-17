using System.Diagnostics;
using System.ServiceProcess;
using SagerNet;
using SFW.Services;

namespace SFW.Service;

internal sealed class BoxService : ServiceBase, IWindowsPlatformInterface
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
        try
        {
            var root = ServiceData.Prepare(args);
#if DEBUG
            const bool debug = true;
#else
            const bool debug = false;
#endif
            Directory.SetCurrentDirectory(root);
            Libbox.Setup(new SetupOptions(
                BasePath: root,
                WorkingPath: root,
                TempPath: root,
                FixAndroidStack: false,
                CommandServerListenPort: 0,
                CommandServerSecret: "",
                LogMaxLines: 3000,
                Debug: debug,
                CrashReportSource: "Service",
                AppVersion: BuildInfo.Build,
                AppMarketingVersion: BuildInfo.Version,
                OomKillerEnabled: false,
                OomKillerDisabled: false,
                OomMemoryLimit: 0,
                PowerReportEnabled: false,
                PlatformMetadata: ""));
            Libbox.PromoteOOMDraft();
            Libbox.DiscardPowerReportDraft();

            _server = Libbox.NewWindowsCommandServer(root, this)!;
            _server.Start();
        }
        catch (Exception error)
        {
            OnStop();
            ExitCode = Program.ExitCode(error);
            throw;
        }
    }

    public void UpdateCrashDumpDirectory(string basePath, string workingPath) => CrashReport.Configure(basePath, workingPath);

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
