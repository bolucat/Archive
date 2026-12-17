using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;
using SagerNet;
using SFW.Settings;
using SFW.Tools;
using Windows.ApplicationModel.Activation;

namespace SFW;

public partial class App : Application
{
    internal static string UserAgent => $"SFW (sing-box {BuildInfo.Version}; language {CultureInfo.CurrentUICulture.Name.Replace('-', '_')})";
    private static MainWindow? _window;
    private static readonly Queue<LaunchRequest> Activations = new();

    public App()
    {
        UnhandledException += (_, args) => HandleFatal(args.Exception);
        InitializeComponent();
    }

    private static void HandleFatal(Exception error)
    {
        ApplicationReports.RecordCrash(error);
        Environment.Exit(1);
    }

    [STAThread]
    public static void Main()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            HandleFatal((Exception)args.ExceptionObject);
        SetCurrentProcessExplicitAppUserModelID("io.nekohasekai.sfw");
        WinRT.ComWrappersSupport.InitializeComWrappers();
        var instance = AppInstance.FindOrRegisterForKey("SagerNet.SFW");
        var activation = AppInstance.GetCurrent().GetActivatedEventArgs();
        if (!instance.IsCurrent)
        {
            AllowSetForegroundWindow(instance.ProcessId);
            using var completed = new ManualResetEvent(false);
            _ = Task.Run(async () =>
            {
                try { await instance.RedirectActivationToAsync(activation); }
                finally { completed.Set(); }
            });
            var handle = completed.SafeWaitHandle.DangerousGetHandle();
            unsafe { CoWaitForMultipleObjects(0, uint.MaxValue, 1, &handle, out _); }
            return;
        }
        Activations.Enqueue(ParseActivation(activation));
        instance.Activated += (_, args) =>
        {
            var request = ParseActivation(args);
            lock (Activations)
            {
                if (_window == null) Activations.Enqueue(request);
                else _window.DispatcherQueue.TryEnqueue(() => _window.HandleActivation(request));
            }
        };
        Start(_ =>
        {
            SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
            new App();
        });
    }

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        try
        {
            ApplicationReports.ArchiveNativeCrashDumps();
            Libbox.Setup(new SetupOptions(
                BasePath: Preferences.DirectoryPath,
                WorkingPath: Path.Combine(Preferences.DirectoryPath, "working"),
                TempPath: Path.Combine(Preferences.DirectoryPath, "temp"),
                FixAndroidStack: false,
                CommandServerListenPort: 0,
                CommandServerSecret: "",
                LogMaxLines: 2000,
                Debug: false,
                CrashReportSource: "SFW",
                AppVersion: BuildInfo.Build,
                AppMarketingVersion: BuildInfo.Version,
                OomKillerEnabled: false,
                OomKillerDisabled: false,
                OomMemoryLimit: 0,
                PowerReportEnabled: false,
                PlatformMetadata: ""));
            var window = new MainWindow();
            lock (Activations)
            {
                _window = window;
                while (Activations.TryDequeue(out var request)) window.HandleActivation(request);
            }
        }
        catch (Exception error)
        {
            ApplicationReports.RecordCrash(error);
            ErrorDialog.ShowNative(0, "Startup failed", error.Message, "Exit");
            Exit();
        }
    }

    private static unsafe LaunchRequest ParseActivation(AppActivationArguments arguments)
    {
        if (arguments.Data is IProtocolActivatedEventArgs protocol) return new(Profile: protocol.Uri.OriginalString);
        if (arguments.Data is IFileActivatedEventArgs file && file.Files.Count != 0) return new(Profile: file.Files[0].Path);
        if (arguments.Data is not ILaunchActivatedEventArgs launch || launch.Arguments.Length == 0) return new();
        var argv = CommandLineToArgvW(launch.Arguments, out var count);
        if (argv == null) return new();
        try
        {
            const string send = "--taildrop-send=";
            var files = new List<string>();
            string? profile = null;
            var login = false;
            for (var i = 0; i < count; i++)
            {
                var value = new string(argv[i]);
                if (value.StartsWith(send, StringComparison.OrdinalIgnoreCase)) files.Add(value[send.Length..]);
                else if (value == "--start-at-login") login = true;
                else if (value.StartsWith("sing-box://", StringComparison.OrdinalIgnoreCase) ||
                         value.EndsWith(".bpf", StringComparison.OrdinalIgnoreCase) ||
                         value.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) profile = value;
            }
            return new(profile, files.ToArray(), login);
        }
        finally { LocalFree((nint)argv); }
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int SetCurrentProcessExplicitAppUserModelID(string id);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern unsafe char** CommandLineToArgvW(string commandLine, out int count);
    [DllImport("kernel32.dll")]
    private static extern nint LocalFree(nint memory);
    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(uint processId);
    [DllImport("ole32.dll")]
    private static extern unsafe int CoWaitForMultipleObjects(uint flags, uint timeout, uint count, nint* handles, out uint index);
}

internal sealed record LaunchRequest(string? Profile = null, string[]? Files = null, bool Login = false);
