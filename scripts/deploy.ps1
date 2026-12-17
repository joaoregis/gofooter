# Build the mod and (re)install it into the game. Close the game first.
#   .\scripts\deploy.ps1            install
#   .\scripts\deploy.ps1 uninstall  restore the original game files
param([ValidateSet('install', 'uninstall')][string]$Action = 'install')
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
if (Get-Process Gofoot -ErrorAction SilentlyContinue) { throw 'Close Gofoot first (the DLL is locked while it runs).' }
if ($Action -eq 'install') {
    dotnet build src/GofootMod -c Release --nologo -v q
    if ($LASTEXITCODE) { throw 'mod build failed' }
}
# Save backups are taken by the mod itself on every launch (Entry.BackupSaves).
dotnet run --project tools/Patcher -c Release -- $Action
if ($LASTEXITCODE) { throw "patcher $Action failed" }
