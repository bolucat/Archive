param(
    [Parameter(Mandatory = $true)][string]$InstallationDirectory,
    [string]$ApplicationDataDirectory,
    [string]$DaemonWorkingDirectory,
    [string]$InstallationID,
    [string]$UserSid,
    [string]$ResultOutputPath,
    [string]$ResultCodePath,
    [string]$ProcessIDPath,
    [switch]$AllowUnsafeInstallationDirectory,
    [Alias("RepairInstallationAncestors")][switch]$RepairPathAncestors,
    [switch]$ResetWorkingDirectory,
    [switch]$DeleteDataDirectories
)

$ErrorActionPreference = "Stop"
$reparsePoint = [System.IO.FileAttributes]::ReparsePoint
$trustedInstallationIdentities = @(
    "S-1-5-18",
    "S-1-5-32-544",
    "S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464"
)
$dangerousInstallationAccess = [uint32]0x500D0040

function Write-InstallerOutput([string]$Value) {
    if ([string]::IsNullOrWhiteSpace($ResultOutputPath)) {
        Write-Output $Value
        return
    }
    [System.IO.File]::WriteAllText(
        $ResultOutputPath,
        $Value,
        [System.Text.Encoding]::Unicode
    )
}

function Exit-Installer([int]$Code) {
    if (-not [string]::IsNullOrWhiteSpace($ResultCodePath)) {
        [System.IO.File]::WriteAllText(
            $ResultCodePath,
            [string]$Code,
            [System.Text.Encoding]::ASCII
        )
    }
    exit $Code
}

if (-not [string]::IsNullOrWhiteSpace($ProcessIDPath)) {
    [System.IO.File]::WriteAllText(
        $ProcessIDPath,
        [string]$PID,
        [System.Text.Encoding]::ASCII
    )
}

[void][Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot "InstallerSupport.exe"))

function Get-ExistingPath([string]$TargetPath) {
    $currentPath = [System.IO.Path]::GetFullPath($TargetPath)
    while (-not (Test-Path -LiteralPath $currentPath)) {
        $parentPath = [System.IO.Directory]::GetParent($currentPath)
        if ($null -eq $parentPath) {
            throw "The directory has no existing ancestor."
        }
        $currentPath = $parentPath.FullName
    }
    return $currentPath
}

