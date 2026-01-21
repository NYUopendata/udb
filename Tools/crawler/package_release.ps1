# UDB Crawler Tool Package Script
param(
    [string]$TargetPath = "\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具"
)

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "UDB Crawler Tool - Package Script" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Get script directory
$ScriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $ScriptPath

# Read packagePath from Setting.txt
$settingFile = ".\Setting.txt"
if (Test-Path $settingFile) {
    $content = Get-Content $settingFile -Encoding UTF8
    $packageLine = $content | Where-Object { $_ -match '^packagePath:(.+)$' }
    if ($packageLine -and $Matches[1]) {
        $TargetPath = $Matches[1].Trim()
        Write-Host "Target path from Setting.txt: $TargetPath" -ForegroundColor Green
    }
}

Write-Host "[1/5] Cleaning old build files..." -ForegroundColor Yellow
if (Test-Path ".\build") {
    Remove-Item ".\build" -Recurse -Force
    Write-Host "  OK Cleaned build directory" -ForegroundColor Green
}
if (Test-Path ".\dist") {
    Remove-Item ".\dist" -Recurse -Force
    Write-Host "  OK Cleaned dist directory" -ForegroundColor Green
}

Write-Host ""
Write-Host "[2/5] Building with PyInstaller..." -ForegroundColor Yellow
python -m PyInstaller main.spec --clean
if ($LASTEXITCODE -ne 0) {
    Write-Host "  ERROR Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "  OK Build completed" -ForegroundColor Green

Write-Host ""
Write-Host "[3/5] Creating release folder..." -ForegroundColor Yellow
$ReleaseFolder = ".\release"
if (Test-Path $ReleaseFolder) {
    Remove-Item $ReleaseFolder -Recurse -Force
}
New-Item -ItemType Directory -Path $ReleaseFolder | Out-Null
New-Item -ItemType Directory -Path "$ReleaseFolder\crawler_result_csv" | Out-Null
New-Item -ItemType Directory -Path "$ReleaseFolder\crawler_result_excel" | Out-Null
New-Item -ItemType Directory -Path "$ReleaseFolder\log" | Out-Null
Write-Host "  OK Created release folder structure" -ForegroundColor Green

Write-Host ""
Write-Host "[4/5] Copying files..." -ForegroundColor Yellow
Copy-Item ".\dist\main.exe" "$ReleaseFolder\UdbCrawler.exe"
Write-Host "  OK Copied: UdbCrawler.exe" -ForegroundColor Green

Copy-Item ".\Setting.txt" "$ReleaseFolder\"
Write-Host "  OK Copied: Setting.txt" -ForegroundColor Green

# Create README file
$BuildDate = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
$PythonVersion = (python --version 2>&1) -replace 'Python ', ''
$Separator = "=" * 50
$Line = "-" * 50

$Readme = @"
UDB Information Disclosure Crawler Tool
$Separator

Build Information
$Line
Build Date: $BuildDate
Python Version: $PythonVersion

Usage
$Line
1. Run UdbCrawler.exe
2. Select function
   [1] Data change detection
   [2] Data comparison
   [9] Exit

Output directories:
- crawler_result_csv/
- crawler_result_excel/
- log/

Configuration
$Line
Edit Setting.txt to adjust settings

Categories
$Line
Student, Teacher, Research, School, Finance, Evaluation
"@

$Readme | Out-File -FilePath "$ReleaseFolder\README.txt" -Encoding UTF8
Write-Host "  OK Created: README.txt" -ForegroundColor Green

Write-Host ""
Write-Host "[5/5] Deploying to target path..." -ForegroundColor Yellow

# Check target path accessibility
$TargetPathExists = Test-Path $TargetPath
if (-not $TargetPathExists) {
    try {
        New-Item -ItemType Directory -Path $TargetPath -Force -ErrorAction Stop | Out-Null
        $TargetPathExists = $true
    }
    catch {
        Write-Host "  ERROR Cannot create target path: $_" -ForegroundColor Red
        $TargetPathExists = $false
    }
}

if ($TargetPathExists) {
    try {
        # Clear target path
        if (Test-Path "$TargetPath\*") {
            Remove-Item "$TargetPath\*" -Recurse -Force -ErrorAction Stop
        }
        
        # Copy all files
        Copy-Item "$ReleaseFolder\*" -Destination $TargetPath -Recurse -Force -ErrorAction Stop
        Write-Host "  OK Copied to: $TargetPath" -ForegroundColor Green
        
        # Show file list
        Write-Host ""
        Write-Host "Deployed files:" -ForegroundColor Cyan
        Get-ChildItem $TargetPath -Recurse | Where-Object { -not $_.PSIsContainer } | ForEach-Object {
            $RelativePath = $_.FullName.Substring($TargetPath.Length)
            $Size = "{0:N2} MB" -f ($_.Length / 1MB)
            Write-Host "  $RelativePath ($Size)" -ForegroundColor Gray
        }
    }
    catch {
        Write-Host "  ERROR Failed to copy to network path: $_" -ForegroundColor Red
        Write-Host "  INFO Files saved locally: $ReleaseFolder" -ForegroundColor Yellow
    }
}
else {
    Write-Host "  WARNING Target path does not exist or is inaccessible: $TargetPath" -ForegroundColor Yellow
    Write-Host "  INFO Files saved locally: $ReleaseFolder" -ForegroundColor Yellow
    Write-Host "  INFO Please check network connection or path permissions" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Build completed!" -ForegroundColor Green
Write-Host "Local location: $ScriptPath\release" -ForegroundColor Gray
if (Test-Path $TargetPath) {
    Write-Host "Network location: $TargetPath" -ForegroundColor Gray
}
Write-Host "======================================" -ForegroundColor Cyan
