using System.Collections.Concurrent;
using System.Text.Json;
using SagerNet;

namespace SFW.Profiles;

internal sealed class ConfigSchema
{
    private readonly JsonDocument _document = JsonDocument.Parse(Libbox.GenerateConfigSchema(),
        new JsonDocumentOptions { MaxDepth = 256 });
    private readonly ConcurrentDictionary<JsonElement, Variant[]> _variants = new();

    private sealed class Variant
    {
        public Dictionary<string, JsonElement> Properties { get; } = [];
        public HashSet<string> Required { get; } = [];
        public JsonElement Items;
        public JsonElement Additional;

        public Variant(JsonElement schema)
        {
            if (Child(schema, "properties") is { ValueKind: JsonValueKind.Object } properties)
                foreach (var field in properties.EnumerateObject()) Properties[field.Name] = field.Value;
            foreach (var key in Children(schema, "required")) Required.Add(key.GetString()!);
            Items = Child(schema, "items");
            Additional = Child(schema, "additionalProperties");
        }

        public Variant Merge(Variant other)
        {
            var result = new Variant(default)
            {
                Items = other.Items.ValueKind == JsonValueKind.Object ? other.Items : Items,
                Additional = other.Additional.ValueKind == JsonValueKind.Object ? other.Additional : Additional,
            };
            foreach (var field in Properties) result.Properties[field.Key] = field.Value;
            foreach (var field in other.Properties) result.Properties[field.Key] = field.Value;
            result.Required.UnionWith(Required);
            result.Required.UnionWith(other.Required);
            return result;
        }

        public JsonElement Property(string name) => Properties.GetValueOrDefault(name, Additional);
    }

    private static JsonElement Child(JsonElement node, string key) =>
        node.ValueKind == JsonValueKind.Object && node.TryGetProperty(key, out var child) ? child : default;

    private static IEnumerable<JsonElement> Children(JsonElement node, string key) =>
        Child(node, key) is { ValueKind: JsonValueKind.Array } children ? children.EnumerateArray() : [];

    private JsonElement Resolve(JsonElement node)
    {
        for (var depth = 0; depth < 32 && Child(node, "$ref") is { ValueKind: JsonValueKind.String } reference; depth++)
        {
            var path = reference.GetString()!;
            if (!path.StartsWith("#/", StringComparison.Ordinal)) break;
            node = _document.RootElement;
            foreach (var part in path[2..].Split('/'))
                node = Child(node, part.Replace("~1", "/").Replace("~0", "~"));
        }
        return node;
    }

    private Variant[] Expand(JsonElement node, int depth = 0)
    {
        node = Resolve(node);
        if (depth >= 32 || node.ValueKind != JsonValueKind.Object) return [];
        if (_variants.TryGetValue(node, out var cached)) return cached;
        Variant[] variants = [new(node)];
        foreach (var part in Children(node, "allOf"))
        {
            var other = Expand(part, depth + 1);
            variants = variants.SelectMany(left => other.Select(left.Merge)).ToArray();
        }
        foreach (var union in new[] { "oneOf", "anyOf" })
        {
            var choices = Children(node, union).SelectMany(child => Expand(child, depth + 1)).ToArray();
            if (choices.Length != 0)
                variants = variants.SelectMany(left => choices.Select(left.Merge)).ToArray();
        }
        return _variants.GetOrAdd(node, variants);
    }

    private static string Scalar(JsonElement value) => value.ValueKind == JsonValueKind.String
        ? value.GetString()! : value.GetRawText();

    private static IEnumerable<JsonElement> Allowed(JsonElement node)
    {
        if (Child(node, "const") is { ValueKind: not JsonValueKind.Undefined } constant) yield return constant;
        foreach (var item in Children(node, "enum")) yield return item;
    }

    private Variant[] Narrow(JsonElement[] nodes, ConfigCursor.Frame frame, string? exclude)
    {
        var variants = nodes.SelectMany(node => Expand(node)).ToArray();
        if (variants.Length < 2 || frame.Array) return variants;
        var matches = variants.Where(variant =>
        {
            foreach (var (name, value) in frame.Fields)
            {
                if (value == null || name == exclude || !variant.Properties.TryGetValue(name, out var property)) continue;
                var allowed = Allowed(Resolve(property));
                if (allowed.Any() && !allowed.Any(item => Scalar(item) == value)) return false;
            }
            return true;
        }).ToArray();
        return matches.Length > 0 ? matches : variants;
    }

    public CompletionItem[] GetItems(ConfigCursor cursor)
    {
        var frames = cursor.Path().Reverse().ToArray();
        JsonElement[] nodes = [_document.RootElement];
        for (var i = 1; i < frames.Length; i++)
        {
            var parent = frames[i - 1];
            var current = frames[i];
            var variants = Narrow(nodes, parent, null);
            nodes = variants.Select(v => parent.Array ? v.Items : v.Property(current.Key ?? ""))
                .Where(n => n.ValueKind == JsonValueKind.Object).Distinct().ToArray();
            if (nodes.Length == 0) return [];
        }

        var active = cursor.Active;
        var options = Narrow(nodes, active, cursor.IsKey ? cursor.CurrentKey : cursor.Property);
        if (cursor.IsKey) return Keys(options, cursor);
        var values = options.Select(v => active.Array ? v.Items : v.Property(cursor.Property!))
            .Where(n => n.ValueKind == JsonValueKind.Object).Distinct().ToArray();
        return Values(values, cursor);
    }

