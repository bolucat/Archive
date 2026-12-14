$ErrorActionPreference = 'Stop'
$signing = (Get-Content -LiteralPath "$PSScriptRoot/signing.local.json" -Raw -Encoding UTF8 | ConvertFrom-Json).windows
if ($signing.certificateFile -isnot [string] -or !$signing.certificateFile -or $signing.certificatePassword -isnot [string]) {
    throw 'Invalid Windows signing settings in signing.local.json.'
}
$certificate = [IO.Path]::Combine($PSScriptRoot, $signing.certificateFile)
$password = @()
if ($signing.certificatePassword) {
    $password = @('/p', $signing.certificatePassword)
}

$programFiles = [Environment]::GetFolderPath('ProgramFilesX86')
$signTool = Get-ChildItem "$programFiles\Windows Kits\10\bin\10.*\x64\signtool.exe" |
    Sort-Object FullName -Descending | Select-Object -First 1
if (!$signTool) {
    throw 'SignTool not found in the Windows SDK.'
}
& $signTool.FullName sign /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 /f $certificate @password @args
exit $LASTEXITCODE
