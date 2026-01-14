# UDB 爬蟲工具打包腳本
# 此腳本會將爬蟲程式打包成 exe 並複製到網路共享路徑

param(
    [string]$TargetPath = "\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具"
)

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "UDB 資訊公開爬蟲工具 - 打包腳本" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# 取得腳本所在目錄
$ScriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $ScriptPath

Write-Host "[1/5] 清理舊的編譯檔案..." -ForegroundColor Yellow
if (Test-Path ".\build") {
    Remove-Item ".\build" -Recurse -Force
    Write-Host "  ✓ Cleaned build directory" -ForegroundColor Green
}
if (Test-Path ".\dist") {
    Remove-Item ".\dist" -Recurse -Force
    Write-Host "  ✓ Cleaned dist directory" -ForegroundColor Green
}

Write-Host ""
Write-Host "[2/5] 使用 PyInstaller 打包程式..." -ForegroundColor Yellow
python -m PyInstaller main.spec --clean
if ($LASTEXITCODE -ne 0) {
    Write-Host "  ✗ Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "  ✓ Build completed" -ForegroundColor Green

Write-Host ""
Write-Host "[3/5] 建立發布資料夾..." -ForegroundColor Yellow
$ReleaseFolder = ".\release"
if (Test-Path $ReleaseFolder) {
    Remove-Item $ReleaseFolder -Recurse -Force
}
New-Item -ItemType Directory -Path $ReleaseFolder | Out-Null
New-Item -ItemType Directory -Path "$ReleaseFolder\crawler_result_csv" | Out-Null
New-Item -ItemType Directory -Path "$ReleaseFolder\crawler_result_excel" | Out-Null
New-Item -ItemType Directory -Path "$ReleaseFolder\log" | Out-Null
Write-Host "  ✓ Created release folder structure" -ForegroundColor Green

Write-Host ""
Write-Host "[4/5] Copying files..." -ForegroundColor Yellow
Copy-Item ".\dist\main.exe" "$ReleaseFolder\UdbCrawler.exe"
Write-Host "  ✓ Copied: UdbCrawler.exe" -ForegroundColor Green

Copy-Item ".\Setting.txt" "$ReleaseFolder\"
Write-Host "  ✓ Copied: Setting.txt" -ForegroundColor Green

# 建立說明文件
$ReadmeContent = @"
UDB Information Disclosure Crawler Tool
========================================

Build Information
-----------------
Build Date: $(Get-Date -Format "yyyy/MM/dd HH:mm:ss")
Python Version: $(python --version 2>&1)

Usage
-----
1. Run UDB資訊公開爬蟲.exe
2. Select function:
   1) Data change detection - Crawl latest data
   2) Data comparison - Compare historical data
   9) Exit

3. Results will be saved in:
   - crawler_result_csv/ (CSV format)
   - crawler_result_excel/ (Excel format)
   - log/ (Execution logs)

Configuration File
------------------
Edit Setting.txt to adjust:
- delayTime: Request interval (seconds)
- rootUrl: Information disclosure website URL
- categoryUrl: Category list page URL
- categories: Categories to crawl
- packagePath: Package output path

Notes
-----
- First execution may take longer time
- Ensure network connection is stable
- Do not close the window during execution

Supported Categories
--------------------
- Student
- Teacher
- Research
- School Affairs
- Finance
- School Evaluation (NEW)

"@

$ReadmeContent | Out-File -FilePath "$ReleaseFolder\README.txt" -Encoding UTF8
Write-Host "  ✓ Created: README.txt" -ForegroundColor Green

Write-Host ""
Write-Host "[5/5] 複製到目標路徑..." -ForegroundColor Yellow

# 檢查目標路徑是否可存取
$TargetPathExists = Test-Path $TargetPath
if (-not $TargetPathExists) {
    # 嘗試建立目錄
    try {
        New-Item -ItemType Directory -Path $TargetPath -Force -ErrorAction Stop | Out-Null
        $TargetPathExists = $true
    }
    catch {
        Write-Host "  ✗ Cannot create target path: $_" -ForegroundColor Red
        $TargetPathExists = $false
    }
}

if ($TargetPathExists) {
    try {
        # 清空目標路徑
        if (Test-Path "$TargetPath\*") {
            Remove-Item "$TargetPath\*" -Recurse -Force -ErrorAction Stop
        }
        
        # 複製所有檔案
        Copy-Item "$ReleaseFolder\*" -Destination $TargetPath -Recurse -Force -ErrorAction Stop
        Write-Host "  ✓ Copied to: $TargetPath" -ForegroundColor Green
        
        # 顯示檔案清單
        Write-Host ""
        Write-Host "Deployed files:" -ForegroundColor Cyan
        Get-ChildItem $TargetPath -Recurse | Where-Object { -not $_.PSIsContainer } | ForEach-Object {
            $RelativePath = $_.FullName.Substring($TargetPath.Length)
            $Size = "{0:N2} MB" -f ($_.Length / 1MB)
            Write-Host "  $RelativePath ($Size)" -ForegroundColor Gray
        }
    }
    catch {
        Write-Host "  ✗ Failed to copy to network path: $_" -ForegroundColor Red
        Write-Host "  ℹ Files saved locally: $ReleaseFolder" -ForegroundColor Yellow
    }
}
else {
    Write-Host "  ⚠ Target path does not exist or is inaccessible: $TargetPath" -ForegroundColor Yellow
    Write-Host "  ℹ Files saved locally: $ReleaseFolder" -ForegroundColor Yellow
    Write-Host "  ℹ Please check network connection or path permissions" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "====================================== " -ForegroundColor Cyan
Write-Host "Build completed!" -ForegroundColor Green
Write-Host "Local location: $ScriptPath\release" -ForegroundColor Gray
if (Test-Path $TargetPath) {
    Write-Host "Network location: $TargetPath" -ForegroundColor Gray
}
Write-Host "====================================== " -ForegroundColor Cyan
