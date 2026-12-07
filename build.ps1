# Builds service + GUI (self-contained, win-x64) and, if Inno Setup 6 is installed, the installer.
# Prerequisite: .NET 10 SDK (https://dotnet.microsoft.com/download/dotnet/10.0)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$out  = Join-Path $root 'dist\app'

# Version comes from Directory.Build.props (single source of truth)
[xml]$props = Get-Content (Join-Path $root 'Directory.Build.props')
$version = ($props.Project.PropertyGroup | Where-Object { $_.Version } | Select-Object -First 1).Version
Write-Host "Building ADPassword-Reminder $version"

if (Test-Path $out) { Remove-Item $out -Recurse -Force }

dotnet publish "$root\src\Service\ADPasswordReminder.Service.csproj" -c Release -r win-x64 --self-contained true -o $out
if ($LASTEXITCODE -ne 0) { throw 'Building the service failed.' }

dotnet publish "$root\src\Gui\ADPasswordReminder.Gui.csproj" -c Release -r win-x64 --self-contained true -o $out
if ($LASTEXITCODE -ne 0) { throw 'Building the GUI failed.' }

$iscc = Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'
if (Test-Path $iscc) {
    & $iscc "/DAppVersion=$version" "$root\installer\setup.iss"
    if ($LASTEXITCODE -ne 0) { throw 'Building the installer failed.' }
    Write-Host "Installer: $root\dist\ADPassword-Reminder-Setup-$version.exe"
} else {
    Write-Host "Inno Setup 6 not found. The programs are in $out ; compile installer\setup.iss manually to get the installer."
}
