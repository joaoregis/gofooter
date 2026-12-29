# Build the mod and put it into the game's mods folder (close the game first; Gofoot Mod Loader must be installed).
#   .\scripts\deploy.ps1 [uninstall] [-Game <folder>]
param([ValidateSet('install', 'uninstall')][string]$Action = 'install', [string]$Game = 'E:\SteamLibrary\steamapps\common\Gofoot')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$dest = "$Game\mods\gofooter"
if (Get-Process Gofoot -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$Game\*" }) { throw 'Close Gofoot first (its files are locked while it runs).' }
if ($Action -eq 'uninstall') { if (Test-Path $dest) { Remove-Item $dest -Recurse }; return }
dotnet build "$root\src\GofootMod" -c Release --nologo -v q "-p:GofootDir=$Game"
if ($LASTEXITCODE) { throw 'build failed' }
New-Item -ItemType Directory -Force $dest, "$Game\mods\config" | Out-Null
Copy-Item "$root\src\GofootMod\bin\Release\net8.0\GofootMod.dll", "$root\src\GofootMod\mod.json" $dest
# Settings of the version that had its own loader.
$old = "$Game\data_BrasfootRevival_windows_x86_64\gofootmod.json"
if ((Test-Path $old) -and -not (Test-Path "$Game\mods\config\gofooter.json")) { Copy-Item $old "$Game\mods\config\gofooter.json" }
Write-Host "installed into $dest"
