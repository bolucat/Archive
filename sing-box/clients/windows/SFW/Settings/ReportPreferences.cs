using SagerNet;

namespace SFW.Settings;

internal static class ReportPreferences
{
    internal static ReportSettings ReadReportSettings(this Preferences preferences, ReportSettings current)
    {
        var limit = long.TryParse(preferences.Read("oom_memory_limit_mb"), out var mb) && mb > 0 && mb <= long.MaxValue / 1048576
            ? mb * 1048576 : current.OomMemoryLimit;
        return new ReportSettings(
            bool.TryParse(preferences.Read("oom_killer_enabled"), out var enabled) ? enabled : current.OomKillerEnabled,
            bool.TryParse(preferences.Read("oom_killer_kill_connections"), out var kill) ? !kill : current.OomKillerDisabled,
            limit,
            bool.TryParse(preferences.Read("power_report_enabled"), out var power) ? power : current.PowerReportEnabled);
    }
}
