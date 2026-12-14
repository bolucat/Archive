param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("Prepare", "Commit", "Rollback", "Recover")]
    [string]$Operation,

    [Parameter(Mandatory = $true)][string]$StatePath,
    [string]$PreviousApplicationDataDirectory,
    [string]$ApplicationDataDirectory,
    [string]$PreviousDaemonDataDirectory,
    [string]$DaemonDataDirectory,
    [string]$PreviousInstallationID,
    [string]$InstallationID,
    [string]$UserSid,
    [switch]$MigrateLegacyApplicationData
)

$ErrorActionPreference = "Stop"
$reparsePoint = [System.IO.FileAttributes]::ReparsePoint

function Initialize-TransitionStateStorage() {
    $commonApplicationData = [Environment]::GetFolderPath(
        [Environment+SpecialFolder]::CommonApplicationData
    )
    $expectedPath = Join-Path `
        (Join-Path $commonApplicationData "sing-box-installer") `
        "data-transition.json"
    if (-not [System.IO.Path]::GetFullPath($StatePath).Equals(
            [System.IO.Path]::GetFullPath($expectedPath),
            [System.StringComparison]::OrdinalIgnoreCase
        )) {
        throw "The data migration state path is invalid."
    }
    $stateDirectory = Split-Path -Parent $expectedPath
    if (Test-Path -LiteralPath $stateDirectory) {
        $stateDirectoryItem = Get-Item -LiteralPath $stateDirectory -Force
        if (-not $stateDirectoryItem.PSIsContainer -or
            ($stateDirectoryItem.Attributes -band $reparsePoint)) {
            throw "The data migration state directory is invalid."
        }
    } else {
        [void][System.IO.Directory]::CreateDirectory($stateDirectory)
    }

    $system = [System.Security.Principal.SecurityIdentifier]::new("S-1-5-18")
    $administrators = [System.Security.Principal.SecurityIdentifier]::new("S-1-5-32-544")
    & "$env:SystemRoot\System32\icacls.exe" `
        $stateDirectory `
        /setowner `
        "*S-1-5-32-544" `
        /Q | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "Could not secure the data migration state directory: $LASTEXITCODE"
    }
    $security = [System.Security.AccessControl.DirectorySecurity]::new()
    $security.SetOwner($administrators)
    $security.SetAccessRuleProtection($true, $false)
    $inheritance = [System.Security.AccessControl.InheritanceFlags]::ContainerInherit -bor
        [System.Security.AccessControl.InheritanceFlags]::ObjectInherit
    foreach ($identity in @($system, $administrators)) {
        $rule = [System.Security.AccessControl.FileSystemAccessRule]::new(
            $identity,
            [System.Security.AccessControl.FileSystemRights]::FullControl,
            $inheritance,
            [System.Security.AccessControl.PropagationFlags]::None,
            [System.Security.AccessControl.AccessControlType]::Allow
        )
        [void]$security.AddAccessRule($rule)
    }
    Set-Acl -LiteralPath $stateDirectory -AclObject $security

    if ([System.IO.File]::Exists($StatePath)) {
        $stateItem = Get-Item -LiteralPath $StatePath -Force
        if ($stateItem.Attributes -band $reparsePoint) {
            throw "The data migration state file is invalid."
        }
        $stateSecurity = Get-Acl -LiteralPath $StatePath
        $trustedIdentities = @(
            "S-1-5-18",
            "S-1-5-32-544",
            [System.Security.Principal.WindowsIdentity]::GetCurrent().User.Value
        )
        $owner = $stateSecurity.GetOwner(
            [System.Security.Principal.SecurityIdentifier]
        ).Value
        if ($owner -notin $trustedIdentities) {
            throw "The data migration state file has an untrusted owner."
        }
        foreach ($rule in $stateSecurity.GetAccessRules(
                $true,
                $true,
                [System.Security.Principal.SecurityIdentifier]
            )) {
            if ($rule.IdentityReference.Value -notin $trustedIdentities) {
                throw "The data migration state file has unsafe permissions."
            }
        }
    }
}

