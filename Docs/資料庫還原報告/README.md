# 備份記錄匯出工具使用說明

## 📁 檔案說明

本資料夾包含 SQL Server 備份與還原記錄匯出工具：

1. **Export-BackupRestoreReport.ps1** - PowerShell 匯出腳本（主程式）
2. **備份記錄查詢語法.sql** - SQL 查詢語法集
3. **README.md** - 本說明文件

## 🎯 功能說明

自動執行 SQL Server 備份與還原記錄查詢，並將結果匯出至 Excel 檔案（多分頁）。

### 輸出檔案：`備份檔記錄.xlsx`

包含以下 6 個分頁：

| 分頁編號 | 分頁名稱 | 說明 |
|---------|---------|------|
| 1 | **演練還原記錄總覽** | SQL Server 全年度演練還原記錄（2024年後） |
| 2 | 備份記錄摘要 | 按資料庫彙總的備份統計 |
| 3 | 最近備份記錄 | 最近 100 筆備份詳細資訊 |
| 4 | 還原記錄統計 | 按年度統計的還原記錄 |
| 5 | 備份還原配對分析 | 備份與還原關聯分析 |
| 6 | 備份健康檢查 | 資料庫備份狀態健康檢查 |

## 📋 使用前準備

### 1. 安裝 ImportExcel 模組

腳本會自動檢查並安裝，也可以手動安裝：

```powershell
Install-Module -Name ImportExcel -Force -Scope CurrentUser
```

### 2. 確認網路路徑可存取

確保以下路徑可以存取：
```
\\140.125.180.162\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\☆行政同仁共用資料夾\114年度\結案報告
```

### 3. 確認 SQL Server 連線權限

- Server: 140.125.243.100
- Database: msdb
- 需要讀取權限

## 🚀 執行方式

### 方式 1：使用預設參數執行

```powershell
cd "c:\code\udb\Docs\資料庫還原報告"
.\Export-BackupRestoreReport.ps1
```

### 方式 2：自訂參數執行

```powershell
.\Export-BackupRestoreReport.ps1 `
    -ServerName "140.125.243.100" `
    -Username "loyc" `
    -Password "qwer%TGB" `
    -OutputPath "\\140.125.180.162\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\☆行政同仁共用資料夾\114年度\結案報告\備份檔記錄.xlsx"
```

### 方式 3：自訂本機輸出路徑

```powershell
.\Export-BackupRestoreReport.ps1 `
    -OutputPath "C:\Temp\備份檔記錄.xlsx"
```

## 📊 執行流程

1. ✓ 檢查並安裝 ImportExcel 模組
2. ✓ 連接到 SQL Server (msdb 資料庫)
3. ✓ 執行 6 個查詢（依序）：
   - 演練還原記錄總覽
   - 備份記錄摘要
   - 最近備份記錄
   - 還原記錄統計
   - 備份與還原配對分析
   - 備份健康檢查
4. ✓ 匯出到 Excel（6 個分頁）
5. ✓ 自動格式化：
   - 自動調整欄寬
   - 自動篩選
   - 凍結首列
   - 首列加粗
   - 套用表格樣式

## 📖 參數說明

| 參數 | 說明 | 預設值 |
|-----|------|--------|
| `-ServerName` | SQL Server 位址 | 140.125.243.100 |
| `-Username` | SQL Server 使用者名稱 | loyc |
| `-Password` | SQL Server 密碼 | qwer%TGB |
| `-OutputPath` | Excel 輸出路徑 | 網路共用資料夾路徑 |

## ⚠️ 注意事項

### 1. 權限要求
- 需要 SQL Server msdb 資料庫讀取權限
- 需要目標資料夾的寫入權限

### 2. 網路路徑
- 如果網路路徑無法存取，請改用本機路徑
- 網路路徑需要完整 UNC 格式：`\\伺服器\共用資料夾\...`

### 3. 執行政策
如果遇到執行政策限制：

```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### 4. 舊檔案處理
- 腳本會自動刪除同名舊檔案
- 建議先備份重要的舊版本

## 🐛 常見問題

### Q1: 無法連接到 SQL Server
**A:** 檢查：
- 伺服器位址是否正確
- 使用者名稱與密碼是否正確
- 網路連線是否正常
- SQL Server 是否啟用 SQL 驗證

### Q2: 找不到 ImportExcel 模組
**A:** 手動安裝：
```powershell
Install-Module -Name ImportExcel -Force -Scope CurrentUser
```

### Q3: 網路路徑無法存取
**A:** 
- 確認網路磁碟機是否已連接
- 嘗試先在檔案總管開啟該路徑
- 或改用本機路徑測試

### Q4: 執行政策錯誤
**A:** 
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

## 📝 輸出範例

執行成功後會顯示：

```
檢查必要模組...
正在連接到 SQL Server: 140.125.243.100
✓ 連線成功

正在查詢演練還原記錄總覽...
✓ 查詢完成: 4 筆記錄

正在查詢備份記錄摘要...
✓ 查詢完成: 6 筆記錄

正在查詢最近備份記錄...
✓ 查詢完成: 43 筆記錄

正在查詢還原記錄統計...
✓ 查詢完成: 2 筆記錄

正在查詢備份與還原配對分析...
✓ 查詢完成: 6 筆記錄

正在查詢備份健康檢查...
✓ 查詢完成: 6 筆記錄

✓ SQL 查詢全部完成

正在匯出至 Excel...
目標檔案: \\140.125.180.162\...\備份檔記錄.xlsx
匯出分頁: 演練還原記錄總覽 (4 筆)
匯出分頁: 備份記錄摘要 (6 筆)
匯出分頁: 最近備份記錄 (43 筆)
匯出分頁: 還原記錄統計 (2 筆)
匯出分頁: 備份還原配對分析 (6 筆)
匯出分頁: 備份健康檢查 (6 筆)

✓✓✓ 匯出完成！✓✓✓
檔案位置: \\140.125.180.162\...\備份檔記錄.xlsx
共 6 個分頁

【匯出摘要】
  - 演練還原記錄總覽: 4 筆
  - 備份記錄摘要: 6 筆
  - 最近備份記錄: 43 筆
  - 還原記錄統計: 2 筆
  - 備份還原配對分析: 6 筆
  - 備份健康檢查: 6 筆

是否開啟 Excel 檔案？(Y/N)
```

## 🔧 進階使用

### 自動化排程

可以建立 Windows 工作排程器定期執行：

1. 開啟「工作排程器」
2. 建立基本工作
3. 動作選擇「啟動程式」
4. 程式：`powershell.exe`
5. 引數：`-File "c:\code\udb\Docs\資料庫還原報告\Export-BackupRestoreReport.ps1"`

### 修改查詢條件

如需修改查詢條件（例如：日期範圍、資料庫篩選），請編輯：
- PowerShell 腳本中的 `$Query1` ~ `$Query6` 變數
- 或直接修改 `備份記錄查詢語法.sql`

## 📞 支援

如有問題，請聯繫系統管理員。

---

**建立日期：** 2026-01-12  
**版本：** 1.0  
**維護單位：** 資訊部門
