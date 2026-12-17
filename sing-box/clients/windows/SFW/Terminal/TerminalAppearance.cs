using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Graphics.Canvas.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using SagerNet.Ghostty;
using SFW.Settings;

namespace SFW.Terminal;

internal sealed class TerminalConfig
{
    public bool LightCustom { get; set; }
    public string LightPreset { get; set; } = TerminalAppearance.DefaultLightTheme;
    public string LightGhostty { get; set; } = "";
    public bool DarkCustom { get; set; }
    public string DarkPreset { get; set; } = TerminalAppearance.DefaultDarkTheme;
    public string DarkGhostty { get; set; } = "";
    public bool FontFollowTheme { get; set; } = true;
    public string FontFamily { get; set; } = "";
    public int FontSize { get; set; } = TerminalAppearance.DefaultFontSize;

    public TerminalTheme ResolveTheme(bool dark)
    {
        bool custom = dark ? DarkCustom : LightCustom;
        string preset = dark ? DarkPreset : LightPreset;
        string ghostty = dark ? DarkGhostty : LightGhostty;
        string fallbackName = dark ? TerminalAppearance.DefaultDarkTheme : TerminalAppearance.DefaultLightTheme;
        var fallback = TerminalTheme.Catalog[fallbackName];
        if (!custom)
            return TerminalTheme.Catalog.TryGetValue(preset, out var selected) ? selected : fallback;
        var parsed = TerminalAppearance.ParseGhosttyConfig(ghostty, dark);
        var baseTheme = parsed.ThemeName != null && TerminalTheme.Catalog.TryGetValue(parsed.ThemeName, out var named)
            ? named
            : fallback;
        var theme = baseTheme;
        foreach (var color in parsed.Colors)
        {
            try { theme = theme.WithOverrides(color); }
            catch (FormatException) { }
        }
        return theme;
    }

    public (string Family, double Size) ResolveFont(bool dark)
    {
        bool custom = dark ? DarkCustom : LightCustom;
        var parsed = custom ? TerminalAppearance.ParseGhosttyConfig(dark ? DarkGhostty : LightGhostty, dark) : null;
        if (FontFollowTheme)
        {
            string family = parsed?.FontFamily is { Length: > 0 } themeFont ? themeFont : TerminalAppearance.DefaultFontFamily;
            double size = parsed?.FontSize ?? TerminalAppearance.DefaultFontSize;
            return (family, size);
        }
        string selectedFamily = FontFamily.Length > 0
            ? FontFamily
            : parsed?.FontFamily is { Length: > 0 } fallbackFont ? fallbackFont : TerminalAppearance.DefaultFontFamily;
        return (selectedFamily, Math.Clamp(FontSize, TerminalAppearance.MinFontSize, TerminalAppearance.MaxFontSize));
    }
}

internal static class TerminalAppearance
{
    private const string SettingsKey = "terminal-config";
    internal const string DefaultLightTheme = "Alabaster";
    internal const string DefaultDarkTheme = "Afterglow";
    internal const string DefaultFontFamily = "Consolas";
    internal const int DefaultFontSize = 16;
    private const int LegacyDefaultFontSize = 13;
    internal const int MinFontSize = 8;
    internal const int MaxFontSize = 32;

    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    private static string[]? _monospacedFonts;

    internal sealed record ParsedGhosttyConfig(string? ThemeName, string? FontFamily, double? FontSize, List<string> Colors);

    private static JsonObject Read(Preferences preferences) =>
        preferences.ReadJson(SettingsKey) is { ValueKind: JsonValueKind.Object } value
            ? JsonObject.Create(value)!
            : new JsonObject();

    private static string? ReadString(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var result) ? result : null;

