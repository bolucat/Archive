using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using Microsoft.Win32;
using SFW.Services;

namespace SFW.Service;

internal static class Installer
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);
    private const string LocalDumpsKey = @"SOFTWARE\Microsoft\Windows\Windows Error Reporting\LocalDumps\SFW.exe";

    private static string StagingDirectory(Guid id) => $"{WindowsService.InstallDirectory}.{id:B}";

    internal static void Stage(Guid id)
    {
        var staging = StagingDirectory(id);
        Directory.CreateDirectory(staging);
        try
        {
            foreach (var file in ServiceLibraries.Files.Prepend(WindowsService.Executable))
            {
                File.Copy(Path.Combine(AppContext.BaseDirectory, file), Path.Combine(staging, file));
            }
        }
        catch
        {
            Directory.Delete(staging, recursive: true);
            throw;
        }
    }

    internal static void Install(string[] startup, Guid? prepared)
    {
        var id = prepared ?? Guid.NewGuid();
        RegisterCrashDumps();
        if (!prepared.HasValue) Stage(id);
        var target = WindowsService.InstallDirectory;
        var staging = StagingDirectory(id);
        var previous = staging + ".old";
        try
        {
            var oldImage = WindowsService.RegisteredImagePath;
            var image = WindowsService.ImagePath;
            var configure = !prepared.HasValue || !string.Equals(oldImage, image, StringComparison.OrdinalIgnoreCase);
            var wasRunning = oldImage != null && Stop();
            var switched = false;
            try
            {
                if (Directory.Exists(target))
                {
                    Directory.Move(target, previous);
                }
                Directory.Move(staging, target);
                switched = true;
                if (configure)
                {
                    Configure(oldImage == null, image);
                    RunSc("failure", WindowsService.Name, "reset=", "86400", "actions=", "restart/5000/restart/5000/restart/5000");
                }
                RunSc("description", WindowsService.Name, "Privileged service for sing-box");
                Start(startup);
            }
            catch
            {
                if (switched)
                {
                    if (WindowsService.RegisteredImagePath != null)
                    {
                        Stop();
                        if (oldImage == null)
                        {
                            RunSc("delete", WindowsService.Name);
                        }
                        else if (configure)
                        {
                            Configure(false, oldImage);
                        }
                    }
                    Directory.Move(target, staging);
                }
                if (Directory.Exists(previous))
                {
                    Directory.Move(previous, target);
                }
                if (wasRunning)
                {
                    Start([]);
                }
                throw;
            }
            if (Directory.Exists(previous))
            {
                Directory.Delete(previous, recursive: true);
            }
        }
        finally
        {
            if (Directory.Exists(staging))
            {
                Directory.Delete(staging, recursive: true);
            }
        }
    }

    internal static void Uninstall()
    {
        if (WindowsService.RegisteredImagePath != null)
        {
            Stop();
            RunSc("delete", WindowsService.Name);
        }
        if (Directory.Exists(WindowsService.InstallDirectory))
        {
            Directory.Delete(WindowsService.InstallDirectory, recursive: true);
        }
        Registry.LocalMachine.DeleteSubKeyTree(LocalDumpsKey, throwOnMissingSubKey: false);
        Registry.LocalMachine.DeleteSubKeyTree(CrashReport.LocalDumpsKey, throwOnMissingSubKey: false);
        Registry.LocalMachine.DeleteSubKeyTree($@"SYSTEM\CurrentControlSet\Services\EventLog\Application\{WindowsService.Name}", throwOnMissingSubKey: false);
    }

    private static void RegisterCrashDumps()
    {
        using var key = Registry.LocalMachine.CreateSubKey(LocalDumpsKey);
        key.SetValue("DumpFolder", WindowsService.CrashDumpFolder, RegistryValueKind.ExpandString);
        key.SetValue("DumpType", 1, RegistryValueKind.DWord);
        key.SetValue("DumpCount", 10, RegistryValueKind.DWord);
    }

    private static void Configure(bool create, string imagePath)
    {
        RunSc(create ? "create" : "config", WindowsService.Name, "binPath=", imagePath,
            "displayname=", "sing-box for Windows", "start=", "auto", "depend=", "Tcpip", "obj=", "LocalSystem");
    }

    private static void RunSc(params string[] arguments)
    {
        var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "sc.exe"))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Environment.SystemDirectory,
        };
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }
        using var process = Process.Start(start)!;
        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            throw new Win32Exception(process.ExitCode);
        }
    }

    internal static void Start(string[] startup)
    {
        using var service = new ServiceController(WindowsService.Name);
        service.Start(startup);
        var elapsed = Stopwatch.StartNew();
        while (true)
        {
            service.Refresh();
            switch (service.Status)
            {
                case ServiceControllerStatus.Running:
                    return;
                case ServiceControllerStatus.Stopped:
                    QueryServiceStatus(service.ServiceHandle, out var status);
                    throw new Win32Exception(status.Win32ExitCode != 0 ? status.Win32ExitCode : 1064);
            }
            if (elapsed.Elapsed > Timeout) throw new System.ServiceProcess.TimeoutException();
            Thread.Sleep(200);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ServiceStatus
    {
        public int ServiceType, CurrentState, ControlsAccepted, Win32ExitCode, ServiceSpecificExitCode, CheckPoint, WaitHint;
    }

    [DllImport("advapi32.dll", ExactSpelling = true)]
    private static extern int QueryServiceStatus(SafeHandle service, out ServiceStatus status);

    private static bool Stop()
    {
        using var service = new ServiceController(WindowsService.Name);
        if (service.Status == ServiceControllerStatus.Stopped)
        {
            return false;
        }
        if (service.Status != ServiceControllerStatus.StopPending)
        {
            service.Stop(false);
        }
        service.WaitForStatus(ServiceControllerStatus.Stopped, Timeout);
        return true;
    }
}
