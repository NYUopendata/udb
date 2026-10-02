# UDB 資訊公開檢測工具部署指南

## 📦 部署前準備

### 環境檢查清單

- [ ] Python 3.8+ 已安裝
- [ ] pip 套件管理工具可用
- [ ] 網路連線正常（可存取 udb.moe.edu.tw）
- [ ] （網路輸出）網路共享路徑可存取
- [ ] （排程執行）Windows Task Scheduler 權限

### 檢查指令

```powershell
# 檢查 Python 版本
python --version  # 應顯示 3.8 或更高

# 檢查 pip
pip --version

# 檢查網路連線
Test-NetConnection udb.moe.edu.tw -Port 443

# 檢查網路共享路徑（如使用）
Test-Path "\\140.125.180.162\OpenInfo\03.驗證網站"
```

---

## 🚀 標準部署流程

### 步驟 1：複製專案檔案

```powershell
# 複製到目標位置
Copy-Item -Path "C:\Source\crawler_udb" -Destination "C:\Tools\" -Recurse

# 或使用 Git（如有版控）
cd C:\Tools
git clone <repository_url> crawler_udb
cd crawler_udb
```

### 步驟 2：安裝依賴套件

```powershell
cd C:\Tools\crawler_udb

# 安裝必要套件
pip install -r requirements.txt

# 驗證安裝
python -c "import requests, bs4, xlsxwriter; print('✅ 套件安裝成功')"
```

**requirements.txt 內容：**
```text
requests>=2.28.0
beautifulsoup4>=4.11.0
xlsxwriter>=3.0.0
python-dotenv>=0.19.0
```

### 步驟 3：配置設定檔

編輯 `.env` 檔案：

```env
# ============================================
# UDB 爬蟲設定檔 v2026.2.9
# ============================================

# --------------------------------------------
# 基本設定
# --------------------------------------------
delayTime=0.5
rootUrl=http://140.125.243.112:5375
categoryUrl=http://140.125.243.112:5375/udata/DetailReportList/
categories=學生類,教職類,研究類,校務類,財務類,校務評鑑

# --------------------------------------------
# 篩選器模式
# --------------------------------------------
# 選項: all（全部組合）, limited（指定篩選器）, year_only（僅年度）
FILTER_MODE=year_only

# year_only 模式使用
YEAR_FILTER_NAME=ddlYearList

# limited 模式使用（逗號分隔，無空格）
FILTER_NAMES=ddlYearList,ddluniversityList

# --------------------------------------------
# 表冊查詢模式
# --------------------------------------------
# 選項: all（所有表冊）, single（單表查詢）
TABLE_MODE=all

# single 模式使用（關鍵字匹配，如：學1-1）
SINGLE_TABLE=學1-1

# --------------------------------------------
# 輸出路徑設定
# --------------------------------------------
# 本機路徑範例
OUTPUT_CSV_PATH=.\\crawler_result_csv
OUTPUT_EXCEL_PATH=.\\crawler_result_excel
OUTPUT_VALIDATION_PATH=.\\validation_result

# 網路共享路徑範例（使用時取消註解並註解上方本機路徑）
# OUTPUT_CSV_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
# OUTPUT_EXCEL_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
# OUTPUT_VALIDATION_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站

# --------------------------------------------
# 參數映射（HTML元素ID → API參數名稱）
# --------------------------------------------
PARAM_ddlYearList=Year
PARAM_ddlBuildTypeList=BuildType
PARAM_ddlUniversityType=UniversityType
PARAM_ddluniversityList=UniversityList
PARAM_ddlEduSystem=EduSystem
PARAM_ddlGender=Gender
PARAM_ddlnationList=NationList
PARAM_ddldepartmentSelect=DepartmentSelect
PARAM_ddldepartmentDayNight=DepartmentDayNight
PARAM_ddldepartmentEduSystem=DepartmentEduSystem
PARAM_ddldepartmentGrade=DepartmentGrade
PARAM_ddlOrgan=Organ
PARAM_ddlAreaBuildType=AreaBuildType
```

### 步驟 4：測試執行

```powershell
# 單表測試（快速驗證）
# 修改 .env:
# FILTER_MODE=year_only
# TABLE_MODE=single
# SINGLE_TABLE=學1-1

echo "1`n9" | python main.py

