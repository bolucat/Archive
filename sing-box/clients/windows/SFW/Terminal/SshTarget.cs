using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.UI.Xaml;
using SagerNet;
using SFW.Settings;

namespace SFW.Terminal;

internal sealed record SshTarget(RemoteServer? Server, string Endpoint, TailscalePeer Peer, string Username, string TerminalType)
{
    private const string SettingsKey = "tailscale-ssh";
    internal const string DefaultUsername = "root";
    internal const string DefaultType = "xterm-256color";

    public static event Action? OptionsSaved;

    public string Name => PeerName(Peer);
    public string Title => $"{Username}@{Name}";

    public static string PeerName(TailscalePeer peer)
    {
        if (peer.DNSName.Length > 0)
        {
            var dns = peer.DNSName.Trim('.');
            var dot = dns.IndexOf('.');
            var label = (dot >= 0 ? dns[..dot] : dns).Trim();
            if (label.Length > 0) return label;
        }
        if (!string.IsNullOrWhiteSpace(peer.HostName)) return peer.HostName.Trim();
        return peer.TailscaleIPs.FirstOrDefault() ?? peer.StableID;
    }

    private static JsonObject Options(Preferences preferences) =>
        preferences.ReadJson(SettingsKey) is { ValueKind: JsonValueKind.Object } value
            ? JsonObject.Create(value)!
            : new JsonObject();

    private static string? ReadString(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var result) ? result.Trim() : null;

    private static bool ReadBool(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<bool>(out var result) && result;

    public static bool Remembered(Preferences preferences, TailscalePeer peer) =>
        ReadBool(Options(preferences)[peer.StableID]?["remember"]);

    public static SshTarget Load(Preferences preferences, RemoteServer? server, string endpoint, TailscalePeer peer)
    {
        var settings = Options(preferences)[peer.StableID];
        var username = ReadString(settings?["username"]);
        var terminalType = ReadString(settings?["terminalType"]);
        return new SshTarget(server, endpoint, peer,
            !string.IsNullOrEmpty(username) ? username : DefaultUsername,
            !string.IsNullOrEmpty(terminalType) ? terminalType : DefaultType);
    }

    internal static void Save(Preferences preferences, SshTarget target, bool remember)
    {
        var options = Options(preferences);
        options[target.Peer.StableID] = new JsonObject
        {
            ["username"] = target.Username,
            ["terminalType"] = target.TerminalType,
            ["remember"] = remember,
        };
        preferences.WriteJson(SettingsKey, writer => options.WriteTo(writer));
        OptionsSaved?.Invoke();
    }

    public async Task<SshTarget?> PromptAsync(XamlRoot root, Preferences preferences)
    {
        var dialog = new SshOptionsDialog(this, preferences) { XamlRoot = root };
        await DialogQueue.ShowAsync(dialog);
        return dialog.ResultTarget;
    }

    public CommandClient CreateClient()
    {
        if (Server == null) return Libbox.NewStandaloneCommandClient()!;
        using var options = Libbox.NewRemoteConnectionOptions();
        options.URL = Server.ConnectUrl;
        options.Secret = Server.Secret;
        return Libbox.NewStandaloneRemoteCommandClient(options)!;
    }
}
