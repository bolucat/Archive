using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.UI.Dispatching;
using SagerNet;
using SFW.Settings;

namespace SFW.Profiles;

internal sealed class ProfileStore : IDisposable
{
    private const string SelectionKey = "selected_profile_id";
    private readonly Preferences _preferences;
    private readonly string _directory;
    private readonly HttpClient _http = new()
    {
        Timeout = TimeSpan.FromSeconds(30),
        MaxResponseContentBufferSize = 16 * 1024 * 1024,
    };
    private readonly DispatcherQueueTimer _timer = DispatcherQueue.GetForCurrentThread().CreateTimer();
    private readonly Dictionary<string, long> _attempts = [];
    private readonly Dictionary<string, Task> _operations = [];
    private readonly HashSet<string> _updating = [];
    private readonly List<Profile> _items = [];
    private bool _disposed;

    public IReadOnlyList<Profile> Items => _items;
    public Profile? Selected { get; private set; }
    public event Action? Changed;
    public event Action? SelectedContentChanged;
    public event Action? UpdatingChanged;
    public event Action<string>? ContentUpdated;
#pragma warning disable CS0067
#pragma warning restore CS0067

    public ProfileStore(Preferences preferences)
    {
        _preferences = preferences;
        _directory = Path.Combine(Preferences.DirectoryPath, "profiles");
        Directory.CreateDirectory(_directory);
        using var command = preferences.Database.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS profiles (
                id TEXT PRIMARY KEY, name TEXT NOT NULL, type TEXT NOT NULL,
                remote_url TEXT, auto_update INTEGER NOT NULL,
                auto_update_interval_minutes INTEGER NOT NULL, last_updated INTEGER,
                item_order INTEGER NOT NULL
            );
            """;
        command.ExecuteNonQuery();
        command.CommandText = """
            SELECT id, name, type, remote_url, auto_update, auto_update_interval_minutes, last_updated
            FROM profiles ORDER BY item_order;
            """;
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var remote = reader.GetString(2) == "remote";
                var url = reader.IsDBNull(3) ? "" : reader.GetString(3);
                if (url.StartsWith("safe-storage:", StringComparison.Ordinal)) url = "";
                _items.Add(new Profile(reader.GetString(0), reader.GetString(1), remote ? url : null,
                    reader.GetBoolean(4), Profile.UpdateInterval(reader.GetInt32(5)), reader.IsDBNull(6) ? null : reader.GetInt64(6)));
            }
        }
        var selected = preferences.Read(SelectionKey);
        Selected = _items.Find(p => p.Id == selected) ?? _items.FirstOrDefault();
        _timer.IsRepeating = false;
        _timer.Tick += UpdateDue;
        ScheduleUpdates();
    }

    private string ContentPath(string id) => Path.Combine(_directory, $"{id}.json");

    public bool IsUpdating(string id) => _updating.Contains(id);

    public Task<string> ReadSelectedAsync() => ReadAsync(Selected ?? throw new InvalidOperationException("Select a profile first."));

    public Task<string> ReadAsync(Profile profile) => File.ReadAllTextAsync(ContentPath(profile.Id));

    private async Task RunSerializedAsync(string id, Func<Task> operation)
    {
        var previous = _operations.GetValueOrDefault(id);
        var current = ExecuteAsync(previous, operation);
        _operations[id] = current;
        try
        {
            await current;
        }
        finally
        {
            if (_operations.TryGetValue(id, out var latest) && ReferenceEquals(latest, current))
            {
                _operations.Remove(id);
                ScheduleUpdates();
            }
        }

        static async Task ExecuteAsync(Task? prior, Func<Task> work)
        {
            if (prior is not null)
            {
                try { await prior; }
                catch (Exception) { }
            }
            await work();
        }
    }

    public void Select(string id)
    {
        if (Selected?.Id == id) return;
        var profile = _items.First(p => p.Id == id);
        _preferences.Write(SelectionKey, id);
        Selected = profile;
        Changed?.Invoke();
        SelectedContentChanged?.Invoke();
    }

    public void Move(Profile profile, int offset)
    {
        var index = _items.FindIndex(p => p.Id == profile.Id);
        var next = index + offset;
        if (index < 0 || next < 0 || next >= _items.Count) return;
        var reordered = _items.ToList();
        (reordered[index], reordered[next]) = (reordered[next], reordered[index]);
        Reorder(reordered);
    }

    public void Reorder(IReadOnlyList<Profile> reordered)
    {
        if (reordered.Count != _items.Count || reordered.DistinctBy(p => p.Id).Count() != _items.Count) return;
        var current = _items.ToDictionary(p => p.Id);
        if (reordered.Any(p => !current.ContainsKey(p.Id))) return;
        using var transaction = _preferences.Database.BeginTransaction();
        using var command = _preferences.Database.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "UPDATE profiles SET item_order = $position WHERE id = $id";
        for (var i = 0; i < reordered.Count; i++)
        {
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$position", i);
            command.Parameters.AddWithValue("$id", reordered[i].Id);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
        _items.Clear();
        _items.AddRange(reordered.Select(p => current[p.Id]));
        Changed?.Invoke();
    }

    public Task DeleteAsync(Profile profile) => RunSerializedAsync(profile.Id, () =>
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_items.Any(p => p.Id == profile.Id)) return Task.CompletedTask;
        DeleteCore(profile);
        return Task.CompletedTask;
    });

    public void Delete(Profile profile)
    {
        if (_operations.ContainsKey(profile.Id)) throw new InvalidOperationException("Wait for the profile update to finish.");
        DeleteCore(profile);
    }

    private void DeleteCore(Profile profile)
    {
        var selected = Selected?.Id == profile.Id;
        var replacement = _items.FirstOrDefault(p => p.Id != profile.Id);
        using var transaction = _preferences.Database.BeginTransaction();
        using var command = _preferences.Database.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "DELETE FROM profiles WHERE id = $id";
        command.Parameters.AddWithValue("$id", profile.Id);
        command.ExecuteNonQuery();
        if (selected) _preferences.Write(SelectionKey, replacement?.Id, transaction);
        transaction.Commit();
        _items.RemoveAll(p => p.Id == profile.Id);
        _attempts.Remove(profile.Id);
        if (selected) Selected = replacement;
        ScheduleUpdates();
        Changed?.Invoke();
        try { File.Delete(ContentPath(profile.Id)); }
        catch (Exception error) { Trace.TraceWarning($"Delete profile content {profile.Id}: {error.Message}"); }
    }

    public Task SaveAsync(Profile profile, string? content = null, bool refresh = false) =>
        RunSerializedAsync(profile.Id, () => SaveCoreAsync(profile, content, refresh));

    private async Task SaveCoreAsync(Profile profile, string? content, bool refresh)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var id = profile.Id;
        var current = _items.Find(p => p.Id == id);
        if (refresh && current is null) return;
        if (refresh && current is not null) profile = current;
        var changed = false;
        var path = ContentPath(id);
        var temp = path + "." + Guid.NewGuid() + ".tmp";
        var notifyUpdating = refresh || (profile.IsRemote && content is null && current?.RemoteUrl != profile.RemoteUrl);
        if (notifyUpdating && _updating.Add(id)) UpdatingChanged?.Invoke();
        try
        {
            if (profile.IsRemote)
            {
                if (refresh) _attempts[id] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (refresh || (content is null && current?.RemoteUrl != profile.RemoteUrl))
                {
                    if (!Uri.TryCreate(profile.RemoteUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
                        throw new ArgumentException("Enter an HTTP or HTTPS URL.");
                    content = await DownloadAsync(uri);
                    profile = profile with { LastUpdated = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() };
                }
                else if (current is not null)
                {
                    profile = profile with { LastUpdated = current.LastUpdated };
                }
            }
            if (content is not null)
            {
                changed = current is null || !File.Exists(path) || content != await File.ReadAllTextAsync(path);
                if (changed)
                {
                    if (current is null || profile.IsRemote)
                        await Task.Run(() => Libbox.CheckConfig(content));
                    await File.WriteAllTextAsync(temp, content);
                }
            }
            ObjectDisposedException.ThrowIf(_disposed, this);
            var name = profile.Name;
            for (int i = 1; _items.Any(other => other.Id != id && other.Name == name); i++)
                name = $"{profile.Name} ({i})";
            profile = profile with { Name = name };
            using var transaction = _preferences.Database.BeginTransaction();
            using var command = _preferences.Database.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO profiles (id, name, type, remote_url, auto_update, auto_update_interval_minutes, last_updated, item_order)
                VALUES ($id, $name, $type, $url, $auto, $interval, $updated, (SELECT COALESCE(MAX(item_order) + 1, 0) FROM profiles))
                ON CONFLICT(id) DO UPDATE SET name=$name, remote_url=$url, auto_update=$auto,
                    auto_update_interval_minutes=$interval, last_updated=$updated
                """;
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$type", profile.IsRemote ? "remote" : "local");
            command.Parameters.AddWithValue("$url", (object?)profile.RemoteUrl ?? DBNull.Value);
            command.Parameters.AddWithValue("$auto", profile.AutoUpdate);
            command.Parameters.AddWithValue("$interval", profile.IntervalMinutes);
            command.Parameters.AddWithValue("$updated", (object?)profile.LastUpdated ?? DBNull.Value);
            command.ExecuteNonQuery();
            if (current is null) _preferences.Write(SelectionKey, id, transaction);
            if (changed) File.Move(temp, path, true);
            transaction.Commit();

            var existingIndex = _items.FindIndex(p => p.Id == id);
            if (existingIndex < 0) _items.Add(profile);
            else _items[existingIndex] = profile;
            if (current is null || Selected?.Id == id) Selected = profile;
        }
        finally
        {
            if (notifyUpdating && _updating.Remove(id)) UpdatingChanged?.Invoke();
            if (current is null) _attempts.Remove(id);
            ScheduleUpdates();
            if (changed)
            {
                try { File.Delete(temp); }
                catch (Exception) { }
            }
        }
        Changed?.Invoke();
        if (changed) ContentUpdated?.Invoke(id);
        if (Selected?.Id == id && changed && current is not null && profile.IsRemote)
            SelectedContentChanged?.Invoke();
    }

    private async Task<string> DownloadAsync(Uri uri)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new UriBuilder(uri) { UserName = "", Password = "" }.Uri);
        if (uri.UserInfo.Length > 0)
        {
            var parts = uri.UserInfo.Split(':', 2);
            var credentials = Uri.UnescapeDataString(parts[0]) + ":" +
                              (parts.Length == 2 ? Uri.UnescapeDataString(parts[1]) : "");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials)));
        }
        request.Headers.UserAgent.ParseAdd(App.UserAgent);
        using var response = await _http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        if (response.StatusCode != HttpStatusCode.OK)
            throw new HttpRequestException($"HTTP {(int)response.StatusCode} {response.ReasonPhrase} {body[..Math.Min(body.Length, 512)]}");
        return body;
    }

    private long NextUpdate(Profile p) =>
        Math.Max(p.LastUpdated ?? 0, _attempts.GetValueOrDefault(p.Id)) + p.IntervalMinutes * 60_000L;

    private IEnumerable<Profile> Scheduled => _items.Where(p =>
        p.AutoUpdate && p.CanRefresh && !_operations.ContainsKey(p.Id));

    private void ScheduleUpdates()
    {
        if (_disposed) return;
        _timer.Stop();
        var next = Scheduled.Select(NextUpdate).DefaultIfEmpty(long.MaxValue).Min();
        if (next == long.MaxValue) return;
        _timer.Interval = TimeSpan.FromMilliseconds(Math.Clamp(next - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), 1, int.MaxValue));
        _timer.Start();
    }

    private async void UpdateDue(DispatcherQueueTimer sender, object args)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var due = Scheduled.Where(p => NextUpdate(p) <= now).ToList();
        await Task.WhenAll(due.Select(async profile =>
        {
            try
            {
                await SaveAsync(profile, refresh: true);
            }
            catch (Exception error)
            {
                if (!_disposed) Trace.TraceWarning($"Update profile {profile.Name}: {error.Message}");
            }
        }));
        ScheduleUpdates();
    }

    public void Dispose()
    {
        _disposed = true;
        _timer.Stop();
        _timer.Tick -= UpdateDue;
        _http.Dispose();
    }
}