# 檢查輸出
dir crawler_result_csv
dir crawler_result_excel
```

### 步驟 5：完整執行

```powershell
# 修改 .env:
# FILTER_MODE=year_only
# TABLE_MODE=all

echo "1`n9" | python main.py

# 預期執行時間：約 27 秒
# 預期輸出：118 張表冊數據
```

### 步驟 6：驗證比對

```powershell
# 再執行一次爬取（模擬第二天）
echo "1`n9" | python main.py

# 執行驗證比對
echo "2`n9" | python main.py

# 檢查驗證報告
dir validation_result
```

---

## 🌐 網路共享路徑部署

### 步驟 1：測試網路權限

建立測試腳本 `test_network_access.ps1`：

```powershell
# 測試網路共享路徑存取權限
$networkPath = "\\140.125.180.162\OpenInfo\03.驗證網站"

Write-Host "測試網路路徑：$networkPath" -ForegroundColor Cyan

# 1. 檢查路徑是否存在
if (Test-Path $networkPath) {
    Write-Host "✅ 路徑可存取" -ForegroundColor Green
} else {
    Write-Host "❌ 路徑不存在或無存取權限" -ForegroundColor Red
    exit 1
}

# 2. 測試寫入權限
$testFile = Join-Path $networkPath "test_$(Get-Date -Format 'yyyyMMdd_HHmmss').txt"
try {
    "Test Content" | Out-File $testFile -ErrorAction Stop
    Write-Host "✅ 寫入權限正常" -ForegroundColor Green
    
    # 清除測試檔案
    Remove-Item $testFile -ErrorAction SilentlyContinue
} catch {
    Write-Host "❌ 無寫入權限：$($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# 3. 測試建立目錄
$testDir = Join-Path $networkPath "test_dir_$(Get-Date -Format 'yyyyMMdd_HHmmss')"
try {
    New-Item -Path $testDir -ItemType Directory -ErrorAction Stop | Out-Null
    Write-Host "✅ 建立目錄權限正常" -ForegroundColor Green
    
    # 清除測試目錄
    Remove-Item $testDir -Force -ErrorAction SilentlyContinue
} catch {
    Write-Host "❌ 無法建立目錄：$($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host "`n✅ 所有權限測試通過！" -ForegroundColor Green
```

執行測試：
```powershell
.\test_network_access.ps1
```

### 步驟 2：更新 .env 配置

```env
# 切換到網路共享路徑
OUTPUT_CSV_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
OUTPUT_EXCEL_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
OUTPUT_VALIDATION_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
```

### 步驟 3：測試網路輸出

```powershell
# 執行單表測試
echo "1`n9" | python main.py

# 確認檔案已寫入網路路徑
dir "\\140.125.180.162\OpenInfo\03.驗證網站\*$(Get-Date -Format 'yyyyMMdd')*"
```

---

## ⏰ 自動化排程設定

### 方案 1：Windows Task Scheduler（建議）

#### 建立排程腳本

`schedule_daily_crawl.ps1`：

```powershell
# 自動化執行爬蟲並記錄結果
$scriptPath = "C:\Tools\crawler_udb"
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$logFile = "$scriptPath\log\schedule_$timestamp.log"

# 記錄開始
"[$timestamp] 開始執行 UDB 爬蟲" | Out-File $logFile

try {
    # 切換到工具目錄
    Set-Location $scriptPath
    
    # 執行爬蟲（選項 1：檢測，選項 9：結束）
    $output = echo "1`n9" | python main.py 2>&1
    
    # 記錄輸出
    $output | Out-File -Append $logFile
    
    # 檢查是否成功
    if ($LASTEXITCODE -eq 0) {
        "[$timestamp] 執行成功" | Out-File -Append $logFile
        
        # 發送成功通知（可選）
        # Send-MailMessage ...
        
        exit 0
    } else {
        "[$timestamp] 執行失敗，Exit Code: $LASTEXITCODE" | Out-File -Append $logFile
        
        # 發送失敗通知（可選）
        # Send-MailMessage ...
        
        exit 1
    }
} catch {
    "[$timestamp] 發生錯誤：$($_.Exception.Message)" | Out-File -Append $logFile
    exit 1
}
```

#### 註冊排程工作

```powershell
# 建立每日凌晨 2:00 執行的排程
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-NoProfile -ExecutionPolicy Bypass -File C:\Tools\crawler_udb\schedule_daily_crawl.ps1"

$trigger = New-ScheduledTaskTrigger -Daily -At 2:00AM

$principal = New-ScheduledTaskPrincipal -UserId "SYSTEM" -LogonType ServiceAccount -RunLevel Highest

$settings = New-ScheduledTaskSettingsSet `
    -AllowStartIfOnBatteries `
    -DontStopIfGoingOnBatteries `
    -StartWhenAvailable

Register-ScheduledTask -TaskName "UDB資訊公開每日檢測" `
    -Action $action `
    -Trigger $trigger `
    -Principal $principal `
    -Settings $settings `
    -Description "每日自動執行 UDB 資訊公開表冊數據異動檢測"

Write-Host "✅ 排程工作已建立" -ForegroundColor Green
```

#### 驗證排程

```powershell
# 查看排程工作
Get-ScheduledTask -TaskName "UDB資訊公開每日檢測"

# 手動執行測試
Start-ScheduledTask -TaskName "UDB資訊公開每日檢測"

# 查看執行歷史
Get-ScheduledTaskInfo -TaskName "UDB資訊公開每日檢測"
```

### 方案 2：手動批次檔

`run_crawler.bat`：

```batch
@echo off
cd C:\Tools\crawler_udb
echo 開始執行 UDB 爬蟲...
echo 1 | python main.py
echo 9 | python main.py
echo 執行完成
pause
```

---

## 📦 打包為執行檔（可選）

### 使用 PyInstaller 打包

專案正式封裝請執行根目錄的 `build.bat`。執行檔固定放在 `dist\UDB_Crawler.exe`，網路部署固定放在 `表冊數據異動檢測工具\UDB_Crawler.exe`；程式執行時才會在輸出根目錄下建立 `{date}` 資料夾。

封裝完成後，必須先執行根目錄的 `UDB_Crawler.exe` 進行啟動測試；通過後才可交付。

```powershell
# 安裝 PyInstaller
pip install pyinstaller

# 打包（單一檔案模式）
pyinstaller --onefile `
    --name="UDB資訊公開檢測工具" `
    --icon=app.ico `
    --add-data ".env;." `
    --add-data "Setting.txt;." `
    --hidden-import=xlsxwriter `
    --hidden-import=bs4 `
    main.py

# 打包結果在 dist/ 目錄
dir dist
```

### 打包後部署

```powershell
# 建立發布目錄
$releaseDir = "C:\Tools\UDB_Crawler_Release"
New-Item -Path $releaseDir -ItemType Directory -Force

# 複製執行檔
Copy-Item "dist\UDB資訊公開檢測工具.exe" $releaseDir

# 複製設定檔
Copy-Item ".env" $releaseDir
Copy-Item "README.md" $releaseDir

# 建立必要目錄
New-Item -Path "$releaseDir\crawler_result_csv" -ItemType Directory -Force
New-Item -Path "$releaseDir\crawler_result_excel" -ItemType Directory -Force
New-Item -Path "$releaseDir\validation_result" -ItemType Directory -Force
New-Item -Path "$releaseDir\log" -ItemType Directory -Force

Write-Host "✅ 發布目錄已建立：$releaseDir" -ForegroundColor Green
```

---

## 🔧 維護與監控

### 日誌檢查

```powershell
# 查看最新日誌
Get-Content ".\log\$(Get-Date -Format 'yyyyMMdd')_log.txt" -Tail 50

# 搜尋錯誤
Select-String -Path ".\log\*.txt" -Pattern "錯誤|失敗|Exception"

# 統計執行次數
(Get-ChildItem ".\crawler_result_csv\*.csv").Count
```

### 效能監控

```powershell
# 查看執行時間
Measure-Command { echo "1`n9" | python main.py }

# 查看輸出檔案大小
Get-ChildItem ".\crawler_result_excel\*.xlsx" | Measure-Object -Property Length -Sum
```

### 清理舊檔案

```powershell
# 清理 30 天前的 CSV
Get-ChildItem ".\crawler_result_csv\*.csv" | Where-Object {
    $_.LastWriteTime -lt (Get-Date).AddDays(-30)
} | Remove-Item

# 清理舊日誌
Get-ChildItem ".\log\*.txt" | Where-Object {
    $_.LastWriteTime -lt (Get-Date).AddDays(-90)
} | Remove-Item
```

---

## ⚠️ 故障排除

### 問題 1：pip install 失敗

**錯誤訊息：**
```
ERROR: Could not find a version that satisfies the requirement...
```

**解決方案：**
```powershell
# 升級 pip
python -m pip install --upgrade pip

# 使用國內鏡像（中國地區）
pip install -r requirements.txt -i https://pypi.tuna.tsinghua.edu.cn/simple
```

### 問題 2：網路路徑拒絕存取

**錯誤訊息：**
```
PermissionError: [Errno 13] Permission denied
```

**解決方案：**
1. 確認執行帳號權限
2. 測試網路映射磁碟機
   ```powershell
   net use Z: \\140.125.180.162\OpenInfo /persistent:yes
   # 然後在 .env 使用 Z:\03.驗證網站
   ```

### 問題 3：排程工作未執行

**檢查項目：**
```powershell
# 查看上次執行結果
Get-ScheduledTaskInfo -TaskName "UDB資訊公開每日檢測"

# 查看事件檢視器
Get-WinEvent -LogName "Microsoft-Windows-TaskScheduler/Operational" -MaxEvents 10
```

### 問題 4：編碼錯誤

**錯誤訊息：**
```
UnicodeEncodeError: 'ascii' codec can't encode...
```

**解決方案：** 已在程式碼中處理，檢查是否使用最新版本。

---

## 📋 部署檢查清單

部署完成後，請逐項確認：

### 環境檢查
- [ ] Python 3.8+ 已安裝並可執行
- [ ] pip 套件管理工具正常
- [ ] requirements.txt 所有套件已安裝
- [ ] 網路連線正常（可存取 UDB 網站）

### 配置檢查
- [ ] `.env` 檔案已正確配置
- [ ] 篩選器模式設定符合需求
- [ ] 輸出路徑有效且有寫入權限
- [ ] 參數映射完整

### 功能測試
- [ ] 單表測試執行成功
- [ ] 完整爬取執行成功
- [ ] CSV 輸出正確
- [ ] Excel 輸出正確
- [ ] 驗證比對功能正常

### 網路輸出（如使用）
- [ ] 網路共享路徑可存取
- [ ] 有寫入權限
- [ ] 測試檔案已成功寫入

### 自動化（如使用）
- [ ] 排程腳本已建立
- [ ] 排程工作已註冊
- [ ] 手動觸發測試成功
- [ ] 日誌記錄正常

### 文檔
- [ ] README.md 已閱讀
- [ ] ARCHITECTURE.md 已理解
- [ ] FILTER_CONFIG_GUIDE.md 已參考
- [ ] 維護人員已交接

---

## 📞 技術支援

### 常見資源
- **架構文件**：[ARCHITECTURE.md](ARCHITECTURE.md)
- **使用說明**：[README.md](../README.md)
- **配置指南**：[FILTER_CONFIG_GUIDE.md](FILTER_CONFIG_GUIDE.md)
- **配置範例**：[CONFIG_EXAMPLES.md](CONFIG_EXAMPLES.md)

### 聯繫方式
- 專案維護團隊：教育部高等教育司資訊管理組
- 緊急問題：檢查 `./log/` 日誌檔案

---

## 🔄 版本升級

### 從舊版升級到 v2026.2.9

1. **備份資料**
   ```powershell
   Copy-Item "C:\Tools\crawler_old" "C:\Backup\crawler_old_$(Get-Date -Format 'yyyyMMdd')" -Recurse
   ```

2. **替換程式碼**
   ```powershell
   Remove-Item "C:\Tools\crawler_old\*.py" -Force
   Copy-Item "C:\Source\crawler_udb\*.py" "C:\Tools\crawler_old\"
   ```

3. **更新設定檔**
   - 將 `Setting.txt` 配置遷移到 `.env`
   - 參考本文件「步驟 3：配置設定檔」

4. **測試驗證**
   ```powershell
   echo "1`n9" | python main.py
   ```

---

✅ **部署完成！工具已可正常使用。**
