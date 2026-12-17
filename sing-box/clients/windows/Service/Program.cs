using System.ComponentModel;
using System.ServiceProcess;

namespace SFW.Service;

internal static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            switch (args)
            {
                case ["run"]:
                    AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                    {
                        if (e.ExceptionObject is Exception error) CrashReport.Record(error);
                    };
                    using (var service = new BoxService())
                    {
                        ServiceBase.Run(service);
                    }
                    break;
                case ["stage", var token] when Guid.TryParse(token, out var stageId):
                    Installer.Stage(stageId);
                    break;
                case ["install", .. var startup]:
                    Guid? prepared = null;
                    if (startup is ["--staged", var id, .. var options])
                    {
                        if (!Guid.TryParse(id, out var parsed)) return 87;
                        prepared = parsed;
                        startup = options;
                    }
                    if (startup is not ([] or [_] or [_, "--migrate", _])) return 87;
                    Installer.Install(startup, prepared);
                    break;
                case ["start"]:
                    Installer.Start([]);
                    break;
                case ["uninstall"]:
                    Installer.Uninstall();
                    break;
                case ["enable-insecure-mode"]:
                    ServiceData.EnableInsecureMode();
                    break;
                default:
                    return 87;
            }
            return 0;
        }
        catch (Exception error)
        {
            return ExitCode(error);
        }
    }

    internal static int ExitCode(Exception error) => error switch
    {
        Win32Exception native => native.NativeErrorCode,
        InvalidOperationException { InnerException: Win32Exception native } => native.NativeErrorCode,
        System.ServiceProcess.TimeoutException => 1053,
        _ => (error.HResult & 0x7FFF0000) == 0x70000 ? error.HResult & 0xFFFF : 1359,
    };
}
