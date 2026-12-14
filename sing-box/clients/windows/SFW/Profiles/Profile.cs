using SagerNet;

namespace SFW.Profiles;

public sealed record Profile(
    string Id, string Name, string? RemoteUrl = null, bool AutoUpdate = false,
    int IntervalMinutes = 60, long? LastUpdated = null)
{
    public bool IsRemote => RemoteUrl is not null;
    public bool CanRefresh => !string.IsNullOrEmpty(RemoteUrl);
    public bool HasLastUpdated => IsRemote && CanRefresh && LastUpdated is not null;

    internal static int UpdateInterval(int minutes) => minutes > 0 ? Math.Max(15, minutes) : 60;

    public string TypeLabel => !IsRemote ? "Local"
        : !CanRefresh ? "Remote · Update URL unavailable"
        : "Remote";

    public string LastUpdatedText => LastUpdated is { } updated ? FormatRelativeTime(updated) : "";

    public string Description => !IsRemote ? "Local"
        : !CanRefresh ? "Remote · Update URL unavailable"
        : LastUpdated is { } updated ? $"Remote · Updated {FormatRelativeTime(updated)}"
        : "Remote";

    public string Glyph => IsRemote ? AppIcons.Globe : AppIcons.Document;
    public string ContentAction => IsRemote ? "View content" : "Edit content";

    public static string FormatRelativeTime(long unixMilliseconds)
    {
        var elapsed = DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeMilliseconds(unixMilliseconds);
        if (elapsed.TotalSeconds < 60) return "just now";
        if (elapsed.TotalMinutes < 60)
        {
            var minutes = (int)elapsed.TotalMinutes;
            return minutes == 1 ? "1 minute ago" : $"{minutes} minutes ago";
        }
        if (elapsed.TotalHours < 24)
        {
            var hours = (int)elapsed.TotalHours;
            return hours == 1 ? "1 hour ago" : $"{hours} hours ago";
        }
        if (elapsed.TotalDays < 30)
        {
            var days = (int)elapsed.TotalDays;
            return days == 1 ? "1 day ago" : $"{days} days ago";
        }
        if (elapsed.TotalDays < 365)
        {
            var months = Math.Max(1, (int)(elapsed.TotalDays / 30));
            return months == 1 ? "1 month ago" : $"{months} months ago";
        }
        var years = Math.Max(1, (int)(elapsed.TotalDays / 365));
        return years == 1 ? "1 year ago" : $"{years} years ago";
    }

    internal static (Profile, string) Decode(byte[] bytes, string fileName)
    {
        using var data = Libbox.DecodeProfileContent(bytes)!;
        var name = string.IsNullOrWhiteSpace(data.Name) ? fileName : data.Name;
        var profile = new Profile(Guid.NewGuid().ToString(), name);
        if (data.Type == Libbox.ProfileTypeRemote)
        {
            var updated = data.LastUpdated switch
            {
                <= 0 => (long?)null,
                < 100_000_000_000 => DateTimeOffset.FromUnixTimeSeconds(data.LastUpdated).ToUnixTimeMilliseconds(),
                _ => DateTimeOffset.FromUnixTimeMilliseconds(data.LastUpdated).ToUnixTimeMilliseconds(),
            };
            profile = profile with
            {
                RemoteUrl = data.RemotePath,
                AutoUpdate = data.AutoUpdate,
                IntervalMinutes = UpdateInterval(data.AutoUpdateInterval),
                LastUpdated = updated,
            };
        }
        return (profile, data.Config);
    }

    internal byte[] Encode(string config)
    {
        using var data = Libbox.NewProfileContent();
        data.Name = Name;
        data.Config = config;
        data.Type = IsRemote ? Libbox.ProfileTypeRemote : Libbox.ProfileTypeLocal;
        if (IsRemote)
        {
            data.RemotePath = RemoteUrl!;
            data.AutoUpdate = AutoUpdate;
            data.AutoUpdateInterval = IntervalMinutes;
            data.LastUpdated = LastUpdated ?? 0;
        }
        return data.Encode();
    }
}
