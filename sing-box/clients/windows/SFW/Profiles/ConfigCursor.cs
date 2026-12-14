using System.Text.Json;

namespace SFW.Profiles;

internal sealed class ConfigCursor
{
    internal enum Phase { Key, Colon, Value, Next }

    internal sealed class Frame(Frame? parent, string? key, int start, bool array)
    {
        public Frame? Parent { get; } = parent;
        public string? Key { get; } = key;
        public int Start { get; } = start;
        public int Close { get; set; } = -1;
        public bool Array { get; } = array;
        public Dictionary<string, string?> Fields { get; } = [];
        public string? Current;
        public Phase Phase = array ? ConfigCursor.Phase.Value : ConfigCursor.Phase.Key;
        public int PreviousEnd;

        public string? TagKind => Parent is not { Array: true } container ? null
            : (container.Parent?.Key, container.Key) switch
            {
                (null, "outbounds" or "endpoints") => "outbound",
                (null, "inbounds") => "inbound",
                ("dns", "servers") => "dns_server",
                ("route", "rule_set") => "rule_set",
                (null, "certificate_providers") => "certificate_provider",
                (null, "http_clients") => "http_client",
                (null, "network_namespaces") => "network_namespace",
                _ => null,
            };
    }

    public required Frame Active { get; init; }
    public required int Caret { get; init; }
    public required int Start { get; init; }
    public required int End { get; init; }
    public required string Prefix { get; init; }
    public required bool Quoted { get; init; }
    public string? Property { get; init; }
    public string? CurrentKey { get; init; }
    public int MissingComma { get; init; }
    public bool IsKey => !Active.Array && Property == null;
    private List<(Frame Source, string Kind, string Value)> Tags { get; init; } = [];

    public IEnumerable<Frame> Path()
    {
        for (Frame? frame = Active; frame != null; frame = frame.Parent)
            yield return frame;
    }

    public IEnumerable<string> References(string kind)
    {
        var parents = Path().ToHashSet();
        var excluded = Tags.Where(tag => tag.Kind == kind && parents.Contains(tag.Source)).Select(tag => tag.Value).ToHashSet();
        foreach (var tag in Tags)
            if (tag.Kind == kind && !excluded.Contains(tag.Value)) yield return tag.Value;
    }

    // Frames stay live after capturing the cursor, so later fields can discriminate a
    // variant and tags below an unfinished expression remain available.
    public static ConfigCursor? Scan(string text, int caret, CancellationToken cancellation, bool prefixOnly = false)
    {
        if (caret < 0 || caret > text.Length) return null;
        Frame? frame = null;
        ConfigCursor? result = null;
        List<(Frame, string, string)> tags = [];

        void Capture(int start, int end, bool quoted, string? current = null)
        {
            if (frame == null || frame.Phase == Phase.Colon || result != null) return;
            var key = !frame.Array && frame.Phase != Phase.Value;
            result = new ConfigCursor
            {
                Active = frame,
                Caret = caret,
                Start = start,
                End = end,
                Prefix = text[(quoted ? start + 1 : start)..caret],
                Quoted = quoted,
                Property = key || frame.Array ? null : frame.Current,
                CurrentKey = key ? current : null,
                MissingComma = frame.Phase == Phase.Next ? frame.PreviousEnd : -1,
                Tags = tags,
            };
        }

        var i = 0;
        while (i < text.Length)
        {
            if ((i & 1023) == 0) cancellation.ThrowIfCancellationRequested();
            if (i == caret) Capture(i, i, false);
            if (prefixOnly && i >= caret) return result;
            var c = text[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }
            if (c == '/' && SkipComment(text, i) is var after && after > i)
            {
                if (i < caret && (caret < after || caret == after && text[i + 1] == '/')) return null;
                i = after;
                continue;
            }
            if (c is '{' or '[')
            {
                frame = new Frame(frame, frame?.Array == false ? frame.Current : null, i, c == '[');
                i++;
                continue;
            }
            if (c is '}' or ']')
            {
                if (frame != null)
                {
                    frame.Close = i;
                    frame = frame.Parent;
                    if (frame != null)
                    {
                        frame.Phase = Phase.Next;
                        frame.PreviousEnd = i + 1;
                    }
                }
                i++;
                continue;
            }
            if (c is ',' or ':')
            {
                if (frame != null)
                {
                    frame.Phase = c == ':' || frame.Array ? Phase.Value : Phase.Key;
                    if (c == ',') frame.Current = null;
                }
                i++;
                continue;
            }

            var start = i;
            var quoted = c == '"';
            int end;
            if (quoted)
            {
                i++;
                while (i < text.Length && text[i] is not ('"' or '\r' or '\n'))
                {
                    if (text[i] == '\\' && i + 1 < text.Length) i++;
                    i++;
                }
                end = i;
                if (i < text.Length && text[i] == '"') i++;
            }
            else
            {
                i++;
                while (i < text.Length && !char.IsWhiteSpace(text[i]) &&
                       text[i] is not ('{' or '}' or '[' or ']' or ',' or ':' or '"' or '/')) i++;
                end = i;
            }
            if (frame == null) continue;
            var token = text[(quoted ? start + 1 : start)..end];
            if (quoted && token.Contains('\\') && i > end)
            {
                try
                {
                    using var parsed = JsonDocument.Parse(text.AsMemory(start, i - start));
                    token = parsed.RootElement.GetString()!;
                }
                catch (JsonException) { }
            }
            if (start < caret && caret <= end)
            {
                var replaceEnd = quoted && i == end ? caret : i;
                Capture(start, replaceEnd, quoted, token);
            }
            if (!frame.Array && frame.Phase != Phase.Value)
            {
                frame.Phase = Phase.Colon;
                frame.Current = token;
                frame.Fields[token] = null;
            }
            else
            {
                if (frame.Array && frame.Key == "tag" && frame.Parent?.TagKind is { } kind && quoted && token.Length > 0)
                    tags.Add((frame.Parent, kind, token));
                if (!frame.Array && frame.Current is { } property)
                {
                    frame.Fields[property] = token;
                    if (property == "tag" && quoted && token.Length > 0 && frame.TagKind is { } tagKind)
                        tags.Add((frame, tagKind, token));
                }
                frame.Phase = Phase.Next;
                frame.PreviousEnd = i;
            }
        }
        if (caret == text.Length) Capture(caret, caret, false);
        return result;
    }

    public static int NextToken(string text, int position)
    {
        while (position < text.Length)
        {
            if (char.IsWhiteSpace(text[position])) position++;
            else if (SkipComment(text, position) is var next && next > position) position = next;
            else break;
        }
        return position;
    }

    private static int SkipComment(string text, int index)
    {
        if (index + 1 >= text.Length || text[index] != '/') return index;
        if (text[index + 1] == '/')
        {
            var end = text.AsSpan(index + 2).IndexOfAny('\r', '\n');
            return end >= 0 ? index + 2 + end : text.Length;
        }
        if (text[index + 1] == '*')
        {
            var end = text.IndexOf("*/", index + 2, StringComparison.Ordinal);
            return end >= 0 ? end + 2 : text.Length;
        }
        return index;
    }
}
