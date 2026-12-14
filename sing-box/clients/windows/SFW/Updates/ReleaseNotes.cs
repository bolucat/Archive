using System.Text;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;

namespace SFW.Updates;

internal static class ReleaseNotes
{
    private static readonly Uri BaseUri = new("https://sing-box.sagernet.org/");
    private static readonly FontFamily CodeFont = new("Cascadia Mono, Consolas");
    private static readonly Dictionary<string, string> Shortcodes = new(StringComparer.Ordinal)
    {
        ["sparkles"] = "✨",
        ["bug"] = "🐛",
        ["wrench"] = "🔧",
        ["zap"] = "⚡",
        ["memo"] = "📝",
        ["recycle"] = "♻️",
        ["rocket"] = "🚀",
        ["tada"] = "🎉",
        ["warning"] = "⚠️",
        ["lock"] = "🔒",
        ["package"] = "📦",
        ["fire"] = "🔥",
        ["art"] = "🎨",
        ["hammer"] = "🔨",
        ["arrow_up"] = "⬆️",
        ["arrow_down"] = "⬇️",
        ["bulb"] = "💡",
        ["white_check_mark"] = "✅",
        ["x"] = "❌",
        ["pushpin"] = "📌",
    };

    public static void Render(RichTextBlock block, string markdown)
    {
        block.Blocks.Clear();
        var paragraph = new Paragraph();
        var lines = markdown.ReplaceLineEndings("\n").Trim().Split('\n');
        for (var index = 0; index < lines.Length; index++)
        {
            if (index > 0)
            {
                paragraph.Inlines.Add(new LineBreak());
            }
            var line = lines[index];
            var heading = ParseHeading(line);
            if (heading is not null)
            {
                var bold = new Bold();
                AppendInlines(bold.Inlines, heading);
                paragraph.Inlines.Add(bold);
                continue;
            }
            if (line.Length >= 2 && (line[0] == '-' || line[0] == '*') && line[1] == ' ')
            {
                line = "• " + line[2..];
            }
            AppendInlines(paragraph.Inlines, line);
        }
        block.Blocks.Add(paragraph);
    }

    private static string? ParseHeading(string line)
    {
        var count = 0;
        while (count < line.Length && count < 6 && line[count] == '#')
        {
            count++;
        }
        return count > 0 && count < line.Length && line[count] == ' ' ? line[(count + 1)..] : null;
    }

    private static void AppendInlines(InlineCollection inlines, string text)
    {
        var plain = new StringBuilder();
        void Flush()
        {
            if (plain.Length > 0)
            {
                inlines.Add(new Run { Text = plain.ToString() });
                plain.Clear();
            }
        }

        var index = 0;
        while (index < text.Length)
        {
            var character = text[index];
            if (character == '\\' && index + 1 < text.Length && char.IsAscii(text[index + 1]) &&
                (char.IsPunctuation(text[index + 1]) || char.IsSymbol(text[index + 1])))
            {
                plain.Append(text[index + 1]);
                index += 2;
                continue;
            }
            if (character == ':' && text.IndexOf(':', index + 1) is var emojiEnd and > 0 && emojiEnd - index <= 24)
            {
                var code = text[(index + 1)..emojiEnd];
                if (Shortcodes.TryGetValue(code, out var emoji))
                {
                    plain.Append(emoji);
                    index = emojiEnd + 1;
                    continue;
                }
            }
            if (character == '`' && text.IndexOf('`', index + 1) is var codeEnd and > 0)
            {
                Flush();
                inlines.Add(new Run { Text = text[(index + 1)..codeEnd], FontFamily = CodeFont });
                index = codeEnd + 1;
                continue;
            }
            if (character == '*' && index + 1 < text.Length && text[index + 1] == '*' &&
                text.IndexOf("**", index + 2, StringComparison.Ordinal) is var strongEnd and > 0)
            {
                Flush();
                var bold = new Bold();
                AppendInlines(bold.Inlines, text[(index + 2)..strongEnd]);
                inlines.Add(bold);
                index = strongEnd + 2;
                continue;
            }
            if (character == '*' && index + 1 < text.Length && !char.IsWhiteSpace(text[index + 1]) &&
                text.IndexOf('*', index + 1) is var emphasisEnd and > 0)
            {
                Flush();
                var italic = new Italic();
                AppendInlines(italic.Inlines, text[(index + 1)..emphasisEnd]);
                inlines.Add(italic);
                index = emphasisEnd + 1;
                continue;
            }
            if (character == '[' &&
                text.IndexOf("](", index + 1, StringComparison.Ordinal) is var labelEnd and > 0 &&
                text.IndexOf(')', labelEnd + 2) is var targetEnd and > 0 &&
                Uri.TryCreate(BaseUri, text[(labelEnd + 2)..targetEnd], out var target) &&
                target.Scheme == Uri.UriSchemeHttps)
            {
                Flush();
                var link = new Hyperlink { NavigateUri = target };
                AppendInlines(link.Inlines, text[(index + 1)..labelEnd]);
                inlines.Add(link);
                index = targetEnd + 1;
                continue;
            }
            plain.Append(character);
            index++;
        }
        Flush();
    }
}