    private static bool? ReadBool(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<bool>(out var result) ? result : null;

    private static int? ReadInt(JsonNode? node)
    {
        if (node is not JsonValue value) return null;
        if (value.TryGetValue<int>(out var integer)) return integer;
        if (value.TryGetValue<double>(out var number) && double.IsFinite(number)) return (int)Math.Round(number);
        return null;
    }

    private static string Unquote(string value) =>
        value.Length >= 2 && value[0] == '"' && value[^1] == '"' ? value[1..^1].Trim() : value;

    private static string? ResolveThemeDirective(string raw, bool dark)
    {
        string value = Unquote(raw);
        if (value.Length == 0) return null;
        string prefix = dark ? "dark:" : "light:";
        if (value.Contains("dark:", StringComparison.OrdinalIgnoreCase) || value.Contains("light:", StringComparison.OrdinalIgnoreCase))
        {
            foreach (string part in value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                if (part.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string selected = Unquote(part[prefix.Length..].Trim());
                    return selected.Length > 0 ? selected : null;
                }
            }
            return null;
        }
        return value;
    }

    internal static ParsedGhosttyConfig ParseGhosttyConfig(string config, bool dark)
    {
        string? themeName = null;
        string? fontFamily = null;
        double? fontSize = null;
        var colors = new List<string>();
        foreach (string rawLine in config.ReplaceLineEndings("\n").Split('\n'))
        {
            string line = rawLine.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            int equals = line.IndexOf('=');
            if (equals < 0) continue;
            string key = line[..equals].Trim();
            string rawValue = line[(equals + 1)..].Trim();
            string value = Unquote(rawValue);
            switch (key)
            {
                case "theme":
                    if (ResolveThemeDirective(rawValue, dark) is { } resolved) themeName = resolved;
                    break;
                case "font-family":
                    if (fontFamily == null && value.Length > 0) fontFamily = value;
                    break;
                case "font-size":
                    if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double size) && double.IsFinite(size))
                        fontSize = Math.Clamp(size, MinFontSize, MaxFontSize);
                    break;
                case "foreground":
                case "background":
                case "cursor-color":
                case "cursor-text":
                case "selection-background":
                case "selection-foreground":
                case "palette":
                    colors.Add($"{key} = {value}");
                    break;
            }
        }
        return new ParsedGhosttyConfig(themeName, fontFamily, fontSize, colors);
    }

    private static string ImportColors(string json)
    {
        string[] palette = ["black", "red", "green", "yellow", "blue", "magenta", "cyan", "white",
            "brightBlack", "brightRed", "brightGreen", "brightYellow", "brightBlue", "brightMagenta", "brightCyan", "brightWhite"];
        var colors = new List<string>();
        JsonElement theme;
        try { theme = JsonElement.Parse(json); }
        catch (JsonException) { return ""; }
        if (theme.ValueKind != JsonValueKind.Object) return "";
        foreach (var entry in theme.EnumerateObject())
        {
            if (entry.Value.ValueKind != JsonValueKind.String) continue;
            string value = entry.Value.GetString()!.Trim().TrimStart('#');
            if (value.Length != 6 || !value.All(Uri.IsHexDigit)) continue;
            int index = Array.IndexOf(palette, entry.Name);
            if (index >= 0)
            {
                colors.Add($"palette = {index}=#{value}");
                continue;
            }
            string? key = entry.Name switch
            {
                "foreground" or "background" => entry.Name,
                "cursor" => "cursor-color",
                "cursorAccent" => "cursor-text",
                "selectionBackground" => "selection-background",
                "selectionForeground" => "selection-foreground",
                _ => null,
            };
            if (key != null) colors.Add($"{key} = #{value}");
        }
        return string.Join("\n", colors);
    }

    private static (bool IsCustom, string Preset, string Ghostty) LoadScheme(JsonObject settings, bool dark)
    {
        string key = dark ? "darkTheme" : "lightTheme";
        string fallback = dark ? DefaultDarkTheme : DefaultLightTheme;
        string? storedName = ReadString(settings[key + "Name"]);
        string? storedGhostty = ReadString(settings[key + "Ghostty"]);
        string? storedCustom = ReadString(settings[key + "Custom"]);
        bool isCustom = storedName is "";
        string preset = !string.IsNullOrEmpty(storedName) &&
            TerminalTheme.Catalog.TryGetValue(storedName, out var found) && found.IsDark == dark
                ? found.Name
                : fallback;
        string ghostty = storedGhostty ?? (isCustom && !string.IsNullOrEmpty(storedCustom) ? ImportColors(storedCustom) : "");
        return (isCustom, preset, ghostty);
    }

    public static TerminalConfig Load(Preferences preferences)
    {
        var settings = Read(preferences);
        var (lightCustom, lightPreset, lightGhostty) = LoadScheme(settings, dark: false);
        var (darkCustom, darkPreset, darkGhostty) = LoadScheme(settings, dark: true);
        string storedFamily = (ReadString(settings["fontFamily"]) ?? "").Trim();
        int? storedSize = ReadInt(settings["fontSize"]);
        bool? storedFollow = ReadBool(settings["fontFollowTheme"]);
        bool follow = storedFollow ?? (storedFamily.Length == 0 && (storedSize == null || storedSize == LegacyDefaultFontSize));
        return new TerminalConfig
        {
            LightCustom = lightCustom,
            LightPreset = lightPreset,
            LightGhostty = lightGhostty,
            DarkCustom = darkCustom,
            DarkPreset = darkPreset,
            DarkGhostty = darkGhostty,
            FontFollowTheme = follow,
            FontFamily = storedFamily,
            FontSize = Math.Clamp(storedSize ?? DefaultFontSize, MinFontSize, MaxFontSize),
        };
    }

    public static void Save(Preferences preferences, TerminalConfig config)
    {
        var settings = Read(preferences);
        settings["lightThemeName"] = config.LightCustom ? "" : config.LightPreset;
        settings["darkThemeName"] = config.DarkCustom ? "" : config.DarkPreset;
        settings["lightThemeGhostty"] = config.LightGhostty.ReplaceLineEndings("\n");
        settings["darkThemeGhostty"] = config.DarkGhostty.ReplaceLineEndings("\n");
        settings["lightThemeCustom"] ??= "";
        settings["darkThemeCustom"] ??= "";
        settings["fontFollowTheme"] = config.FontFollowTheme;
        settings["fontFamily"] = config.FontFamily;
        settings["fontSize"] = Math.Clamp(config.FontSize, MinFontSize, MaxFontSize);
        settings["symbolBarAlwaysShow"] ??= false;
        preferences.WriteJson(SettingsKey, writer => settings.WriteTo(writer));
    }

    public static double FontSize(Preferences preferences, bool dark) =>
        Load(preferences).ResolveFont(dark).Size;

    public static void Apply(TerminalView view, Preferences preferences)
    {
        bool dark = view.ActualTheme == ElementTheme.Dark;
        var config = Load(preferences);
        var (family, size) = config.ResolveFont(dark);
        view.FontFamily = new FontFamily(family);
        view.FontSize = size;
        view.LightTheme = config.ResolveTheme(dark: false);
        view.DarkTheme = config.ResolveTheme(dark: true);
    }

    public static string[] MonospacedFonts()
    {
        if (_monospacedFonts != null) return _monospacedFonts;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var fontSet = CanvasFontSet.GetSystemFontSet();
            string uiLocale = CultureInfo.CurrentUICulture.Name;
            foreach (var face in fontSet.Fonts)
            {
                using (face)
                {
                    if (!face.IsMonospaced || face.IsSymbolFont) continue;
                    string? name = PickFamilyName(face.FamilyNames, uiLocale);
                    if (!string.IsNullOrWhiteSpace(name)) names.Add(name.Trim());
                }
            }
        }
        catch
        {
            try
            {
                foreach (var name in CanvasTextFormat.GetSystemFontFamilies())
                    if (!string.IsNullOrWhiteSpace(name)) names.Add(name.Trim());
            }
            catch { }
        }
        if (names.Count == 0) names.Add(DefaultFontFamily);
        _monospacedFonts = names.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();
        return _monospacedFonts;
    }

    private static string? PickFamilyName(IReadOnlyDictionary<string, string> localized, string uiLocale)
    {
        if (localized.Count == 0) return null;
        string? english = null;
        string? first = null;
        foreach (var entry in localized)
        {
            first ??= entry.Value;
            if (entry.Key.Equals(uiLocale, StringComparison.OrdinalIgnoreCase)) return entry.Value;
            if (english == null && entry.Key.StartsWith("en", StringComparison.OrdinalIgnoreCase)) english = entry.Value;
        }
        return english ?? first;
    }

    public static async Task<string> ReadConfigFileAsync(string path)
    {
        byte[] bytes = await File.ReadAllBytesAsync(path);
        string text;
        try { text = StrictUtf8.GetString(bytes); }
        catch (DecoderFallbackException error)
        {
            throw new InvalidDataException("File is not valid UTF-8 text.", error);
        }
        if (text.Length > 0 && text[0] == '\uFEFF') text = text[1..];
        text = text.ReplaceLineEndings("\n");
        string trimmed = text.Trim();
        if (trimmed.StartsWith('{'))
        {
            string imported = ImportColors(trimmed);
            if (imported.Length > 0) return imported;
        }
        return text;
    }
}
