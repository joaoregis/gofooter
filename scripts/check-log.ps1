# PASS/FAIL check for the mod. Exit 1 on any failure.
# Static (always): every src/GofootMod/Patches/*.cs is gated by Settings.On( and never touches
#   Online*/Net* code; a patch without IsHumanTeam is only a warning (some targets are human-only).
# Runtime (latest run in gofootmod.log, after launching through Steam): mod loaded, menu built,
#   no ERROR, and every [HarmonyPatch(typeof(X), "Y")] / nameof(X.Y) target in src/ was patched.
param([string]$GameData = 'E:\SteamLibrary\steamapps\common\Gofoot\data_BrasfootRevival_windows_x86_64')
$root = Split-Path $PSScriptRoot
$fail = 0
function Fail($msg) { Write-Host "FAIL: $msg"; $script:fail++ }

foreach ($f in Get-ChildItem "$root\src\GofootMod\Patches" -Filter *.cs -ErrorAction SilentlyContinue) {
    $t = Get-Content $f.FullName -Raw
    if ($t -notmatch 'Settings\.On\(') { Fail "$($f.Name): no Settings.On( gate" }
    if ($t -match '\b(Online|Net[A-Z])\w*') { Fail "$($f.Name): references online/network code ($($Matches[0]))" }
    if ($t -notmatch 'IsHumanTeam|Human\.(Team|Coach|OwnsPlayer)') { Write-Host "warn: $($f.Name): no human-team filter, confirm the target only runs for the human team" }
}

$log = Join-Path $GameData 'gofootmod.log'
$lines = if (Test-Path $log) { @(Get-Content $log) } else { @() }
$start = ($lines | Select-String -Pattern '\] init ' | Select-Object -Last 1).LineNumber
if (-not $start) {
    Fail 'no init line in gofootmod.log (mod did not load)'
} else {
    $run = $lines[($start - 1)..($lines.Count - 1)]
    $patched = @($run | ForEach-Object { if ($_ -match '\] patched (\S+)$') { $Matches[1] } })
    $expected = @(Get-ChildItem "$root\src" -Recurse -Filter *.cs |
        Select-String -Pattern 'HarmonyPatch\(typeof\(([\w.]+)\),\s*(?:nameof\([\w.]+\.(\w+)\)|"(\w+)")' |
        ForEach-Object { $g = $_.Matches[0].Groups; "$($g[1].Value.Split('.')[-1]).$($g[2].Value)$($g[3].Value)" } |
        Sort-Object -Unique)
    $run | Where-Object { $_ -match '\] ERROR ' } | ForEach-Object { Fail $_ }
    $expected | Where-Object { $_ -notin $patched } | ForEach-Object { Fail "not patched: $_" }
    if (-not ($run -match '\] menu ready')) { Fail 'menu was not built' }
    Write-Host "patched: $($patched -join ', ')"
    $manual = @(Get-ChildItem "$root\src" -Recurse -Filter *.cs | Select-String -Pattern 'MethodBase TargetMethod\(').Count
    if ($manual) { Write-Host "note: $manual patch(es) use TargetMethod(); check those names in the list above" }
}

if ($fail) { Write-Host "FAIL: $fail problem(s)"; exit 1 }
Write-Host "PASS: $($expected.Count) declared target(s) patched, no errors"
