# 備份記錄匯出工具 - Python 版本

## 📁 檔案說明

1. **export_backup_report.py** - Python 匯出腳本（主程式）
2. **備份記錄查詢語法.sql** - SQL 查詢語法參考
3. **requirements.txt** - Python 套件需求
4. **README_Python.md** - 本說明文件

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

### 1. 安裝 Python

確認已安裝 Python 3.7 或以上版本：

```powershell
python --version
```

### 2. 安裝必要套件

```powershell
cd c:\code\udb\Docs\資料庫還原報告
pip install -r requirements.txt
```

或手動安裝：

```powershell
pip install pyodbc pandas openpyxl
```

### 3. 安裝 ODBC Driver

下載並安裝 **ODBC Driver 17 for SQL Server**：

https://learn.microsoft.com/en-us/sql/connect/odbc/download-odbc-driver-for-sql-server

### 4. 確認網路路徑可存取

確保以下路徑可以存取：
```
\\140.125.180.162\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\☆行政同仁共用資料夾\114年度\結案報告
```

**如果無法存取**，程式會自動改用本機路徑：`C:\Temp\備份檔記錄.xlsx`

## 🚀 執行方式

### 方式 1：直接執行（使用預設參數）

```powershell
cd c:\code\udb\Docs\資料庫還原報告
python export_backup_report.py
```

### 方式 2：修改參數後執行

編輯 `export_backup_report.py` 檔案，修改以下參數：

```python
# 設定參數
SERVER = '140.125.243.100'      # SQL Server 位址
USERNAME = 'loyc'               # 使用者名稱
PASSWORD = 'qwer%TGB'           # 密碼
DATABASE = 'msdb'               # 資料庫名稱
OUTPUT_PATH = r'C:\Temp\備份檔記錄.xlsx'  # 輸出路徑
```

### 方式 3：使用 Python IDE

在 VS Code 或 PyCharm 中開啟 `export_backup_report.py`，直接按 F5 執行。

## 📊 執行流程

1. ✓ 連接到 SQL Server (msdb 資料庫)
2. ✓ 執行 6 個查詢（依序）：
   - 演練還原記錄總覽
   - 備份記錄摘要
   - 最近備份記錄
   - 還原記錄統計
   - 備份與還原配對分析
   - 備份健康檢查
3. ✓ 匯出到 Excel（6 個分頁）
4. ✓ 自動調整欄寬
5. ✓ 詢問是否開啟檔案

## 📖 優點說明

### 相比 PowerShell 版本的優勢：

1. **編碼問題少** - Python 天生支援 UTF-8
2. **跨平台** - 可在 Windows, Linux, macOS 執行
3. **套件豐富** - pandas 處理數據更方便
4. **易於維護** - 程式碼更簡潔易讀
5. **錯誤處理** - 更完善的異常處理

## ⚠️ 注意事項

### 1. ODBC Driver 版本

如果遇到連線錯誤，嘗試以下驅動名稱：

```python
# 在程式中修改這一行
"DRIVER={ODBC Driver 17 for SQL Server};"

# 改為其他版本（根據您安裝的版本）
"DRIVER={ODBC Driver 18 for SQL Server};"  # 或
"DRIVER={SQL Server};"                      # 或
"DRIVER={SQL Server Native Client 11.0};"   # 舊版
```

檢查已安裝的驅動：

```powershell
Get-OdbcDriver | Where-Object {$_.Name -like "*SQL*"}
```

### 2. 權限要求
- 需要 SQL Server msdb 資料庫讀取權限
- 需要目標資料夾的寫入權限

