# StatCardLoader 測試啟動腳本

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  StatCardLoader 功能測試" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# 檢查應用程式是否運行
Write-Host "檢查應用程式狀態..." -ForegroundColor Yellow
$appRunning = Test-NetConnection -ComputerName localhost -Port 44300 -InformationLevel Quiet -WarningAction SilentlyContinue

if (-not $appRunning) {
    Write-Host "✗ 應用程式未運行 (Port 44300)" -ForegroundColor Red
    Write-Host ""
    Write-Host "請選擇啟動方式:" -ForegroundColor Yellow
    Write-Host "1. 在 Visual Studio 中開啟並啟動 (推薦)"
    Write-Host "2. 開啟手動測試頁面 (不需要後端)"
    Write-Host "3. 查看測試指南"
    Write-Host "4. 退出"
    Write-Host ""
    
    $choice = Read-Host "請輸入選項 (1-4)"
    
    switch ($choice) {
        "1" {
            Write-Host "正在啟動 Visual Studio..." -ForegroundColor Green
            Start-Process "devenv.exe" "$PSScriptRoot\..\..\IP_Web.sln"
            Write-Host ""
            Write-Host "請在 Visual Studio 中:" -ForegroundColor Cyan
            Write-Host "1. 設定 slnOpenInfo 為啟動專案"
            Write-Host "2. 按 F5 啟動"
            Write-Host "3. 確認應用程式在 https://localhost:44300 運行"
            Write-Host ""
            Write-Host "啟動後，請重新執行此腳本進行測試"
            pause
            exit
        }
        "2" {
            Write-Host "正在開啟手動測試頁面..." -ForegroundColor Green
            Start-Process "$PSScriptRoot\manual-test.html"
            Write-Host ""
            Write-Host "手動測試頁面已打開，可以測試:" -ForegroundColor Cyan
            Write-Host "  ✓ 錯誤卡片顯示"
            Write-Host "  ✓ 自動重試機制"
            Write-Host "  ✓ 手動重試按鈕"
            pause
            exit
        }
        "3" {
            Write-Host "正在開啟測試指南..." -ForegroundColor Green開啟測試指南...
            Start-Process "$PSScriptRoot\START_APP_AND_TEST.md"
            pause
            exit
        }
        default {
            exit
        }
    }
}

Write-Host "✓ 應用程式正在運行 (Port 44300)" -ForegroundColor Green
Write-Host ""

# 檢查 Python 環境
Write-Host "檢查測試環境..." -ForegroundColor Yellow
$pythonPath = "$PSScriptRoot\.venv\Scripts\python.exe"

if (-not (Test-Path $pythonPath)) {
    Write-Host "✗ Python 虛擬環境不存在" -ForegroundColor Red
    Write-Host "請先執行: python -m venv .venv" -ForegroundColor Yellow
    Write-Host "然後: .\.venv\Scripts\pip.exe install -r requirements.txt" -ForegroundColor Yellow
    pause
    exit
}

Write-Host "✓ Python 環境就緒" -ForegroundColor Green
Write-Host ""

# 測試選單
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  請選擇測試項目" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "1. 測試錯誤卡片顯示"
Write-Host "2. 測試自動重試機制 (Exponential Backoff)"
Write-Host "3. 測試手動重試按鈕"
Write-Host "4. 執行完整測試套件 (12 tests)"
Write-Host "5. 執行正常載入測試 (4 tests)"
Write-Host "6. 開啟手動測試頁面"
Write-Host "7. 開啟測試指南"
Write-Host "8. 退出"
Write-Host ""

$testChoice = Read-Host "請輸入選項 (1-8)"

switch ($testChoice) {
    "1" {
        Write-Host ""
        Write-Host "執行: 測試錯誤卡片顯示" -ForegroundColor Cyan
        Write-Host "========================================" -ForegroundColor Cyan
        & $pythonPath -m pytest tests/test_statcard_loading.py::TestStatCardErrorHandling::test_should_handle_network_error -v -s
    }
    "2" {
        Write-Host ""
        Write-Host "執行: 測試自動重試機制" -ForegroundColor Cyan
        Write-Host "========================================" -ForegroundColor Cyan
        & $pythonPath -m pytest tests/test_statcard_loading.py::TestStatCardRetryMechanism::test_should_implement_exponential_backoff -v -s
    }
    "3" {
        Write-Host ""
        Write-Host "執行: 測試手動重試按鈕" -ForegroundColor Cyan
        Write-Host "========================================" -ForegroundColor Cyan
        & $pythonPath -m pytest tests/test_statcard_loading.py::TestStatCardRetryMechanism::test_manual_retry_button_should_work -v -s
    }
    "4" {
        Write-Host ""
        Write-Host "執行: 完整測試套件" -ForegroundColor Cyan
        Write-Host "========================================" -ForegroundColor Cyan
        & $pythonPath -m pytest tests/test_statcard_loading.py -v
    }
    "5" {
        Write-Host ""
        Write-Host "執行: 正常載入測試" -ForegroundColor Cyan
        Write-Host "========================================" -ForegroundColor Cyan
        & $pythonPath -m pytest tests/test_statcard_loading.py::TestStatCardNormalLoading -v -s
    }
    "6" {
        Write-Host ""
        Write-Host "開啟手動測試頁面..." -ForegroundColor Green
        Start-Process "$PSScriptRoot\manual-test.html"
        Write-Host "手動測試頁面已打開" -ForegroundColor Cyan
    }
    "7" {
        Write-Host ""
        Write-Host "開啟測試指南..." -ForegroundColor Green
        Start-Process "$PSScriptRoot\START_APP_AND_TEST.md"
    }
    default {
        Write-Host "退出" -ForegroundColor Yellow
        exit
    }
}

Write-Host ""
Write-Host "測試完成！" -ForegroundColor Green
Write-Host ""
Write-Host "查看 HTML 報告: $PSScriptRoot\reports\report.html" -ForegroundColor Cyan
Write-Host ""
pause
