using System.ComponentModel;
using System.Diagnostics;
using System.ServiceProcess;
using Microsoft.Win32;

namespace SFW.Services;

internal static class WindowsService
{
    internal const string Name = "sing-box-windows";
    internal const string Executable = "SFW.Service.exe";
    internal const string CrashDumpFolder = @"%LOCALAPPDATA%\sing-box\crash_dumps";
    internal static readonly string InstallDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "SFW.Service");
    private static readonly string BundledExecutable = Path.Combine(AppContext.BaseDirectory, Executable);
    private static readonly string InstalledExecutable = Path.Combine(InstallDirectory, Executable);

    internal static string ImagePath => $"\"{InstalledExecutable}\" run";

    internal static string? RegisteredImagePath => Registry.GetValue(
        $@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Services\{Name}", "ImagePath", null) as string;

    internal static bool IsInstalled => string.Equals(RegisteredImagePath, ImagePath, StringComparison.OrdinalIgnoreCase);

    internal static bool IsRunning
    {
        get
        {
            if (!IsInstalled)
            {
                return false;
            }
            using var controller = new ServiceController(Name);
            try { return controller.Status == ServiceControllerStatus.Running; }
            catch (InvalidOperationException error) when (error.InnerException is Win32Exception { NativeErrorCode: 1060 })
            {
                return false;
            }
        }
    }

    internal static Task<bool> EnsureRunningAsync() => IsRunning ? Task.FromResult(true) : InstallAsync();

    internal static Task<bool> InstallAsync() => RunElevatedAsync("install");

    internal static Task<bool> UninstallAsync() => RunElevatedAsync("uninstall");

    internal static Task<bool> EnableInsecureModeAsync() => RunElevatedAsync("enable-insecure-mode");

    private static async Task<bool> RunElevatedAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo(BundledExecutable)
        {
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = AppContext.BaseDirectory,
        };
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }
        Process process;
        try
        {
            process = Process.Start(start) ?? throw new InvalidOperationException("Could not launch the service installer.");
        }
        catch (Win32Exception error) when (error.NativeErrorCode == 1223)
        {
            return false;
        }
        using (process)
        {
            await process.WaitForExitAsync();
            if (process.ExitCode != 0) throw new Win32Exception(process.ExitCode);
        }
        return true;
    }
}
