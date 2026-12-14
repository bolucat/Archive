using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using SFW.Services;
using SFW.Settings;

namespace SFW.Tools;

internal static class ApplicationReports
{
    private static int _recorded;
    private static string Root => Path.Combine(Preferences.DirectoryPath, "crash_reports");

    public static void RecordCrash(Exception error)
    {
        if (Interlocked.Exchange(ref _recorded, 1) != 0) return;
        try
        {
            var now = DateTimeOffset.UtcNow;
            var directory = CreateReport(now);
            File.WriteAllText(Path.Combine(directory, "managed.log"), error.ToString());
            WriteMetadata(directory, now, error.GetType().FullName ?? error.GetType().Name, error.Message);
        }
        catch { }
    }

    public static void ArchiveNativeCrashDumps()
    {
        FileInfo[] dumps;
        try
        {
            var folder = Directory.CreateDirectory(Environment.ExpandEnvironmentVariables(WindowsService.CrashDumpFolder));
            dumps = folder.GetFiles("*.dmp");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return; }
        foreach (var dump in dumps)
        {
            try
            {
                var crashedAt = new DateTimeOffset(dump.LastWriteTimeUtc);
                var directory = CreateReport(crashedAt);
                WriteMetadata(directory, crashedAt, "NativeCrash", "The application process crashed.");
                dump.MoveTo(Path.Combine(directory, "native.dmp"));
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    private static string CreateReport(DateTimeOffset time)
    {
        var name = time.UtcDateTime.ToString("yyyy-MM-dd'T'HH-mm-ss", CultureInfo.InvariantCulture);
        var directory = Path.Combine(Root, name);
        for (var index = 1; Directory.Exists(directory); index++)
            directory = Path.Combine(Root, $"{name}-{index}");
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static void WriteMetadata(string directory, DateTimeOffset crashedAt, string exceptionName, string exceptionReason)
    {
        using var stream = File.Create(Path.Combine(directory, "metadata.json"));
        using var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true });
        writer.WriteStartObject();
        writer.WriteString("source", "Application");
        writer.WriteString("processName", "SFW");
        writer.WriteString("processPath", Environment.ProcessPath);
        writer.WriteString("appVersion", BuildInfo.Version);
        writer.WriteString("platform", RuntimeInformation.OSDescription);
        writer.WriteString("runtime", RuntimeInformation.FrameworkDescription);
        writer.WriteString("crashedAt", crashedAt);
        writer.WriteString("exceptionName", exceptionName);
        writer.WriteString("exceptionReason", exceptionReason);
        writer.WriteEndObject();
    }

    public static IEnumerable<DirectoryInfo> Directories()
    {
        foreach (var directory in new[] { Root, Path.Combine(Preferences.DirectoryPath, "working", "crash_reports") })
        {
            if (!Directory.Exists(directory)) continue;
            foreach (var entry in new DirectoryInfo(directory).EnumerateDirectories())
                if (!entry.Attributes.HasFlag(FileAttributes.ReparsePoint)) yield return entry;
        }
    }

    public static IEnumerable<FileInfo> Files(DirectoryInfo directory) => directory.EnumerateFiles()
        .Where(file => !file.Attributes.HasFlag(FileAttributes.ReparsePoint) &&
            (file.Name is "metadata.json" or "go.log" or "managed.log" or "js.log" or "native.log" or "configuration.json" ||
                file.Extension.Equals(".dmp", StringComparison.OrdinalIgnoreCase)))
        .OrderBy(file => file.Name == "metadata.json" ? 0 : 1);

    public static long RecordedAt(DirectoryInfo directory)
    {
        try
        {
            var metadata = new FileInfo(Path.Combine(directory.FullName, "metadata.json"));
            if (metadata.Exists && !metadata.Attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                using var stream = metadata.OpenRead();
                using var document = JsonDocument.Parse(stream);
                if (document.RootElement.ValueKind == JsonValueKind.Object &&
                    document.RootElement.TryGetProperty("crashedAt", out var field) &&
                    field.ValueKind == JsonValueKind.String && field.TryGetDateTimeOffset(out var time))
                    return time.ToUnixTimeMilliseconds();
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException) { }
        return new DateTimeOffset(directory.CreationTimeUtc).ToUnixTimeMilliseconds();
    }
}
