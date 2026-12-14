using System.Text.Encodings.Web;
using System.Text.Json;

namespace SFW.Profiles;

public sealed record CompletionItem(string Label, string Detail)
{
    internal string Shape { get; init; } = "";
    internal string Insert { get; init; } = "";
    internal string[]? Elements { get; init; }
}

internal sealed record CompletionEdit(int Start, int Length, string Text, int Caret, bool Continue);

internal sealed record ConfigCompletion(ConfigCursor Cursor, CompletionItem[] Items)
{
    private static readonly Lazy<ConfigSchema> Schema = new(() => new ConfigSchema());

    public static void Preload() => _ = Task.Run(() =>
    {
        try { _ = Schema.Value; }
        catch (Exception error) { System.Diagnostics.Trace.TraceWarning($"Load configuration schema: {error.Message}"); }
    });

    internal static string Quote(string text) =>
        "\"" + JsonEncodedText.Encode(text, JavaScriptEncoder.UnsafeRelaxedJsonEscaping) + "\"";

    public static ConfigCompletion? Get(string text, int caret, bool requested, CancellationToken token)
    {
        if (requested && string.IsNullOrWhiteSpace(text))
        {
            var root = new ConfigCursor
            {
                Active = new ConfigCursor.Frame(null, null, -1, true),
                Caret = caret,
                Start = 0,
                End = text.Length,
                Prefix = "",
                Quoted = false,
                MissingComma = -1,
            };
            return new ConfigCompletion(root, [new CompletionItem("{}", "object") { Shape = "object" }]);
        }
        var cursor = ConfigCursor.Scan(text, caret, token);
        if (cursor == null) return null;
        if (!requested && cursor.Start == cursor.End)
        {
            var preceding = text.AsSpan(0, caret).TrimEnd();
            if (preceding.IsEmpty) return null;
            var newline = text.AsSpan(0, caret).LastIndexOfAny('\r', '\n');
            if (preceding.Length > newline && preceding[^1] is not (',' or ':')) return null;
        }
        token.ThrowIfCancellationRequested();
        var items = Schema.Value.GetItems(cursor);
        if (items.Length == 0 || !requested && !cursor.IsKey && items.Length == 1 &&
            items[0].Label == cursor.Prefix) return null;
        return new ConfigCompletion(cursor, items);
    }

    public static CompletionEdit? Assist(string before, int at, string input)
    {
        var typed = input[0];
        if (typed is not ('"' or '{' or '}' or '[' or ']' or '-' or >= '0' and <= '9' or 't' or 'f' or 'n')) return null;
        if (typed == '"')
        {
            var escape = at;
            while (escape > 0 && before[escape - 1] == '\\') escape--;
            if ((at - escape) % 2 == 1) return null;
        }
        var cursor = ConfigCursor.Scan(before, at, default, prefixOnly: true);
        var next = at < before.Length ? before[at] : '\0';
        if (typed == next && (typed is '}' or ']' && cursor is not { Quoted: true } || typed == '"' && cursor is { Quoted: true }))
            return new CompletionEdit(at, 0, "", at + 1, false);
        if (typed is '}' or ']' || cursor is { Quoted: true } || cursor?.Prefix.Length > 0) return null;
        if (cursor == null && (typed != '{' || !string.IsNullOrWhiteSpace(before))) return null;
        var closer = typed switch { '"' => "\"", '{' => "}", '[' => "]", _ => "" };
        if (next == typed || next is not ('\0' or ',' or '}' or ']' or ':') && !char.IsWhiteSpace(next))
            closer = "";
        var start = at;
        var prefix = cursor != null && (cursor.Active.Array || typed == '"')
            ? Separator(before, cursor, ref start, typed is '{' or '[') : "";
        if (prefix.Length == 0 && closer.Length == 0) return null;
        return new CompletionEdit(start, at - start, prefix + input + closer, start + prefix.Length + input.Length, false);
    }

