using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.Win32;

namespace SFW.Settings;

internal sealed record RemoteServer(string Id, string Name, string Url, string Secret)
{
    public string ConnectUrl => Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
        Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ? Url : "http://" + Url;
    public string DisplayName => !string.IsNullOrWhiteSpace(Name) ? Name :
        Uri.TryCreate(ConnectUrl, UriKind.Absolute, out var uri) ? uri.Authority : Url;

    public static string NormalizeUrl(string text)
    {
        var url = text.Trim().TrimEnd('/');
        return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ? url[7..] : url;
    }
}

internal sealed class Preferences : IDisposable
{
    public static readonly string DirectoryPath =
        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\SagerNet\sing-box")?.GetValue("ApplicationDataDirectory")
            is string { Length: > 0 } path ? path : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "sing-box");
    public static readonly string CacheDirectory = Path.Combine(DirectoryPath, "application_cache");

    private readonly SqliteConnection _database = new(new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(DirectoryPath, "settings.db"),
    }.ToString());

    internal SqliteConnection Database => _database;
    public List<RemoteServer> Servers { get; } = [];

    public Preferences()
    {
        _database.Open();
        using var command = _database.CreateCommand();
        command.CommandText = """
            PRAGMA journal_mode = WAL;
            PRAGMA synchronous = NORMAL;
            CREATE TABLE IF NOT EXISTS preferences (name TEXT PRIMARY KEY, data BLOB NOT NULL);
            CREATE TABLE IF NOT EXISTS remote_servers (
                id TEXT PRIMARY KEY, name TEXT NOT NULL, url TEXT NOT NULL, secret TEXT NOT NULL, item_order INTEGER NOT NULL
            );
            """;
        command.ExecuteNonQuery();
        command.CommandText = "SELECT id, name, url, secret FROM remote_servers ORDER BY item_order";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var server = new RemoteServer(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3));
            if (server.Url.StartsWith("safe-storage:", StringComparison.Ordinal) || server.Secret.StartsWith("safe-storage:", StringComparison.Ordinal))
                throw new InvalidDataException("The previous desktop app has not finished migrating its encrypted settings.");
            Servers.Add(server);
        }
    }

    public JsonElement? ReadJson(string name)
    {
        using var command = _database.CreateCommand();
        command.CommandText = "SELECT data FROM preferences WHERE name = $name";
        command.Parameters.AddWithValue("$name", name);
        return command.ExecuteScalar() is byte[] data ? JsonElement.Parse(data) : null;
    }

    public string Read(string name, string fallback = "")
    {
        if (ReadJson(name) is not { } value) return fallback;
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString()!,
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Number => value.GetRawText(),
            _ => fallback,
        };
    }

    public void Write(string name, string? value, SqliteTransaction? transaction = null)
    {
        if (value != null)
        {
            WriteJson(name, writer => writer.WriteStringValue(value), transaction);
            return;
        }
        using var command = _database.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "DELETE FROM preferences WHERE name = $name";
        command.Parameters.AddWithValue("$name", name);
        command.ExecuteNonQuery();
    }

    public void Write(string name, bool value) => WriteJson(name, writer => writer.WriteBooleanValue(value));
    public void Write(string name, long value) => WriteJson(name, writer => writer.WriteNumberValue(value));

    public void WriteJson(string name, Action<Utf8JsonWriter> write, SqliteTransaction? transaction = null)
    {
        using var data = new MemoryStream();
        using (var writer = new Utf8JsonWriter(data)) write(writer);
        using var command = _database.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO preferences (name, data) VALUES ($name, $data)
            ON CONFLICT(name) DO UPDATE SET data=excluded.data
            """;
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$data", data.ToArray());
        command.ExecuteNonQuery();
    }

    public void Save(RemoteServer server)
    {
        var index = Servers.FindIndex(s => s.Id == server.Id);
        var makeDefault = index < 0 && Read("active_remote_server_id").Length == 0;
        using var transaction = _database.BeginTransaction();
        using var command = _database.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO remote_servers (id, name, url, secret, item_order)
            VALUES ($id, $name, $url, $secret, (SELECT IFNULL(MAX(item_order), -1) + 1 FROM remote_servers))
            ON CONFLICT (id) DO UPDATE SET name=$name, url=$url, secret=$secret
            """;
        command.Parameters.AddWithValue("$id", server.Id);
        command.Parameters.AddWithValue("$name", server.Name);
        command.Parameters.AddWithValue("$url", server.Url);
        command.Parameters.AddWithValue("$secret", server.Secret);
        command.ExecuteNonQuery();
        if (makeDefault) Write("active_remote_server_id", server.Id, transaction);
        transaction.Commit();
        if (index < 0) Servers.Add(server);
        else Servers[index] = server;
    }

    public void Delete(RemoteServer server)
    {
        using var command = _database.CreateCommand();
        var active = Read("active_remote_server_id") == server.Id;
        var selected = Read("desktop-active-server") == server.Id;
        using var transaction = _database.BeginTransaction();
        command.Transaction = transaction;
        if (active) Write("active_remote_server_id", Servers.FirstOrDefault(item => item.Id != server.Id)?.Id, transaction);
        if (selected) Write("desktop-active-server", "local", transaction);
        command.CommandText = "DELETE FROM remote_servers WHERE id=$id";
        command.Parameters.AddWithValue("$id", server.Id);
        command.ExecuteNonQuery();
        transaction.Commit();
        Servers.Remove(server);
    }

    public void Dispose() => _database.Dispose();
}