function Test-SamePath([string]$FirstPath, [string]$SecondPath) {
    if ([string]::IsNullOrWhiteSpace($FirstPath) -or
        [string]::IsNullOrWhiteSpace($SecondPath)) {
        return [string]::IsNullOrWhiteSpace($FirstPath) -and
            [string]::IsNullOrWhiteSpace($SecondPath)
    }
    $first = [System.IO.Path]::GetFullPath($FirstPath).TrimEnd("\")
    $second = [System.IO.Path]::GetFullPath($SecondPath).TrimEnd("\")
    return $first.Equals($second, [System.StringComparison]::OrdinalIgnoreCase)
}

function Assert-NormalDirectoryTree([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) {
        return
    }
    $root = Get-Item -LiteralPath $Path -Force
    if (-not $root.PSIsContainer -or ($root.Attributes -band $reparsePoint)) {
        throw "The data path is not a normal directory: $Path"
    }
    if ([Box.Installer.DirectoryAccessControl]::ContainsReparsePoint($root.FullName)) {
        throw "The data directory contains a reparse point: $Path"
    }
}

function Test-DirectoryEmpty([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) {
        return $true
    }
    $entry = Get-ChildItem -LiteralPath $Path -Force | Select-Object -First 1
    return $null -eq $entry
}

function Get-DirectoryMove([string]$SourcePath, [string]$TargetPath) {
    if (Test-PathOverlap $SourcePath $TargetPath) {
        throw "The old and new data directories overlap."
    }
    Assert-NormalDirectoryTree $SourcePath
    Assert-NormalDirectoryTree $TargetPath
    if (-not (Test-DirectoryEmpty $TargetPath)) {
        throw "The migration target is not empty: $TargetPath"
    }
    $sourceVolume = [Box.Installer.InstallationVolume]::ResolveVolumePath($SourcePath)
    $targetVolume = [Box.Installer.InstallationVolume]::ResolveVolumePath((Get-ExistingPath $TargetPath))
    if ($sourceVolume -ne $targetVolume) {
        return $null
    }
    $entries = @(
        foreach ($entry in [System.IO.Directory]::EnumerateFileSystemEntries($SourcePath)) {
            [System.IO.Path]::GetFileName($entry)
        }
    )
    return [PSCustomObject]@{ Entries = $entries }
}

function Move-DirectoryEntries([string]$SourcePath, [string]$TargetPath, [object]$Move, [switch]$Rollback) {
    foreach ($name in $Move.Entries) {
        $from = [System.IO.Path]::Combine($SourcePath, $name)
        $to = [System.IO.Path]::Combine($TargetPath, $name)
        if ([System.IO.Directory]::Exists($from)) {
            [System.IO.Directory]::Move($from, $to)
        } elseif ([System.IO.File]::Exists($from)) {
            [System.IO.File]::Move($from, $to)
        } elseif (-not $Rollback -or -not (Test-Path -LiteralPath $to)) {
            throw "A migration entry is missing: $from"
        }
    }
}

function Invoke-DirectoryTransfer([string]$SourcePath, [string]$TargetPath, [string]$TargetUserID, [object]$Move) {
    $source = [System.IO.DirectoryInfo]::new($SourcePath)
    $target = [System.IO.Path]::GetFullPath($TargetPath)
    [void][System.IO.Directory]::CreateDirectory($target)
    [Box.Installer.DirectoryAccessControl]::SetDataDirectoryAccessControl($target, $TargetUserID)
    if ($null -ne $Move) {
        Move-DirectoryEntries $source.FullName $target $Move
        return
    }
    $prefixLength = $source.FullName.TrimEnd("\").Length + 1
    foreach ($entry in $source.EnumerateFileSystemInfos("*", [System.IO.SearchOption]::AllDirectories)) {
        $destination = [System.IO.Path]::Combine($target, $entry.FullName.Substring($prefixLength))
        if ($entry.Attributes -band $reparsePoint) {
            throw "The data directory contains a reparse point: $($entry.FullName)"
        }
        if ($entry -is [System.IO.DirectoryInfo]) {
            [void][System.IO.Directory]::CreateDirectory($destination)
        } elseif ($entry.CopyTo($destination).Length -ne $entry.Length) {
            throw "A migrated file has a different size: $destination"
        }
    }
}

function Complete-DirectoryTransfer([string]$SourcePath, [object]$Move) {
    if (-not (Test-Path -LiteralPath $SourcePath)) {
        return
    }
    Assert-NormalDirectoryTree $SourcePath
    [System.IO.Directory]::Delete($SourcePath, $null -eq $Move)
}

function Undo-DirectoryTransfer([string]$SourcePath, [string]$TargetPath, [object]$Move) {
    if (-not (Test-Path -LiteralPath $TargetPath)) {
        return
    }
    Assert-NormalDirectoryTree $TargetPath
    if ($null -ne $Move) {
        Assert-NormalDirectoryTree $SourcePath
        Move-DirectoryEntries $TargetPath $SourcePath $Move -Rollback
    }
    [System.IO.Directory]::Delete($TargetPath, $true)
}

function Get-WindowsProfiles() {
    $profiles = @{}
    if (-not [string]::IsNullOrWhiteSpace($UserSid)) {
        $dataPath = Get-UserApplicationDataPath $UserSid
        $profiles[$UserSid] = [PSCustomObject]@{
            UserID = $UserSid
            DataPath = $dataPath
            LegacyDataPath = Join-Path (Split-Path -Parent $dataPath) "sing-box-for-desktop"
        }
        return $profiles
    }
    $profileListPath = "Registry::HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList"
    foreach ($profileKey in Get-ChildItem -LiteralPath $profileListPath) {
        $profileImagePath = (Get-ItemProperty -LiteralPath $profileKey.PSPath).ProfileImagePath
        if ([string]::IsNullOrWhiteSpace($profileImagePath)) {
            continue
        }
        $profilePath = [Environment]::ExpandEnvironmentVariables($profileImagePath)
        $profiles[$profileKey.PSChildName] = [PSCustomObject]@{
            UserID = $profileKey.PSChildName
            DataPath = Join-Path $profilePath "AppData\Roaming\sing-box"
            LegacyDataPath = Join-Path $profilePath "AppData\Roaming\sing-box-for-desktop"
        }
    }
    return $profiles
}

function Get-ActiveWindowsProfile([hashtable]$Profiles) {
    if (-not [string]::IsNullOrWhiteSpace($UserSid)) {
        return $Profiles[$UserSid]
    }
    $computerSystem = Get-CimInstance -ClassName Win32_ComputerSystem
    if ([string]::IsNullOrWhiteSpace($computerSystem.UserName)) {
        return $null
    }
    try {
        $account = [System.Security.Principal.NTAccount]::new($computerSystem.UserName)
        $userID = $account.Translate(
            [System.Security.Principal.SecurityIdentifier]
        ).Value
    } catch {
        return $null
    }
    if (-not $Profiles.ContainsKey($userID)) {
        return $null
    }
    return $Profiles[$userID]
}

function Assert-ApplicationDataDirectory([string]$Path, [string]$ExpectedID) {
    $directory = [System.IO.Path]::GetFullPath($Path).TrimEnd("\")
    if ([string]::IsNullOrWhiteSpace($ExpectedID) -or
        [Box.Installer.DirectoryAccessControl]::ReadDirectoryMarker($directory) -ne $ExpectedID) {
        throw "The application data directory does not belong to this installation: $Path"
    }
}

function Resolve-DefaultApplicationDataProfile(
    [hashtable]$Profiles,
    [string]$SourcePath
) {
    if (-not [string]::IsNullOrWhiteSpace($SourcePath)) {
        $owner = (Get-Acl -LiteralPath $SourcePath).GetOwner(
            [System.Security.Principal.SecurityIdentifier]
        ).Value
        if ($Profiles.ContainsKey($owner)) {
            return $Profiles[$owner]
        }
    }
    $activeProfile = Get-ActiveWindowsProfile $Profiles
    if ($null -ne $activeProfile -and
        (-not [string]::IsNullOrWhiteSpace($SourcePath) -or
            (Test-Path -LiteralPath $activeProfile.DataPath))) {
        return $activeProfile
    }
    $profilesWithData = @($Profiles.Values | Where-Object {
        Test-Path -LiteralPath $_.DataPath
    })
    if ($profilesWithData.Count -eq 1) {
        return $profilesWithData[0]
    }
    if ($profilesWithData.Count -eq 0) {
        return $null
    }
    throw "The Windows profile for the application data directory is unavailable."
}

function Resolve-LegacyApplicationDataProfile([hashtable]$Profiles) {
    $activeProfile = Get-ActiveWindowsProfile $Profiles
    if ($null -ne $activeProfile) {
        if ((Test-Path -LiteralPath $activeProfile.DataPath) -or
            -not (Test-Path -LiteralPath $activeProfile.LegacyDataPath)) {
            return $null
        }
        return $activeProfile
    }
    $profilesWithLegacyData = @($Profiles.Values | Where-Object {
        -not (Test-Path -LiteralPath $_.DataPath) -and
            (Test-Path -LiteralPath $_.LegacyDataPath)
    })
    if ($profilesWithLegacyData.Count -eq 1) {
        return $profilesWithLegacyData[0]
    }
    if ($profilesWithLegacyData.Count -eq 0) {
        return $null
    }
    throw "The Windows profile for the legacy application data directory is unavailable."
}

function Get-ApplicationDataCopy(
    [string]$PreviousDirectory,
    [string]$NewDirectory,
    [string]$PreviousID,
    [bool]$MigrateLegacyData
) {
    $profiles = Get-WindowsProfiles
    $profile = $null
    if ($MigrateLegacyData) {
        $profile = Resolve-LegacyApplicationDataProfile $profiles
        if ($null -ne $profile) {
            $source = $profile.LegacyDataPath
        } elseif (-not [string]::IsNullOrWhiteSpace($NewDirectory)) {
            $profile = Resolve-DefaultApplicationDataProfile $profiles ""
            if ($null -eq $profile) {
                return $null
            }
            $source = $profile.DataPath
        } else {
            return $null
        }
    } elseif ([string]::IsNullOrWhiteSpace($PreviousDirectory)) {
        $profile = Resolve-DefaultApplicationDataProfile $profiles ""
        if ($null -eq $profile) {
            return $null
        }
        $source = $profile.DataPath
        if (-not (Test-Path -LiteralPath $source)) {
            return $null
        }
    } else {
        Assert-ApplicationDataDirectory $PreviousDirectory $PreviousID
        $source = $PreviousDirectory
    }
    if ([string]::IsNullOrWhiteSpace($NewDirectory)) {
        if ($null -eq $profile) {
            $profile = Resolve-DefaultApplicationDataProfile $profiles $source
        }
        if ($null -eq $profile) {
            throw "The Windows profile for the application data directory is unavailable."
        }
        $target = $profile.DataPath
    } else {
        $target = $NewDirectory
        if ($null -eq $profile) {
            $profile = Resolve-DefaultApplicationDataProfile $profiles $source
        }
    }
    $targetUserID = $profile.UserID
    if ([string]::IsNullOrWhiteSpace($targetUserID)) {
        $targetUserID = [System.Security.Principal.WindowsIdentity]::GetCurrent().User.Value
    }
    return [PSCustomObject]@{
        Source = $source
        Target = $target
        TargetUserID = $targetUserID
        Move = $null
    }
}

function Write-TransitionState([object]$State) {
    $temporaryPath = "$StatePath.new"
    $backupPath = "$StatePath.old"
    [System.IO.File]::WriteAllText(
        $temporaryPath,
        ($State | ConvertTo-Json -Depth 8),
        [System.Text.UTF8Encoding]::new($false)
    )
    if ([System.IO.File]::Exists($StatePath)) {
        [System.IO.File]::Delete($backupPath)
        [System.IO.File]::Replace($temporaryPath, $StatePath, $backupPath)
        [System.IO.File]::Delete($backupPath)
    } else {
        [System.IO.File]::Move($temporaryPath, $StatePath)
    }
}

function Read-TransitionState() {
    if (-not [System.IO.File]::Exists($StatePath)) {
        return $null
    }
    return Get-Content -LiteralPath $StatePath -Raw -Encoding UTF8 | ConvertFrom-Json
}

function Remove-TransitionState() {
    Remove-Item -LiteralPath $StatePath -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath "$StatePath.new" -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath "$StatePath.old" -Force -ErrorAction SilentlyContinue
    $stateDirectory = Split-Path -Parent $StatePath
    if (Test-DirectoryEmpty $stateDirectory) {
        [System.IO.Directory]::Delete($stateDirectory)
    }
}

function Complete-Transition([object]$State) {
    if ($State.Phase -ne "Committed") {
        $State.Phase = "Committed"
        Write-TransitionState $State
    }
    if ($State.ApplicationChanged) {
        foreach ($copy in @($State.ApplicationCopies)) {
            if (-not (Test-Path -LiteralPath $copy.Source)) {
                continue
            }
            if (-not [string]::IsNullOrWhiteSpace($State.PreviousApplicationDataDirectory)) {
                Assert-ApplicationDataDirectory `
                    $copy.Source `
                    $State.PreviousInstallationID
            }
            Complete-DirectoryTransfer $copy.Source $copy.Move
        }
    }
    if ($State.DaemonChanged) {
        Complete-DirectoryTransfer $State.PreviousDaemonDataDirectory $State.DaemonMove
    }
    Remove-TransitionState
}

function Undo-Transition([object]$State) {
    if ($State.Phase -eq "Committed") {
        throw "A committed data migration cannot be rolled back."
    }
    if ($State.ApplicationChanged) {
        foreach ($copy in @($State.ApplicationCopies)) {
            if (-not (Test-Path -LiteralPath $copy.Target)) {
                continue
            }
            if (-not [string]::IsNullOrWhiteSpace($State.ApplicationDataDirectory)) {
                Assert-ApplicationDataDirectory `
                    $copy.Target `
                    $State.InstallationID
            }
            Undo-DirectoryTransfer $copy.Source $copy.Target $copy.Move
        }
    }
    if ($State.DaemonChanged) {
        Undo-DirectoryTransfer $State.PreviousDaemonDataDirectory $State.DaemonDataDirectory $State.DaemonMove
    }
    Remove-TransitionState
}

function Test-InstalledTransition([object]$State) {
    if ($State.Phase -ne "Prepared") {
        return $false
    }
    $machine = [Microsoft.Win32.RegistryKey]::OpenBaseKey(
        [Microsoft.Win32.RegistryHive]::LocalMachine,
        [Microsoft.Win32.RegistryView]::Registry64
    )
    try {
        $layout = $machine.OpenSubKey("SOFTWARE\SagerNet\sing-box")
        if ($null -eq $layout) {
            return $false
        }
        try {
            return $layout.GetValue("LayoutVersion") -eq 2 -and
                $layout.GetValue("InstallationID") -eq $State.InstallationID -and
                (Test-SamePath ($layout.GetValue("ApplicationDataDirectory", "")) $State.ApplicationDataDirectory) -and
                (Test-SamePath ($layout.GetValue("DaemonDataDirectory", "")) $State.DaemonDataDirectory)
        } finally {
            $layout.Dispose()
        }
    } finally {
        $machine.Dispose()
    }
}

try {
    . (Join-Path $PSScriptRoot "installer-preflight.ps1") -InstallationDirectory $PSScriptRoot `
        -ApplicationDataDirectory $ApplicationDataDirectory -InstallationID $InstallationID -UserSid $UserSid
    Initialize-TransitionStateStorage
    if ($Operation -eq "Recover") {
        $state = Read-TransitionState
        if ($null -eq $state) {
            exit 0
        }
        if ($state.Phase -eq "Committed" -or (Test-InstalledTransition $state)) {
            Complete-Transition $state
        } else {
            Undo-Transition $state
        }
        exit 0
    }
    if ($Operation -eq "Commit") {
        $state = Read-TransitionState
        if ($null -ne $state) {
            Complete-Transition $state
        }
        exit 0
    }
    if ($Operation -eq "Rollback") {
        $state = Read-TransitionState
        if ($null -ne $state) {
            Undo-Transition $state
        }
        exit 0
    }

    if ([System.IO.File]::Exists($StatePath)) {
        throw "An unfinished data migration already exists."
    }
    $applicationChanged = (
        $MigrateLegacyApplicationData -or
        -not (Test-SamePath `
            $PreviousApplicationDataDirectory `
            $ApplicationDataDirectory)
    )
    $daemonChanged = -not [string]::IsNullOrWhiteSpace($PreviousDaemonDataDirectory) -and
        (Test-Path -LiteralPath $PreviousDaemonDataDirectory) -and
        -not (Test-SamePath $PreviousDaemonDataDirectory $DaemonDataDirectory)
    $copies = @()
    if ($applicationChanged) {
        $copy = Get-ApplicationDataCopy `
            $PreviousApplicationDataDirectory `
            $ApplicationDataDirectory `
            $PreviousInstallationID `
            $MigrateLegacyApplicationData
        if ($null -ne $copy -and -not (Test-SamePath $copy.Source $copy.Target)) {
            $copy.Move = Get-DirectoryMove $copy.Source $copy.Target
            if (-not [string]::IsNullOrWhiteSpace($ApplicationDataDirectory)) {
                Assert-ApplicationDataDirectory $copy.Target $InstallationID
            }
            foreach ($directory in @($PreviousDaemonDataDirectory, $DaemonDataDirectory)) {
                if (-not [string]::IsNullOrWhiteSpace($directory) -and
                    ((Test-PathOverlap $copy.Source $directory) -or (Test-PathOverlap $copy.Target $directory))) {
                    throw "The application and daemon data directories overlap."
                }
            }
            $copies = @($copy)
        }
    }
    $daemonMove = $null
    if ($daemonChanged) {
        $daemonMove = Get-DirectoryMove $PreviousDaemonDataDirectory $DaemonDataDirectory
    }

    $state = [PSCustomObject]@{
        Phase = "Preparing"
        PreviousApplicationDataDirectory = $PreviousApplicationDataDirectory
        ApplicationDataDirectory = $ApplicationDataDirectory
        PreviousDaemonDataDirectory = $PreviousDaemonDataDirectory
        DaemonDataDirectory = $DaemonDataDirectory
        PreviousInstallationID = $PreviousInstallationID
        InstallationID = $InstallationID
        ApplicationChanged = $applicationChanged
        DaemonChanged = $daemonChanged
        DaemonMove = $daemonMove
        ApplicationCopies = $copies
    }
    Write-TransitionState $state
    foreach ($copy in $copies) {
        Invoke-DirectoryTransfer $copy.Source $copy.Target $copy.TargetUserID $copy.Move
    }
    if ($daemonChanged) {
        Invoke-DirectoryTransfer $PreviousDaemonDataDirectory $DaemonDataDirectory "" $daemonMove
        Assert-NormalDirectoryTree $DaemonDataDirectory
        & "$env:SystemRoot\System32\icacls.exe" $DaemonDataDirectory /setowner "*S-1-5-18" /T /L /Q | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw "Could not set the service data owner: $LASTEXITCODE"
        }
    }
    $state.Phase = "Prepared"
    Write-TransitionState $state
    exit 0
} catch {
    [Console]::Error.WriteLine(
        "$($_.Exception.Message)$([Environment]::NewLine)$($_.ScriptStackTrace)"
    )
    exit 40
}
