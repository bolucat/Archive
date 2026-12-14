using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using SagerNet;
using SFW.Settings;

namespace SFW.Updates;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(UpdateInfo))]
internal partial class UpdateJson : JsonSerializerContext { }

internal sealed record UpdateInfo(string VersionName, string ReleaseURL, string DownloadURL,
    string ReleaseNotes, bool IsPrerelease, long FileSize, string? Digest = null)
{
    private const string Releases = "https://github.com/SagerNet/sing-box/releases";
    private const string Api = "https://api.github.com/repos/SagerNet/sing-box/releases";
    private static readonly string Architecture = RuntimeInformation.OSArchitecture.ToString().ToLowerInvariant();
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };
    internal static readonly string CurrentVersion = BuildInfo.Version;
    internal static readonly bool Prerelease = CurrentVersion.Split('+')[0].Contains('-');

    internal bool AppliesTo(bool beta, bool force = false)
    {
        if (IsPrerelease && !beta) return false;
        if (!force && !Libbox.CompareSemver(VersionName, CurrentVersion) &&
            (beta || !Prerelease || !Libbox.CompareSemver(CurrentVersion, VersionName))) return false;
        var tag = ReleaseURL == $"{Releases}/tag/{VersionName}" ? VersionName : "v" + VersionName;
        return ReleaseURL == $"{Releases}/tag/{tag}" &&
            DownloadURL == $"{Releases}/download/{tag}/SFW-{VersionName}-{Architecture}.exe";
    }

    private static HttpRequestMessage Request(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd(App.UserAgent);
        return request;
    }

    internal static async Task<UpdateInfo?> CheckAsync(bool beta, string token, CancellationToken cancellation, bool force = false)
    {
        using var request = Request(Api + (beta ? "?per_page=3" : "/latest"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        if (token.Trim() is { Length: > 0 } bearer)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        using var response = await Http.SendAsync(request, cancellation).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var body = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(cancellation).ConfigureAwait(false));
        UpdateInfo? best = null;
        void Consider(JsonElement release)
        {
            if (release.GetProperty("draft").GetBoolean()) return;
            var tag = release.GetProperty("tag_name").GetString()!;
            var version = tag.StartsWith('v') ? tag[1..] : tag;
            if (best != null && !Libbox.CompareSemver(version, best.VersionName)) return;
            var name = $"SFW-{version}-{Architecture}.exe";
            foreach (var asset in release.GetProperty("assets").EnumerateArray())
            {
                if (asset.GetProperty("name").GetString() != name) continue;
                var info = new UpdateInfo(version, release.GetProperty("html_url").GetString()!,
                    asset.GetProperty("browser_download_url").GetString()!,
                    release.TryGetProperty("body", out var notes) ? notes.GetString() ?? "" : "",
                    release.GetProperty("prerelease").GetBoolean(), asset.GetProperty("size").GetInt64(),
                    asset.TryGetProperty("digest", out var digest) ? digest.GetString() : null);
                if (info.AppliesTo(beta, force)) best = info;
                break;
            }
        }
        if (beta)
        {
            foreach (var release in body.RootElement.EnumerateArray()) Consider(release);
        }
        else Consider(body.RootElement);
        return best;
    }

    private async Task<bool> VerifyAsync(FileStream file, CancellationToken cancellation)
    {
        if (FileSize > 0 && file.Length != FileSize) return false;
        if (Digest == null) return true;
        file.Position = 0;
        var checksum = await SHA256.HashDataAsync(file, cancellation);
        return Digest.Equals("sha256:" + Convert.ToHexString(checksum), StringComparison.OrdinalIgnoreCase);
    }

    internal async Task<FileStream> DownloadAsync(IProgress<int> progress, CancellationToken cancellation)
    {
        var directory = Path.Combine(Preferences.CacheDirectory, "updates");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, Path.GetFileName(new Uri(DownloadURL).AbsolutePath));
        if (File.Exists(path))
        {
            using var cached = File.OpenRead(path);
            if (FileSize > 0 && await VerifyAsync(cached, cancellation)) return File.OpenRead(path);
        }
        foreach (var entry in Directory.EnumerateFiles(directory, "SFW-*"))
        {
            if (!entry.EndsWith(".exe", StringComparison.Ordinal) && !entry.EndsWith(".exe.download", StringComparison.Ordinal)) continue;
            try { File.Delete(entry); }
            catch (IOException) { }
        }

        using var request = Request(DownloadURL);
        using var response = await Http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellation);
        var temporary = path + ".download";
        try
        {
            await using (var file = new FileStream(temporary, FileMode.Create, FileAccess.ReadWrite, FileShare.None,
                             81920, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                var bytes = new byte[81920];
                var total = FileSize > 0 ? FileSize : response.Content.Headers.ContentLength ?? 0;
                var percentage = 0;
                int count;
                while ((count = await stream.ReadAsync(bytes, cancellation)) > 0)
                {
                    await file.WriteAsync(bytes.AsMemory(0, count), cancellation);
                    if (total <= 0) continue;
                    var next = (int)Math.Min(100, 100 * file.Position / total);
                    if (next > percentage) progress.Report(percentage = next);
                }
                if (!await VerifyAsync(file, cancellation))
                    throw new InvalidDataException("The downloaded installer failed verification.");
            }
            File.Move(temporary, path, true);
            return File.OpenRead(path);
        }
        finally { File.Delete(temporary); }
    }
}
