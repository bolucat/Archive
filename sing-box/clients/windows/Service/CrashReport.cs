using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.Json;
using Microsoft.Win32;

namespace SFW.Service;

internal static class CrashReport
{
    internal const string LocalDumpsKey = @"SOFTWARE\Microsoft\Windows\Windows Error Reporting\LocalDumps\SFW.Service.exe";
    private static Func<string>? _basePath;
    private static Func<string>? _workingPath;
    private static int _recorded;

    internal static void Configure(Func<string> basePathProvider, Func<string> workingPathProvider)
    {
        _basePath = basePathProvider;
        _workingPath = workingPathProvider;
        var basePath = basePathProvider();
        var workingPath = workingPathProvider();
        if (string.Equals(basePath, workingPath, StringComparison.OrdinalIgnoreCase)) return;
        try
        {
            var dumps = Directory.CreateDirectory(Path.Combine(basePath, "crash_dumps"));
            using (var key = Registry.LocalMachine.CreateSubKey(LocalDumpsKey))
            {
                key.SetValue("DumpFolder", dumps.FullName, RegistryValueKind.String);
                key.SetValue("DumpType", 1, RegistryValueKind.DWord);
                key.SetValue("DumpCount", 10, RegistryValueKind.DWord);
            }
            foreach (var dump in dumps.GetFiles("*.dmp"))
            {
                var crashedAt = new DateTimeOffset(dump.LastWriteTimeUtc);
                var directory = CreateReport(workingPath, crashedAt);
                WriteMetadata(directory, crashedAt, "NativeCrash", "The service process crashed.");
                dump.MoveTo(Path.Combine(directory, "native.dmp"));
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or SecurityException) { }
    }

    internal static void Record(Exception error)
    {
        if (_basePath is not { } basePathProvider || _workingPath is not { } workingPathProvider || Interlocked.Exchange(ref _recorded, 1) != 0) return;
        var basePath = basePathProvider();
        var workingPath = workingPathProvider();
        if (string.Equals(basePath, workingPath, StringComparison.OrdinalIgnoreCase)) return;
        var now = DateTimeOffset.UtcNow;
        var directory = CreateReport(workingPath, now);
        File.WriteAllText(Path.Combine(directory, "managed.log"), error.ToString());
        WriteMetadata(directory, now, error.GetType().FullName ?? error.GetType().Name, error.Message);
        var configuration = Path.Combine(basePath, "configuration.json");
        if (File.Exists(configuration) && new FileInfo(configuration).Length > 0)
            File.Copy(configuration, Path.Combine(directory, "configuration.json"));
    }

    private static string CreateReport(string workingPath, DateTimeOffset time)
    {
        var root = Path.Combine(workingPath, "crash_reports");
        var name = time.UtcDateTime.ToString("yyyy-MM-dd'T'HH-mm-ss", CultureInfo.InvariantCulture);
        var directory = Path.Combine(root, name);
        for (var index = 1; Directory.Exists(directory); index++)
            directory = Path.Combine(root, $"{name}-{index}");
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static void WriteMetadata(string directory, DateTimeOffset crashedAt, string exceptionName, string exceptionReason)
    {
        using var stream = File.Create(Path.Combine(directory, "metadata.json"));
        using var writer = new Utf8JsonWriter(stream);
        writer.WriteStartObject();
        writer.WriteString("source", "Service");
        writer.WriteString("processName", Path.GetFileName(Environment.ProcessPath));
        writer.WriteString("processPath", Environment.ProcessPath);
        writer.WriteString("appVersion", BuildInfo.Build);
        writer.WriteString("appMarketingVersion", BuildInfo.Version);
        writer.WriteString("platform", RuntimeInformation.OSDescription);
        writer.WriteString("runtime", RuntimeInformation.FrameworkDescription);
        writer.WriteString("crashedAt", crashedAt);
        writer.WriteString("exceptionName", exceptionName);
        writer.WriteString("exceptionReason", exceptionReason);
        writer.WriteEndObject();
    }
}
