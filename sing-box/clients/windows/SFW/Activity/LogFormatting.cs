using System.Text;
using System.Text.RegularExpressions;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using SagerNet;
using Windows.UI;
using Windows.UI.Text;

namespace SFW.Activity;

internal sealed class LogLine(LogEntry entry, long sequence)
{
    private string? _plain;
    public LogEntry Entry { get; } = entry;
    public long Sequence { get; } = sequence;
    public string Plain => _plain ??= LogFormatting.PlainText(Entry.Message);
}

internal static partial class LogFormatting
{
    private static readonly int[] Palette = [0x000000, 0xff2159, 0x2ecc70, 0xe6e600, 0x3399db, 0x9c59b5, 0x5cade3, 0xedf0f2];
    private static readonly Dictionary<(int Rgb, bool Dark), SolidColorBrush> Brushes = [];
    private static readonly SolidColorBrush HighlightBackground = new(Microsoft.UI.ColorHelper.FromArgb(255, 255, 224, 102));
    private static readonly SolidColorBrush HighlightForeground = new(Microsoft.UI.Colors.Black);

    [GeneratedRegex(@"\x1b\[[0-9;]*m")]
    private static partial Regex Escape();

    public static string PlainText(string message) =>
        message.Contains('\x1b') ? Escape().Replace(message, "") : message;

    public static TextHighlighter CreateHighlighter() => new()
    {
        Background = HighlightBackground,
        Foreground = HighlightForeground,
    };

    public static int AddHighlights(TextHighlighter marker, List<LogLine> lines, int first, string query, int baseOffset)
    {
        var ranges = marker.Ranges;
        for (var i = first; i < lines.Count; i++)
        {
            var text = lines[i].Plain;
            for (var index = text.IndexOf(query, StringComparison.OrdinalIgnoreCase); index >= 0;
                 index = text.IndexOf(query, index + query.Length, StringComparison.OrdinalIgnoreCase))
                ranges.Add(new TextRange { StartIndex = baseOffset + index, Length = query.Length });
            baseOffset += text.Length + 1;
        }
        return baseOffset;
    }

    public static Inline CreateLine(LogLine line, bool dark)
    {
        var message = line.Entry.Message;
        if (!message.Contains('\x1b')) return new Run { Text = message };
        var span = new Span();
        var plain = new StringBuilder();
        AppendAnsi(span.Inlines, plain, message, dark);
        Flush(span.Inlines, plain);
        return span;
    }

    private static void Flush(InlineCollection inlines, StringBuilder plain)
    {
        if (plain.Length == 0) return;
        inlines.Add(new Run { Text = plain.ToString() });
        plain.Clear();
    }

    private static void AppendAnsi(InlineCollection inlines, StringBuilder plain, string message, bool dark)
    {
        var start = 0;
        Brush? foreground = null;
        var bold = false;
        var italic = false;
        var underline = false;

        void Append(int end)
        {
            if (start >= end) return;
            if (foreground == null && !bold && !italic && !underline)
            {
                plain.Append(message, start, end - start);
                return;
            }
            Flush(inlines, plain);
            var run = new Run { Text = message[start..end] };
            if (foreground != null) run.Foreground = foreground;
            if (bold) run.FontWeight = Microsoft.UI.Text.FontWeights.Bold;
            if (italic) run.FontStyle = FontStyle.Italic;
            if (underline) run.TextDecorations = TextDecorations.Underline;
            inlines.Add(run);
        }

        void ApplyStyle(ReadOnlySpan<char> style)
        {
            if (style.Length == 0)
            {
                foreground = null;
                bold = italic = underline = false;
                return;
            }
            Span<Range> codes = style.Length < 16 ? stackalloc Range[16] : new Range[style.Length + 1];
            var count = style.Split(codes, ';');
            for (var i = 0; i < count; i++)
            {
                if (!int.TryParse(style[codes[i]], out var code)) continue;
                switch (code)
                {
                    case 0:
                        foreground = null;
                        bold = italic = underline = false;
                        break;
                    case 1: bold = true; break;
                    case 3: italic = true; break;
                    case 4: underline = true; break;
                    case 22: bold = false; break;
                    case 23: italic = false; break;
                    case 24: underline = false; break;
                    case >= 30 and <= 37: foreground = IndexedBrush(code - 30, dark); break;
                    case 39: foreground = null; break;
                    case >= 90 and <= 97: foreground = IndexedBrush(code - 90 + 8, dark); break;
                    case 38 when i + 2 < count && style[codes[i + 1]] is "5":
                        if (byte.TryParse(style[codes[i + 2]], out var index)) foreground = IndexedBrush(index, dark);
                        i += 2;
                        break;
                    case 38 when i + 4 < count && style[codes[i + 1]] is "2":
                        if (byte.TryParse(style[codes[i + 2]], out var r)
                            && byte.TryParse(style[codes[i + 3]], out var g)
                            && byte.TryParse(style[codes[i + 4]], out var b))
                            foreground = RgbBrush((r << 16) | (g << 8) | b, dark);
                        i += 4;
                        break;
                }
            }
        }

        foreach (var match in Escape().EnumerateMatches(message))
        {
            Append(match.Index);
            start = match.Index + match.Length;
            ApplyStyle(message.AsSpan(match.Index + 2, match.Length - 3));
        }
        Append(message.Length);
    }

    private static SolidColorBrush IndexedBrush(int index, bool dark)
    {
        var value = index - 16;
        var rgb = index switch
        {
            < 16 => Palette[index % 8],
            >= 232 => (8 + (index - 232) * 10) * 0x010101,
            _ => ((value / 36 << 16) | (value / 6 % 6 << 8) | (value % 6)) * 51,
        };
        return RgbBrush(rgb, dark);
    }

    private static SolidColorBrush RgbBrush(int rgb, bool dark)
    {
        if (Brushes.TryGetValue((rgb, dark), out var brush)) return brush;

        static double Linear(double channel)
        {
            var scaled = channel / 255;
            return scaled <= 0.04045 ? scaled / 12.92 : Math.Pow((scaled + 0.055) / 1.055, 2.4);
        }
        var background = Linear(dark ? 32 : 245);
        var target = dark ? 255 : 0;
        Color color = default;
        for (var step = 0; step <= 20; step++)
        {
            byte Adjust(int channel) => (byte)((channel * (20 - step) + target * step) / 20);
            color = Microsoft.UI.ColorHelper.FromArgb(255, Adjust(rgb >> 16), Adjust((rgb >> 8) & 255), Adjust(rgb & 255));
            var light = 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
            if ((Math.Max(light, background) + 0.05) / (Math.Min(light, background) + 0.05) >= 4.5) break;
        }
        return Brushes[(rgb, dark)] = new SolidColorBrush(color);
    }
}
