# Incremental i18n applier for BetterTrumpet zh-CN.
# Usage: put _i18n_missing.json (name/value pairs, English) and
# _i18n_translated.json (name -> Chinese) beside this script, then run:
#   powershell -NoProfile -ExecutionPolicy Bypass -File _apply_translations.ps1
# It appends any missing keys into Resources.zh-CN.resx (keeps a .bak).
$ErrorActionPreference = 'Stop'
$toolsDir = $PSScriptRoot
$root = Split-Path $toolsDir -Parent
$resx = Join-Path $root 'EarTrumpet\Properties\Resources.zh-CN.resx'
$base = Join-Path $root 'EarTrumpet\Properties\Resources.resx'

$missing = Get-Content (Join-Path $toolsDir '_i18n_missing.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$trans   = Get-Content (Join-Path $toolsDir '_i18n_translated.json') -Raw -Encoding UTF8 | ConvertFrom-Json

$tmap = @{}
foreach ($p in $trans.PSObject.Properties) { $tmap[$p.Name] = $p.Value }

$bytes = [System.IO.File]::ReadAllBytes($resx)
$hasCRLF = $false
for ($i = 0; $i -lt [Math]::Min($bytes.Length - 1, 4000); $i++) {
    if ($bytes[$i] -eq 13 -and $bytes[$i+1] -eq 10) { $hasCRLF = $true; break }
}
$nl = if ($hasCRLF) { "`r`n" } else { "`n" }

$errors = @(); $phBad = @()
foreach ($m in $missing) {
    $name = $m.name
    if (-not $tmap.ContainsKey($name)) { $errors += $name; continue }
    $en = [string]$m.value; $zh = [string]$tmap[$name]
    $pe = ([regex]::Matches($en, '\{\d+\}') | ForEach-Object { $_.Value } | Sort-Object) -join ','
    $pz = ([regex]::Matches($zh, '\{\d+\}') | ForEach-Object { $_.Value } | Sort-Object) -join ','
    if ($pe -ne $pz) { $phBad += "$name  EN[$pe] ZH[$pz]" }
}
Write-Output "items=$($missing.Count) map=$($tmap.Count) missing-translation=$($errors.Count) ph-mismatch=$($phBad.Count)"
$errors | ForEach-Object { Write-Output "  MISSING $_" }
$phBad  | ForEach-Object { Write-Output "  PH $_" }
if ($errors.Count -gt 0) { throw 'missing translations' }

$sb = New-Object System.Text.StringBuilder
foreach ($m in $missing) {
    $name = $m.name
    $val = ([string]$tmap[$name]).Replace("`r`n", "`n").Replace("`n", $nl)
    $val = [System.Security.SecurityElement]::Escape($val)
    [void]$sb.Append("  <data name=""$name"" xml:space=""preserve"">$nl")
    [void]$sb.Append("    <value>$val</value>$nl")
    [void]$sb.Append("  </data>$nl")
}

$text = Get-Content $resx -Raw -Encoding UTF8
Copy-Item $resx "$resx.bak" -Force
$closeTag = '</' + 'root>'
$idx = $text.LastIndexOf($closeTag)
if ($idx -lt 0) { throw 'root close tag not found' }
$new = $text.Substring(0, $idx) + $sb.ToString() + $text.Substring($idx)
[System.IO.File]::WriteAllText($resx, $new, (New-Object System.Text.UTF8Encoding($true)))
Write-Output "written $($missing.Count) entries"
