var directory = args[0];
string InstallerPath(string path) => Path.GetRelativePath(directory, path).Replace('/', '\\').Replace("$", "$$");

using var manifest = File.CreateText(args[1]);
foreach (var path in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
    manifest.WriteLine($"Delete \"$INSTDIR\\{InstallerPath(path)}\"");
foreach (var path in Directory.EnumerateDirectories(directory, "*", SearchOption.AllDirectories).OrderDescending(StringComparer.Ordinal))
    manifest.WriteLine($"RMDir \"$INSTDIR\\{InstallerPath(path)}\"");
