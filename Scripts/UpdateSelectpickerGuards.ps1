# Batch update selectpicker guard patterns across report views
$ErrorActionPreference = 'Stop'

$dirs = @(
    "c:\work\udb\slnOpenInfo\Views\Report\Student",
    "c:\work\udb\slnOpenInfo\Views\Report\Teacher",
    "c:\work\udb\slnOpenInfo\Views\Report\Research",
    "c:\work\udb\slnOpenInfo\Views\Report\School"
)

Write-Host "Starting guard pattern update..." -ForegroundColor Cyan

foreach ($d in $dirs) {
    if (-not (Test-Path $d)) { Write-Host "Skip missing dir: $d" -ForegroundColor Yellow; continue }
    Get-ChildItem -Path $d -Filter *.cshtml -Recurse | ForEach-Object {
        $path = $_.FullName
        $content = Get-Content -Path $path -Raw
        $updated = $content -replace 'if\s*\(\s*\$\.\s*fn\s*\.selectpicker\s*\)', 'if ($.fn && $.fn.selectpicker)'
        if ($updated -ne $content) {
            Set-Content -Path $path -Value $updated
            Write-Host "Updated: $path" -ForegroundColor Green
        }
    }
}

Write-Host "Guard pattern update complete." -ForegroundColor Cyan