    private CompletionItem[] Keys(Variant[] variants, ConfigCursor cursor)
    {
        var discriminators = new HashSet<string>();
        if (variants.Length > 1)
        {
            foreach (var name in variants.SelectMany(v => v.Required).Distinct())
            {
                if (cursor.Active.Fields.GetValueOrDefault(name) != null) continue;
                var properties = variants.Where(v => v.Properties.ContainsKey(name))
                    .Select(v => Resolve(v.Properties[name])).ToArray();
                if (properties.All(p => Allowed(p).Any()) &&
                    properties.Select(p => string.Join('\0', Allowed(p).Select(Scalar))).Distinct().Skip(1).Any())
                    discriminators.Add(name);
            }
        }

        Dictionary<string, JsonElement> keys = [];
        foreach (var variant in variants)
        {
            if (discriminators.Any(key => variant.Required.Contains(key) &&
                !Allowed(Resolve(variant.Property(key))).Any(value => Scalar(value) == ""))) continue;
            foreach (var pair in variant.Properties) keys.TryAdd(pair.Key, pair.Value);
        }
        foreach (var name in discriminators)
            keys.TryAdd(name, variants.First(v => v.Properties.ContainsKey(name)).Properties[name]);

        var items = new List<CompletionItem>();
        foreach (var (name, property) in keys)
        {
            if (cursor.Active.Fields.ContainsKey(name) && name != cursor.CurrentKey ||
                !name.StartsWith(cursor.Prefix, StringComparison.OrdinalIgnoreCase)) continue;
            var parts = Parts(property).ToArray();
            var shapes = parts.Select(Shape).Where(s => s != "").Distinct().ToArray();
            var detail = string.Join(" | ", parts.Select(p => Allowed(p).Any() ? "enum" : Shape(p))
                .Where(s => s != "").Distinct());
            items.Add(new CompletionItem(name, detail)
            {
                Shape = shapes.Length == 1 ? shapes[0] : "",
                Insert = ConfigCompletion.Quote(name),
            });
        }
        return items.ToArray();
    }

    private IEnumerable<JsonElement> Parts(JsonElement schema, int depth = 0)
    {
        var node = Resolve(schema);
        if (depth >= 32 || node.ValueKind != JsonValueKind.Object) yield break;
        yield return node;
        foreach (var union in new[] { "allOf", "oneOf", "anyOf" })
            foreach (var option in Children(node, union))
                foreach (var part in Parts(option, depth + 1)) yield return part;
    }

    private static string Shape(JsonElement node)
    {
        if (Child(node, "type") is { ValueKind: JsonValueKind.String } type) return type.GetString()!;
        if (Child(node, "items").ValueKind == JsonValueKind.Object) return "array";
        if (Child(node, "properties").ValueKind == JsonValueKind.Object ||
            Child(node, "additionalProperties").ValueKind == JsonValueKind.Object) return "object";
        return Allowed(node).FirstOrDefault().ValueKind switch
        {
            JsonValueKind.String => "string",
            JsonValueKind.True or JsonValueKind.False => "boolean",
            JsonValueKind.Number => "number",
            _ => "",
        };
    }

    private CompletionItem[] Values(JsonElement[] schemas, ConfigCursor cursor)
    {
        Dictionary<string, CompletionItem> items = [];
        var parts = schemas.SelectMany(s => Parts(s)).Distinct().ToArray();
        void Add(string label, string insert, string detail)
        {
            if (label.Length > 0 && label.StartsWith(cursor.Prefix, StringComparison.OrdinalIgnoreCase))
                items.TryAdd(label, new CompletionItem(label, detail) { Insert = insert });
        }
        void ScalarItem(JsonElement item, string detail)
        {
            if (item.ValueKind == JsonValueKind.String ||
                !cursor.Quoted && item.ValueKind is JsonValueKind.True or JsonValueKind.False or JsonValueKind.Number)
                Add(Scalar(item), item.GetRawText(), detail);
        }
        foreach (var reference in parts.Select(p => Child(p, "x-tag-reference"))
                     .Where(p => p.ValueKind == JsonValueKind.String).Select(p => p.GetString()!).Distinct())
            foreach (var tag in cursor.References(reference)) Add(tag, ConfigCompletion.Quote(tag), reference);
        foreach (var part in parts)
        {
            foreach (var item in Allowed(part)) ScalarItem(item, "");
            if (!cursor.Quoted && Child(part, "type").ToString() == "boolean" && !Allowed(part).Any())
            {
                Add("true", "true", "boolean");
                Add("false", "false", "boolean");
            }
        }
        var forms = !cursor.Quoted && cursor.Prefix.Length == 0;
        foreach (var example in parts.SelectMany(p => Children(p, "examples")))
        {
            if (forms && !cursor.Active.Array && example.ValueKind == JsonValueKind.Array && example.GetArrayLength() > 0)
            {
                var entries = example.EnumerateArray().Select(v => v.GetRawText()).ToArray();
                var compact = "[" + string.Join(", ", entries) + "]";
                var title = compact.Length > 48 ? compact[..46] + "…]" : compact;
                items.TryAdd(compact, new CompletionItem(title, "example") { Elements = entries });
            }
            else ScalarItem(example, "example");
        }
        if (forms)
        {
            var shapes = parts.Select(Shape).Where(s => s != "").Distinct().ToArray();
            if (shapes.Length > 1 || cursor.Active.Array || items.Count == 0)
            {
                foreach (var shape in new[] { "array", "object", "string" })
                {
                    if (!shapes.Contains(shape)) continue;
                    if (shape == "string" && (shapes.Length == 1 || !parts.Any(p => Shape(p) == "string" &&
                        !Allowed(p).Any() && !Children(p, "examples").Any()))) continue;
                    var label = shape switch { "array" => "[]", "object" => "{}", _ => "\"\"" };
                    items.TryAdd(label, new CompletionItem(label, shape) { Shape = shape });
                }
            }
        }
        return items.Values.ToArray();
    }
}
