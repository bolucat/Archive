param(
    [ValidateSet('x64', 'arm64')]
    [string] $Architecture = [System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture.ToString().ToLowerInvariant(),
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Release',
    [string] $Version
)

$ErrorActionPreference = 'Stop'
$rid = "win-$Architecture"
$output = Join-Path $PSScriptRoot "build/SFW-$rid"
$service = Join-Path $PSScriptRoot "build/Service-$rid"
$package = Join-Path $PSScriptRoot 'build/nuget/SagerNet.Libbox.0.0.0-local.nupkg'
if (!(Test-Path $package) -or !(Test-Path "$PSScriptRoot/build/native/$rid/libcronet.dll")) {
    throw 'Run make libbox to prepare the Windows native libraries.'
}
$cache = Join-Path $PSScriptRoot 'build/packages/sagernet.libbox/0.0.0-local'
if (Test-Path $cache) {
    Remove-Item -LiteralPath $cache -Recurse -Force
}

$properties = @()
if ($Version) {
    $properties += "-p:Version=$Version"
}

dotnet publish "$PSScriptRoot/Service/Service.csproj" -c Release -r $rid -o $service @properties
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet publish "$PSScriptRoot/SFW/SFW.csproj" -c $Configuration -r $rid -o $output -p:RestoreForce=true "-p:PublishAot=$($Configuration -eq 'Release')" @properties
if ($LASTEXITCODE) { exit $LASTEXITCODE }
Copy-Item "$service/SFW.Service.exe" $output -Force
Join-Path $output 'SFW.exe'