function Get-InstallationAncestorPaths([string]$TargetPath, [string]$VolumeRoot) {
    $paths = [System.Collections.Generic.List[string]]::new()
    $currentPath = [System.IO.Directory]::GetParent(
        [System.IO.Path]::GetFullPath($TargetPath)
    ).FullName
    while (-not (Test-Path -LiteralPath $currentPath)) {
        $parentPath = [System.IO.Directory]::GetParent($currentPath)
        if ($null -eq $parentPath) {
            throw "The installation directory is outside its resolved volume."
        }
        $currentPath = $parentPath.FullName
    }
    $normalizedVolumeRoot = $VolumeRoot.TrimEnd("\")
    while ($true) {
        [void]$paths.Add($currentPath)
        if ([string]::Equals(
                $currentPath.TrimEnd("\"),
                $normalizedVolumeRoot,
                [System.StringComparison]::OrdinalIgnoreCase
            )) {
            break
        }
        $parentPath = [System.IO.Directory]::GetParent($currentPath)
        if ($null -eq $parentPath -or $parentPath.FullName -eq $currentPath) {
            throw "The installation directory is outside its resolved volume."
        }
        $currentPath = $parentPath.FullName
    }
    return $paths
}

function Test-PathOverlap([string]$FirstPath, [string]$SecondPath) {
    $first = [System.IO.Path]::GetFullPath($FirstPath).TrimEnd("\")
    $second = [System.IO.Path]::GetFullPath($SecondPath).TrimEnd("\")
    return $first.Equals($second, [System.StringComparison]::OrdinalIgnoreCase) -or
        $first.StartsWith($second + "\", [System.StringComparison]::OrdinalIgnoreCase) -or
        $second.StartsWith($first + "\", [System.StringComparison]::OrdinalIgnoreCase)
}

function Resolve-FixedNTFSVolume([string]$TargetPath) {
    $existingPath = Get-ExistingPath $TargetPath
    $volume = [Box.Installer.InstallationVolume]::ResolveVolumePath($existingPath)
    $driveType = [Box.Installer.InstallationVolume]::ResolveDriveType($volume)
    if ($driveType -ne [Box.Installer.InstallationVolume]::FixedDrive) {
        throw "The directory is not on a fixed local drive: $volume"
    }
    $fileSystem = [Box.Installer.InstallationVolume]::ResolveFileSystemName($volume)
    if (-not [string]::Equals(
            $fileSystem,
            "NTFS",
            [System.StringComparison]::OrdinalIgnoreCase
        )) {
        throw "The directory is not on NTFS: $fileSystem"
    }
    return $volume
}

function Get-RawDirectorySecurity([string]$Path) {
    $security = Get-Acl -LiteralPath $Path
    $binary = $security.GetSecurityDescriptorBinaryForm()
    return [System.Security.AccessControl.RawSecurityDescriptor]::new($binary, 0)
}

function Get-ServiceSid([string]$ServiceName) {
    $serviceNameBytes = [System.Text.Encoding]::Unicode.GetBytes($ServiceName.ToUpperInvariant())
    $hashAlgorithm = [System.Security.Cryptography.SHA1]::Create()
    try {
        $serviceNameHash = $hashAlgorithm.ComputeHash($serviceNameBytes)
    } finally {
        $hashAlgorithm.Dispose()
    }
    $subAuthorities = [System.Collections.Generic.List[uint32]]::new()
    for ($offset = 0; $offset -lt $serviceNameHash.Length; $offset += 4) {
        [void]$subAuthorities.Add([System.BitConverter]::ToUInt32($serviceNameHash, $offset))
    }
    return "S-1-5-80-$($subAuthorities -join '-')"
}

function Get-UnsafeInstallationAncestor([string[]]$Paths) {
    $repairableAncestor = $null
    foreach ($path in $Paths) {
        $item = Get-Item -LiteralPath $path -Force
        if (-not $item.PSIsContainer -or ($item.Attributes -band $reparsePoint)) {
            return [PSCustomObject]@{ Path = $path; ExitCode = 11 }
        }
        $security = Get-RawDirectorySecurity $path
        if ($null -eq $security.Owner -or $security.Owner.Value -notin $trustedInstallationIdentities) {
            return [PSCustomObject]@{ Path = $path; ExitCode = 12 }
        }
        if ($null -eq $security.DiscretionaryAcl) {
            return [PSCustomObject]@{ Path = $path; ExitCode = 12 }
        }
        foreach ($entry in $security.DiscretionaryAcl) {
            if ([int]$entry.AceType -ne [int][System.Security.AccessControl.AceType]::AccessAllowed -or
                (([int]$entry.AceFlags -band [int][System.Security.AccessControl.AceFlags]::InheritOnly) -ne 0) -or
                $entry.SecurityIdentifier.Value -in $trustedInstallationIdentities) {
                continue
            }
            $accessMask = [System.BitConverter]::ToUInt32(
                [System.BitConverter]::GetBytes([int]$entry.AccessMask),
                0
            )
            if (($accessMask -band $dangerousInstallationAccess) -ne 0) {
                if ($null -eq $repairableAncestor) {
                    $repairableAncestor = [PSCustomObject]@{ Path = $path; ExitCode = 13 }
                }
            }
        }
    }
    return $repairableAncestor
}

function Repair-PathAncestor([string]$Path) {
    $accessControl = Get-Acl -LiteralPath $Path
    $binary = $accessControl.GetSecurityDescriptorBinaryForm()
    $security = [System.Security.AccessControl.RawSecurityDescriptor]::new($binary, 0)
    $changed = $false
    for ($index = $security.DiscretionaryAcl.Count - 1; $index -ge 0; $index--) {
        $entry = $security.DiscretionaryAcl[$index]
        if ([int]$entry.AceType -ne [int][System.Security.AccessControl.AceType]::AccessAllowed -or
            (([int]$entry.AceFlags -band [int][System.Security.AccessControl.AceFlags]::InheritOnly) -ne 0) -or
            (([int]$entry.AceFlags -band [int][System.Security.AccessControl.AceFlags]::Inherited) -ne 0) -or
            $entry.SecurityIdentifier.Value -in $trustedInstallationIdentities) {
            continue
        }
        $accessMask = [System.BitConverter]::ToUInt32(
            [System.BitConverter]::GetBytes([int]$entry.AccessMask),
            0
        )
        if (($accessMask -band $dangerousInstallationAccess) -eq 0) {
            continue
        }
        $safeAccessMask = $accessMask -band (-bnot $dangerousInstallationAccess)
        if ($safeAccessMask -eq 0) {
            $security.DiscretionaryAcl.RemoveAce($index)
        } else {
            $entry.AccessMask = [System.BitConverter]::ToInt32(
                [System.BitConverter]::GetBytes([uint32]$safeAccessMask),
                0
            )
        }
        $changed = $true
    }
    if (-not $changed) {
        return
    }
    $updatedBinary = [byte[]]::new($security.BinaryLength)
    $security.GetBinaryForm($updatedBinary, 0)
    $accessControl.SetSecurityDescriptorBinaryForm(
        $updatedBinary,
        [System.Security.AccessControl.AccessControlSections]::Access
    )
    [Box.Installer.DirectoryAccessControl]::SetCurrentDirectoryAccessControl(
        $Path,
        $updatedBinary
    )
}

function Repair-PathAncestorPermissions([string[]]$Paths) {
    [array]::Reverse($Paths)
    foreach ($path in $Paths) {
        Repair-PathAncestor $path
    }
    [array]::Reverse($Paths)
}

function Remove-WorkingDirectoryTree([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) {
        return
    }
    $item = Get-Item -LiteralPath $Path -Force
    if ($item.Attributes -band $reparsePoint) {
        if ($item.PSIsContainer) {
            [System.IO.Directory]::Delete($item.FullName)
        } else {
            [System.IO.File]::Delete($item.FullName)
        }
        return
    }
    if (-not $item.PSIsContainer) {
        [System.IO.File]::Delete($item.FullName)
        return
    }
    foreach ($child in Get-ChildItem -LiteralPath $item.FullName -Force) {
        Remove-WorkingDirectoryTree $child.FullName
    }
    [System.IO.Directory]::Delete($item.FullName)
}

function Get-UserApplicationDataPath([string]$UserID) {
    $sid = [System.Security.Principal.SecurityIdentifier]::new($UserID)
    $machine = [Microsoft.Win32.RegistryKey]::OpenBaseKey(
        [Microsoft.Win32.RegistryHive]::LocalMachine,
        [Microsoft.Win32.RegistryView]::Registry64
    )
    try {
        $profile = $machine.OpenSubKey("SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList\$($sid.Value)")
        if ($null -eq $profile) {
            throw "The Windows user profile is unavailable."
        }
        try {
            $path = $profile.GetValue("ProfileImagePath")
        } finally {
            $profile.Dispose()
        }
    } finally {
        $machine.Dispose()
    }
    if ([string]::IsNullOrWhiteSpace($path)) {
        throw "The Windows user profile is unavailable."
    }
    foreach ($component in @("AppData", "Roaming")) {
        $path = Join-Path $path $component
        if ((Test-Path -LiteralPath $path) -and
            ((Get-Item -LiteralPath $path -Force).Attributes -band $reparsePoint)) {
            throw "The application data directory contains a reparse point: $path"
        }
    }
    return Join-Path $path "sing-box"
}

if ($MyInvocation.InvocationName -eq ".") {
    return
}

try {
    if (-not $AllowUnsafeInstallationDirectory) {
        try {
            $existingInstallationPath = Get-ExistingPath $InstallationDirectory
            $installationVolume = [Box.Installer.InstallationVolume]::ResolveVolumePath(
                $existingInstallationPath
            )
            $installationDriveType = [Box.Installer.InstallationVolume]::ResolveDriveType(
                $installationVolume
            )
            if ($installationDriveType -ne [Box.Installer.InstallationVolume]::FixedDrive) {
                Write-InstallerOutput $installationVolume
                Exit-Installer 14
            }
            $installationFileSystem = [Box.Installer.InstallationVolume]::ResolveFileSystemName(
                $installationVolume
            )
            if (-not [string]::Equals(
                    $installationFileSystem,
                    "NTFS",
                    [System.StringComparison]::OrdinalIgnoreCase
                )) {
                Write-InstallerOutput $installationFileSystem
                Exit-Installer 15
            }
        } catch {
            Write-InstallerOutput "$installationVolume`: $($_.Exception.Message)"
            Exit-Installer 16
        }

        if (Test-Path -LiteralPath $InstallationDirectory) {
            $installationItem = Get-Item -LiteralPath $InstallationDirectory -Force
            if (-not $installationItem.PSIsContainer -or ($installationItem.Attributes -band $reparsePoint)) {
                Exit-Installer 10
            }
            if ([Box.Installer.DirectoryAccessControl]::ContainsReparsePoint($InstallationDirectory)) {
                Exit-Installer 10
            }
        }

        $installationAncestorPaths = @(
            Get-InstallationAncestorPaths $InstallationDirectory $installationVolume
        )
        $unsafeInstallationAncestor = Get-UnsafeInstallationAncestor $installationAncestorPaths
        if ($RepairPathAncestors) {
            Repair-PathAncestorPermissions $installationAncestorPaths
            $unsafeInstallationAncestor = Get-UnsafeInstallationAncestor $installationAncestorPaths
            if ($null -ne $unsafeInstallationAncestor) {
                Write-InstallerOutput $unsafeInstallationAncestor.Path
                Exit-Installer 32
            }
        }
        if ($null -ne $unsafeInstallationAncestor) {
            Write-InstallerOutput $unsafeInstallationAncestor.Path
            Exit-Installer ([int]$unsafeInstallationAncestor.ExitCode)
        }
    }

    if ([string]::IsNullOrWhiteSpace($DaemonWorkingDirectory)) {
        $commonApplicationData = [Environment]::GetFolderPath(
            [Environment+SpecialFolder]::CommonApplicationData
        )
        $DaemonWorkingDirectory = Join-Path $commonApplicationData "sing-box-daemon"
    }
    $workingDirectory = [System.IO.Path]::GetFullPath($DaemonWorkingDirectory)
    if (Test-PathOverlap $InstallationDirectory $workingDirectory) {
        Write-InstallerOutput $workingDirectory
        Exit-Installer 23
    }
    try {
        $workingVolume = Resolve-FixedNTFSVolume $workingDirectory
        $workingAncestorPaths = @(
            Get-InstallationAncestorPaths $workingDirectory $workingVolume
        )
        $unsafeWorkingAncestor = Get-UnsafeInstallationAncestor $workingAncestorPaths
        if ($AllowUnsafeInstallationDirectory -and
            $null -ne $unsafeWorkingAncestor -and
            $unsafeWorkingAncestor.ExitCode -in @(12, 13)) {
            $unsafeWorkingAncestor = $null
        } elseif ($RepairPathAncestors -and
            $null -ne $unsafeWorkingAncestor -and
            $unsafeWorkingAncestor.ExitCode -eq 13) {
            Repair-PathAncestorPermissions $workingAncestorPaths
            $unsafeWorkingAncestor = Get-UnsafeInstallationAncestor $workingAncestorPaths
            if ($null -ne $unsafeWorkingAncestor -and
                $unsafeWorkingAncestor.ExitCode -eq 13) {
                Write-InstallerOutput $unsafeWorkingAncestor.Path
                Exit-Installer 32
            }
        }
        if ($null -ne $unsafeWorkingAncestor) {
            Write-InstallerOutput $unsafeWorkingAncestor.Path
            if ($unsafeWorkingAncestor.ExitCode -eq 13) {
                Exit-Installer 17
            }
            Exit-Installer 27
        }
    } catch {
        Write-InstallerOutput $_.Exception.Message
        Exit-Installer 27
    }

    if (-not [string]::IsNullOrWhiteSpace($ApplicationDataDirectory)) {
        $ApplicationDataDirectory = [System.IO.Path]::GetFullPath($ApplicationDataDirectory)
        if ((Test-PathOverlap $InstallationDirectory $ApplicationDataDirectory) -or
            (Test-PathOverlap $workingDirectory $ApplicationDataDirectory)) {
            Write-InstallerOutput $ApplicationDataDirectory
            Exit-Installer 24
        }
        try {
            $applicationDataVolume = Resolve-FixedNTFSVolume $ApplicationDataDirectory
            $applicationDataAncestorPaths = @(
                Get-InstallationAncestorPaths $ApplicationDataDirectory $applicationDataVolume
            )
            $unsafeApplicationDataAncestor = Get-UnsafeInstallationAncestor `
                $applicationDataAncestorPaths
            if ($AllowUnsafeInstallationDirectory -and
                $null -ne $unsafeApplicationDataAncestor -and
                $unsafeApplicationDataAncestor.ExitCode -in @(12, 13)) {
                $unsafeApplicationDataAncestor = $null
            } elseif ($RepairPathAncestors -and
                $null -ne $unsafeApplicationDataAncestor -and
                $unsafeApplicationDataAncestor.ExitCode -eq 13) {
                Repair-PathAncestorPermissions $applicationDataAncestorPaths
                $unsafeApplicationDataAncestor = Get-UnsafeInstallationAncestor `
                    $applicationDataAncestorPaths
                if ($null -ne $unsafeApplicationDataAncestor -and
                    $unsafeApplicationDataAncestor.ExitCode -eq 13) {
                    Write-InstallerOutput $unsafeApplicationDataAncestor.Path
                    Exit-Installer 32
                }
            }
            if ($null -ne $unsafeApplicationDataAncestor) {
                Write-InstallerOutput $unsafeApplicationDataAncestor.Path
                if ($unsafeApplicationDataAncestor.ExitCode -eq 13) {
                    Exit-Installer 18
                }
                Exit-Installer 28
            }
            if (Test-Path -LiteralPath $ApplicationDataDirectory) {
                $applicationDataItem = Get-Item -LiteralPath $ApplicationDataDirectory -Force
                if (-not $applicationDataItem.PSIsContainer -or
                    ($applicationDataItem.Attributes -band $reparsePoint)) {
                    throw "The application data directory is invalid."
                }
                if ([Box.Installer.DirectoryAccessControl]::ContainsReparsePoint($ApplicationDataDirectory)) {
                    throw "The application data directory contains a reparse point."
                }
            }
        } catch {
            Write-InstallerOutput $_.Exception.Message
            Exit-Installer 28
        }
    }

    if ($ResetWorkingDirectory) {
        Remove-WorkingDirectoryTree $workingDirectory
        if (Test-Path -LiteralPath $workingDirectory) {
            Exit-Installer 31
        }
        Exit-Installer 0
    }
    if ($DeleteDataDirectories) {
        $applicationPath = $ApplicationDataDirectory
        if (-not [string]::IsNullOrWhiteSpace($applicationPath)) {
            if (Test-Path -LiteralPath $applicationPath) {
                $directoryID = [Box.Installer.DirectoryAccessControl]::ReadDirectoryMarker($applicationPath)
                if ([string]::IsNullOrWhiteSpace($InstallationID) -or $directoryID -ne $InstallationID) {
                    Write-InstallerOutput "The application data directory does not belong to this installation."
                    Exit-Installer 26
                }
            }
        } elseif (-not [string]::IsNullOrWhiteSpace($UserSid)) {
            $applicationPath = Get-UserApplicationDataPath $UserSid
            if ((Test-PathOverlap $InstallationDirectory $applicationPath) -or
                (Test-PathOverlap $workingDirectory $applicationPath)) {
                Write-InstallerOutput $applicationPath
                Exit-Installer 24
            }
        }
        Remove-WorkingDirectoryTree $workingDirectory
        if (Test-Path -LiteralPath $workingDirectory) {
            Exit-Installer 31
        }
        if (-not [string]::IsNullOrWhiteSpace($applicationPath)) {
            Remove-WorkingDirectoryTree $applicationPath
            if (Test-Path -LiteralPath $applicationPath) {
                Exit-Installer 26
            }
        }
        Exit-Installer 0
    }
    if (-not (Test-Path -LiteralPath $workingDirectory)) {
        Exit-Installer 0
    }

    $workingItem = Get-Item -LiteralPath $workingDirectory -Force
    if (-not $workingItem.PSIsContainer -or ($workingItem.Attributes -band $reparsePoint)) {
        Exit-Installer 20
    }
    if ([Box.Installer.DirectoryAccessControl]::ContainsReparsePoint($workingDirectory)) {
        Exit-Installer 20
    }

    $expectedIdentities = @{
        "S-1-5-18" = $false
        "S-1-5-32-544" = $false
    }
    $accessControl = Get-Acl -LiteralPath $workingDirectory
    $owner = $accessControl.GetOwner([System.Security.Principal.SecurityIdentifier]).Value
    if ($owner -ne "S-1-5-18") {
        Exit-Installer 21
    }
    if (-not $accessControl.AreAccessRulesProtected) {
        Exit-Installer 22
    }

    $rules = @($accessControl.GetAccessRules(
        $true,
        $false,
        [System.Security.Principal.SecurityIdentifier]
    ))
    if ($rules.Count -eq 3 -or $rules.Count -eq 4) {
        $expectedIdentities[(Get-ServiceSid "sing-box-daemon")] = $false
    }
    if ($rules.Count -eq 4) {
        $legacyUser = $UserSid
        if ([string]::IsNullOrWhiteSpace($legacyUser) -and
            -not [string]::IsNullOrWhiteSpace($ApplicationDataDirectory) -and
            -not [string]::IsNullOrWhiteSpace($InstallationID) -and
            [System.IO.Directory]::Exists($ApplicationDataDirectory) -and
            [Box.Installer.DirectoryAccessControl]::ReadDirectoryMarker($ApplicationDataDirectory) -eq $InstallationID) {
            $appAcl = Get-Acl -LiteralPath $ApplicationDataDirectory
            if ($appAcl.AreAccessRulesProtected) {
                $legacyUser = $appAcl.GetOwner([System.Security.Principal.SecurityIdentifier]).Value
            }
        }
        if ([string]::IsNullOrWhiteSpace($legacyUser) -or
            -not [System.Security.Principal.SecurityIdentifier]::new($legacyUser).IsAccountSid()) {
            Exit-Installer 22
        }
        $expectedIdentities[$legacyUser] = $false
    }
    if ($rules.Count -ne $expectedIdentities.Count) {
        Exit-Installer 22
    }
    foreach ($rule in $rules) {
        if ($rule.AccessControlType -ne [System.Security.AccessControl.AccessControlType]::Allow) {
            Exit-Installer 22
        }
        $identity = $rule.IdentityReference.Value
        if (-not $expectedIdentities.ContainsKey($identity)) {
            Exit-Installer 22
        }
        if ($expectedIdentities[$identity] -or
            [int]$rule.FileSystemRights -ne [int][System.Security.AccessControl.FileSystemRights]::FullControl -or
            $rule.InheritanceFlags -ne (
                [System.Security.AccessControl.InheritanceFlags]::ContainerInherit -bor
                [System.Security.AccessControl.InheritanceFlags]::ObjectInherit
            ) -or
            $rule.PropagationFlags -ne [System.Security.AccessControl.PropagationFlags]::None) {
            Exit-Installer 22
        }
        $expectedIdentities[$identity] = $true
    }
    if ($expectedIdentities.Values -contains $false) {
        Exit-Installer 22
    }
    Exit-Installer 0
} catch {
    $message = "$($_.Exception.Message)$([Environment]::NewLine)$($_.ScriptStackTrace)"
    if ([string]::IsNullOrWhiteSpace($ResultOutputPath)) {
        [Console]::Error.WriteLine($message)
    } else {
        Write-InstallerOutput $message
    }
    Exit-Installer 30
}
