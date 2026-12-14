param(
    [string]$InstallationDirectory,
    [string]$ApplicationDataDirectory,
    [string]$UserSid,
    [switch]$Wait,
    [switch]$Finalize
)

$ErrorActionPreference = "Stop"

try {
    $marker = Join-Path $PSScriptRoot "sfw-migration-started"
    $started = [System.IO.File]::Exists($marker)
    $canMigrate = $false
    if (-not $started -and -not $Finalize -and $InstallationDirectory -and
        [System.IO.File]::Exists((Join-Path $InstallationDirectory "resources\app.asar"))) {
        $executable = Join-Path $InstallationDirectory "sing-box.exe"
        $version = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($executable).ProductVersion
        if ($version -match '^(\d+)\.(\d+)\.(\d+)') {
            $release = [version]::new([int]$Matches[1], [int]$Matches[2], [int]$Matches[3])
            if ($release -gt [version]"1.14.0") {
                exit 0
            }
            if ($release -eq [version]"1.14.0") {
                # Electron's numeric PE version can omit the prerelease suffix.
                if ($version -match '^1\.14\.0(?:\.\d+)?$') {
                    foreach ($id in @("b04debae-1e49-5a92-ae01-360bcd3e85c5", "b6d2f0ca-087a-57c9-83bc-d950658cb858")) {
                        $location = [Microsoft.Win32.Registry]::GetValue(
                            "HKEY_LOCAL_MACHINE\Software\$id", "InstallLocation", "")
                        if (-not $location -or $location.TrimEnd("\") -ne $InstallationDirectory.TrimEnd("\")) {
                            continue
                        }
                        $display = [Microsoft.Win32.Registry]::GetValue(
                            "HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Uninstall\$id", "DisplayVersion", "")
                        if ($display -match '^1\.14\.0(?:-|$)') {
                            $version = $display
                            break
                        }
                    }
                }
                if ($version -match '^1\.14\.0-alpha\.(\d+)') {
                    $alpha = [int]$Matches[1]
                    if ($alpha -ge 47) {
                        exit 0
                    }
                    $canMigrate = $alpha -ge 45
                } elseif ($version -match '^1\.14\.0(?:$|-(?:beta|rc)\.)') {
                    exit 0
                }
            }
        }
    }
    if ([string]::IsNullOrWhiteSpace($ApplicationDataDirectory)) {
        . (Join-Path $PSScriptRoot "installer-preflight.ps1") -InstallationDirectory $PSScriptRoot -UserSid $UserSid
        $ApplicationDataDirectory = Get-UserApplicationDataPath $UserSid
        if (-not [System.IO.Directory]::Exists($ApplicationDataDirectory)) {
            $ApplicationDataDirectory = Join-Path (Split-Path -Parent $ApplicationDataDirectory) "sing-box-for-desktop"
        }
    }
    $database = Join-Path $ApplicationDataDirectory "settings.db"
    $backup = "$database.pre-sfw"
    if ($started -ne [System.IO.File]::Exists($backup)) {
        # Keep a backup left by an interrupted installer for manual recovery.
        exit 5
    }
    if (-not $started -and -not [System.IO.File]::Exists($database)) {
        exit 0
    }
    foreach ($path in @($database, $backup)) {
        if ([System.IO.File]::Exists($path) -and
            ([System.IO.File]::GetAttributes($path) -band [System.IO.FileAttributes]::ReparsePoint)) {
            exit 3
        }
    }
    [void][Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot "InstallerSupport.exe"))
    if ($started) {
        $timer = [Diagnostics.Stopwatch]::StartNew()
        do {
            try {
                $status = [Box.Installer.LegacyData]::Check($database, $backup)
            } catch {
                $status = 3
            }
            if (-not $Wait -or $status -ne 1) { break }
            [Threading.Thread]::Sleep(200)
        } while ($timer.Elapsed.TotalSeconds -lt 15)
        if (-not $Finalize) {
            exit $status
        }
        if ($status -ne 0) {
            try {
                [Box.Installer.LegacyData]::Copy($backup, $database)
                $status = 4
            } catch {
                exit 5
            }
        }
        [System.IO.File]::Delete($marker)
        [System.IO.File]::Delete($backup)
        exit $status
    }
    if ([Box.Installer.LegacyData]::Check($database, $null) -eq 0) {
        exit 0
    }
    if ($Finalize) {
        exit 3
    }
    if (-not $canMigrate) {
        exit 2
    }
    [System.IO.File]::Open($backup, [System.IO.FileMode]::CreateNew).Dispose()
    try {
        [Box.Installer.LegacyData]::Copy($database, $backup)
        [System.IO.File]::WriteAllText($marker, "")
    } catch {
        [System.IO.File]::Delete($backup)
        exit 3
    }
    exit 1
} catch {
    exit 3
}
