using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using Microsoft.Win32;
using SFW.Services;

namespace SFW.Service;

internal static class ServiceData
{
    private const string LegacyDaemonSid = "S-1-5-80-1312116681-498703960-1663472398-2001210730-4218040922";
    private const string SettingsFile = "settings.json";
    private const string LegacySettingsFile = "security.json";
    private static string InstalledRoot =>
        Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\SagerNet\sing-box", "DaemonDataDirectory", null)
            as string ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), WindowsService.Name);

    internal static void EnableInsecureMode()
    {
        using var identity = WindowsIdentity.GetCurrent();
        if (!new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator) || !WindowsService.IsInstalled)
        {
            throw new UnauthorizedAccessException();
        }
        var root = new DirectoryInfo(InstalledRoot);
        ValidateDirectory(root);
        var temporary = Path.Combine(root.FullName, Path.GetRandomFileName());
        try
        {
            using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                file.Write("""{"insecure_mode_enabled":true}"""u8);
            }
            File.Move(temporary, Path.Combine(root.FullName, SettingsFile), overwrite: true);
        }
        finally { File.Delete(temporary); }
    }

    internal static string Prepare(string[] startup)
    {
        var root = startup.Length > 0 ? startup[0] : InstalledRoot;
        var security = new DirectorySecurity();
        security.SetSecurityDescriptorSddlForm("O:SYD:P(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)");
        var dataRoot = new DirectoryInfo(root);
        dataRoot.Create(security);
        var owner = LegacyOwner(dataRoot.FullName);
        var repaired = startup.Length > 0 && owner != null && RepairLegacyAccess(dataRoot, owner);
        ValidateDirectory(dataRoot);
        if (startup is [_, "--migrate", var previousRoot])
        {
            if (repaired || !TrustedSource(new DirectoryInfo(previousRoot)))
            {
                File.Delete(Path.Combine(dataRoot.FullName, SettingsFile));
                File.Delete(Path.Combine(dataRoot.FullName, LegacySettingsFile));
            }
            if (owner != null) Migrate(dataRoot.FullName, owner, security);
        }
        return dataRoot.FullName;
    }

    private static string? LegacyOwner(string root)
    {
        var path = Path.Combine(root, "owner.json");
        if (!File.Exists(path)) return null;
        using var owner = JsonDocument.Parse(File.ReadAllBytes(path));
        return owner.RootElement.GetProperty("user_id").GetString();
    }

    private static bool RepairLegacyAccess(DirectoryInfo root, string userSid)
    {
        var permissions = root.GetAccessControl(AccessControlSections.Owner | AccessControlSections.Access);
        if (!permissions.AreAccessRulesProtected || root.Attributes.HasFlag(FileAttributes.ReparsePoint) ||
            permissions.GetOwner(typeof(SecurityIdentifier)) is not SecurityIdentifier owner ||
            !owner.IsWellKnown(WellKnownSidType.LocalSystemSid)) return false;
        var rules = permissions.GetAccessRules(true, true, typeof(SecurityIdentifier));
        if (rules.Count != 4) return false;
        HashSet<string> expected = ["S-1-5-18", "S-1-5-32-544", LegacyDaemonSid, userSid];
        foreach (FileSystemAccessRule rule in rules)
        {
            if (rule.AccessControlType != AccessControlType.Allow || rule.FileSystemRights != FileSystemRights.FullControl ||
                rule.InheritanceFlags != (InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit) ||
                rule.PropagationFlags != PropagationFlags.None || !expected.Remove(rule.IdentityReference.Value)) return false;
        }
        permissions.PurgeAccessRules(new SecurityIdentifier(userSid));
        root.SetAccessControl(permissions);
        return true;
    }

    private static void Migrate(string root, string userSid, DirectorySecurity security)
    {
        var userHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(userSid)));
        var working = Path.Combine(root, "users", userHash);
        var settingsPath = Path.Combine(working, "start_options.json");
        if (!File.Exists(settingsPath)) return;
        var directory = new DirectoryInfo(Path.Combine(root, userSid));
        directory.Create(security);
        ValidateDirectory(directory);
        var settings = File.ReadAllBytes(settingsPath);
        var config = Path.Combine(working, "config.json");
        if (File.Exists(config)) File.Copy(config, Path.Combine(directory.FullName, "configuration.json"), overwrite: true);
        File.WriteAllBytes(Path.Combine(directory.FullName, "start_options.json"), settings);
        File.WriteAllBytes(Path.Combine(directory.FullName, "service.json"), settings);
    }

    private static bool TrustedSource(DirectoryInfo directory)
    {
        if (!directory.Exists) return false;
        try
        {
            ValidateDirectory(directory);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static void ValidateDirectory(DirectoryInfo directory)
    {
        var permissions = directory.GetAccessControl(AccessControlSections.Owner | AccessControlSections.Access);
        if (!permissions.AreAccessRulesProtected)
        {
            throw new UnauthorizedAccessException($"Unexpected permissions on {directory.FullName}.");
        }
        ValidatePermissions(directory, permissions);
    }

    private static void ValidatePermissions(FileSystemInfo item, FileSystemSecurity permissions)
    {
        if ((item.Attributes & FileAttributes.ReparsePoint) != 0 ||
            permissions.GetOwner(typeof(SecurityIdentifier)) is not SecurityIdentifier owner ||
            !(owner.IsWellKnown(WellKnownSidType.LocalSystemSid) ||
              item is FileInfo && owner.IsWellKnown(WellKnownSidType.BuiltinAdministratorsSid)))
        {
            throw new UnauthorizedAccessException($"Unexpected permissions on {item.FullName}.");
        }
        foreach (FileSystemAccessRule rule in permissions.GetAccessRules(true, true, typeof(SecurityIdentifier)))
        {
            var identity = (SecurityIdentifier)rule.IdentityReference;
            if (rule.AccessControlType == AccessControlType.Allow && !identity.IsWellKnown(WellKnownSidType.LocalSystemSid) &&
                !identity.IsWellKnown(WellKnownSidType.BuiltinAdministratorsSid) && identity.Value != LegacyDaemonSid)
            {
                throw new UnauthorizedAccessException($"Unexpected access to {item.FullName} for {identity.Value}.");
            }
        }
    }
}
