using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace Box.Installer
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            try
            {
                switch (args[0])
                {
                    case "prepare":
                        return DirectoryAccessControl.PrepareApplicationData(args[1], args[2], args[3]);
                    case "close":
                        return CloseApplication(args[1], args[2]);
                    case "shortcut":
                        return Shortcut.SetApplicationID(args[1], args[2]);
                    default:
                        return 1;
                }
            }
            catch (Exception error)
            {
                Console.Error.WriteLine(error.Message);
                return 1;
            }
        }

        private static IEnumerable<Process> ApplicationProcesses(string directory)
        {
            var current = Path.Combine(directory, "SFW.exe");
            var legacy = Path.Combine(directory, "sing-box.exe");
            foreach (var process in Process.GetProcesses())
            {
                string executable;
                try
                {
                    if (!string.Equals(process.ProcessName, "SFW", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(process.ProcessName, "sing-box", StringComparison.OrdinalIgnoreCase))
                    {
                        process.Dispose();
                        continue;
                    }
                    executable = process.MainModule?.FileName;
                }
                catch (Exception error) when (error is Win32Exception || error is InvalidOperationException)
                {
                    process.Dispose();
                    continue;
                }
                if (current.Equals(executable, StringComparison.OrdinalIgnoreCase) ||
                    legacy.Equals(executable, StringComparison.OrdinalIgnoreCase))
                    yield return process;
                else
                    process.Dispose();
            }
        }

        private static int CloseApplication(string directory, string userId)
        {
            var processes = ApplicationProcesses(directory).ToArray();
            if (processes.Length == 0) return 0;
            try
            {
                foreach (var process in processes)
                {
                    if (process.HasExited) continue;
                    if (string.Equals(process.ProcessName, "SFW", StringComparison.OrdinalIgnoreCase))
                    {
                        var result = RequestQuit(process, userId);
                        if (result == 1 && process.SessionId != Process.GetCurrentProcess().SessionId)
                        {
                            try { process.Kill(); }
                            catch (InvalidOperationException) when (process.HasExited) { }
                            if (!process.WaitForExit(5000)) return 1;
                            result = 0;
                        }
                        if (result != 0) return result;
                    }
                    else
                    {
                        try { process.CloseMainWindow(); }
                        catch (InvalidOperationException) when (process.HasExited) { }
                    }
                }
                var timer = Stopwatch.StartNew();
                foreach (var process in processes)
                {
                    if (process.HasExited) continue;
                    var remaining = Math.Max(0, 3000 - (int)timer.ElapsedMilliseconds);
                    if (process.WaitForExit(remaining)) continue;
                    if (!string.Equals(process.ProcessName, "sing-box", StringComparison.OrdinalIgnoreCase)) return 1;
                    try { process.Kill(); }
                    catch (InvalidOperationException) when (process.HasExited) { continue; }
                    if (!process.WaitForExit(5000)) return 1;
                }
                using var remainingProcess = ApplicationProcesses(directory).FirstOrDefault();
                return remainingProcess == null ? 0 : 1;
            }
            finally
            {
                foreach (var process in processes) process.Dispose();
            }
        }

        private static int RequestQuit(Process process, string userId)
        {
            var prefix = process.SessionId == Process.GetCurrentProcess().SessionId
                ? @"Local\"
                : @"Session\" + process.SessionId + @"\";
            if (!EventWaitHandle.TryOpenExisting(prefix + "SagerNet.SFW.Quit." + process.Id, out var request))
                return process.HasExited ? 0 : 1;
            using (request)
            using (var cancelled = new EventWaitHandle(false, EventResetMode.AutoReset,
                prefix + "SagerNet.SFW.CancelQuit." + process.Id))
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    var acl = cancelled.GetAccessControl();
                    acl.AddAccessRule(new EventWaitHandleAccessRule(new SecurityIdentifier(userId),
                        EventWaitHandleRights.Modify | EventWaitHandleRights.Synchronize, AccessControlType.Allow));
                    cancelled.SetAccessControl(acl);
                }
                request.Set();
                var timer = Stopwatch.StartNew();
                while (!process.WaitForExit(100))
                {
                    if (cancelled.WaitOne(0)) return 2;
                    if (timer.Elapsed >= TimeSpan.FromMinutes(2)) return 1;
                }
                return 0;
            }
        }
    }
}