### 3. 網路路徑
- 如果網路路徑無法存取，程式會自動切換到 `C:\Temp\`
- 也可以手動修改程式中的 `OUTPUT_PATH` 變數

### 4. Excel 檔案鎖定
- 如果 Excel 正在開啟舊檔案，無法覆蓋
- 請先關閉 Excel 再執行程式

## 🐛 常見問題

### Q1: ImportError: No module named 'pyodbc'
**A:** 安裝套件：
```powershell
pip install pyodbc pandas openpyxl
```

### Q2: pyodbc.InterfaceError: Data source name not found
**A:** 安裝 ODBC Driver 17 for SQL Server：
https://learn.microsoft.com/en-us/sql/connect/odbc/download-odbc-driver-for-sql-server

### Q3: 無法連接到 SQL Server
**A:** 檢查：
- 伺服器位址、使用者名稱、密碼是否正確
- 網路連線是否正常
- SQL Server 是否啟用 SQL 驗證
- 防火牆是否開放 1433 port

### Q4: PermissionError: [Errno 13] Permission denied
**A:** 
- 關閉 Excel（如果檔案正在開啟）
- 檢查目標資料夾的寫入權限
- 嘗試用本機路徑：`C:\Temp\備份檔記錄.xlsx`

### Q5: UnicodeDecodeError
**A:** 
確保程式檔案儲存為 UTF-8 編碼：
```powershell
# 在 VS Code 中，右下角顯示編碼，點選後選擇 "Save with Encoding" → "UTF-8"
```

## 📝 輸出範例

執行成功後會顯示：

```
======================================================================
SQL Server 備份與還原記錄匯出工具
======================================================================
執行時間: 2026-01-12 14:30:45

正在連接到 SQL Server: 140.125.243.100
✓ 連線成功

正在查詢: 演練還原記錄總覽... ✓ 完成 (4 筆)
正在查詢: 備份記錄摘要... ✓ 完成 (6 筆)
正在查詢: 最近備份記錄... ✓ 完成 (43 筆)
正在查詢: 還原記錄統計... ✓ 完成 (2 筆)
正在查詢: 備份還原配對分析... ✓ 完成 (6 筆)
正在查詢: 備份健康檢查... ✓ 完成 (6 筆)

✓ SQL 查詢全部完成

正在匯出至 Excel: \\140.125.180.162\...\備份檔記錄.xlsx
  - 寫入分頁: 演練還原記錄總覽 (4 筆)
  - 寫入分頁: 備份記錄摘要 (6 筆)
  - 寫入分頁: 最近備份記錄 (43 筆)
  - 寫入分頁: 還原記錄統計 (2 筆)
  - 寫入分頁: 備份還原配對分析 (6 筆)
  - 寫入分頁: 備份健康檢查 (6 筆)

======================================================================
✓✓✓ 匯出完成！✓✓✓
======================================================================
檔案位置: \\140.125.180.162\...\備份檔記錄.xlsx
共 6 個分頁

【匯出摘要】
  - 演練還原記錄總覽: 4 筆
  - 備份記錄摘要: 6 筆
  - 最近備份記錄: 43 筆
  - 還原記錄統計: 2 筆
  - 備份還原配對分析: 6 筆
  - 備份健康檢查: 6 筆

是否開啟 Excel 檔案？(Y/N):
```

## 🔧 進階使用

### 自動化排程

**Windows 工作排程器：**

1. 開啟「工作排程器」
2. 建立基本工作
3. 動作選擇「啟動程式」
4. 程式：`python.exe` 的完整路徑
5. 引數：`"c:\code\udb\Docs\資料庫還原報告\export_backup_report.py"`
6. 起始於：`c:\code\udb\Docs\資料庫還原報告`

**使用 .bat 批次檔：**

建立 `run_export.bat`：

```batch
@echo off
cd /d c:\code\udb\Docs\資料庫還原報告
python export_backup_report.py
pause
```

雙擊執行即可。

### 修改查詢條件

如需修改查詢條件，編輯程式中的 `QUERY_1` ~ `QUERY_6` 變數。

### 匯出格式調整

修改 Excel 格式（需要修改程式碼）：

```python
# 在 to_excel 後面加入格式化
df.to_excel(writer, sheet_name=sheet_name, index=False, freeze_panes=(1,0))

# 設定顏色
from openpyxl.styles import PatternFill
worksheet.cell(1, 1).fill = PatternFill(start_color="FF0000", fill_type="solid")
```

## 📞 支援

如有問題，請聯繫系統管理員。

## 📚 相關文件

- [SQL 查詢語法參考](備份記錄查詢語法.sql)
- [RTO/RPO 規劃文件](../RTO_RPO_Plan.md)
- [pyodbc 官方文件](https://github.com/mkleehammer/pyodbc/wiki)
- [pandas 官方文件](https://pandas.pydata.org/docs/)
- [openpyxl 官方文件](https://openpyxl.readthedocs.io/)

---

**建立日期：** 2026-01-12  
**版本：** 1.0  
**語言：** Python 3.7+  
**維護單位：** 資訊部門