    private static string Separator(string text, ConfigCursor cursor, ref int start, bool container)
    {
        var comma = cursor.MissingComma;
        if (container && cursor.Active.Array)
        {
            var left = start;
            while (left > 0 && text[left - 1] is ' ' or '\t') left--;
            var previous = left;
            if (previous > 0 && text[previous - 1] == ',') previous--;
            while (previous > 0 && text[previous - 1] is ' ' or '\t') previous--;
            if (previous > 0 && text[previous - 1] is '}' or ']')
            {
                start = left;
                return (comma == left ? "," : "") + "\r" + Indent(text, left);
            }
        }
        if (comma < 0 || comma > start) return "";
        var prefix = "," + text[comma..start];
        start = comma;
        return prefix;
    }

    public static CompletionEdit NewLine(string text, int start, int length)
    {
        if (length == 0 && start < text.Length && text[start] is '"' or ',')
        {
            var cursor = ConfigCursor.Scan(text, start, default, prefixOnly: true);
            if (cursor is { Quoted: true } && text[start] == '"' && cursor.End == start + 1)
                start++;
            if (start < text.Length && text[start] == ',' && (cursor is { Quoted: false } || cursor?.End == start))
                start++;
        }
        var indent = Indent(text, start);
        var line = text.AsSpan(0, start);
        line = line[(line.LastIndexOfAny('\r', '\n') + 1)..].TrimEnd();
        var next = start + length;
        var opening = !line.IsEmpty && line[^1] is '{' or '[';
        var closing = opening && next < text.Length && (line[^1], text[next]) is ('{', '}') or ('[', ']');
        var body = "\r" + indent + (opening ? "  " : "");
        var suffix = closing ? "\r" + indent : "";
        return new CompletionEdit(start, length, body + suffix, start + body.Length, false);
    }

    private static string Indent(string text, int position)
    {
        var start = text.AsSpan(0, position).LastIndexOfAny('\r', '\n') + 1;
        var end = start;
        while (end < position && text[end] is ' ' or '\t') end++;
        return text[start..end];
    }

    public CompletionEdit Apply(string text, CompletionItem item)
    {
        var start = Cursor.Start;
        var end = Cursor.End;
        var next = ConfigCursor.NextToken(text, end);
        if (Cursor.IsKey && next < text.Length && text[next] == ':')
        {
            var key = Separator(text, Cursor, ref start, false) + item.Insert;
            return new CompletionEdit(start, end - start, key, start + key.Length, false);
        }

        var sibling = next < text.Length && text[next] is not (',' or '}' or ']' or ':');
        var frame = Cursor.Active;
        var indent = Indent(text, start);
        var opening = "";
        var closing = "";
        var container = item.Shape is "object" or "array";
        if ((Cursor.IsKey || frame.Array && container) && frame.Close >= end &&
            text.AsSpan(frame.Start + 1, start - frame.Start - 1).Trim().IsEmpty &&
            text.AsSpan(end, frame.Close - end).Trim().IsEmpty &&
            text.AsSpan(frame.Start, frame.Close - frame.Start).IndexOfAny('\r', '\n') < 0)
        {
            start = frame.Start + 1;
            end = frame.Close;
            indent = Indent(text, frame.Start);
            closing = "\r" + indent;
            indent += "  ";
            opening = "\r" + indent;
        }
        else opening = Separator(text, Cursor, ref start, container);

        var separator = sibling ? "," : "";
        if (sibling && frame.Array && container && text[next] is '{' or '[' &&
            text.AsSpan(end, next - end).Trim(" \t").IsEmpty)
        {
            separator += "\r" + indent;
            end = next;
        }

        var body = opening + (Cursor.IsKey ? item.Insert + ": " : "");
        var retrigger = Cursor.IsKey || container;
        if (item.Elements is { } elements)
        {
            var inner = "\r" + indent + "  ";
            body += "[" + inner + string.Join("," + inner, elements) + "\r" + indent + "]";
        }
        else if (container)
        {
            body += (item.Shape == "object" ? "{" : "[") + "\r" + indent + "  ";
            closing = "\r" + indent + (item.Shape == "object" ? "}" : "]") + separator + closing;
        }
        else if (item.Shape == "string")
        {
            body += "\"";
            closing = "\"" + separator + closing;
        }
        else if (!Cursor.IsKey) body += item.Insert;
        if (!container && item.Shape != "string" && !Cursor.IsKey) closing = separator + closing;
        return new CompletionEdit(start, end - start, body + closing, start + body.Length, retrigger);
    }
}
