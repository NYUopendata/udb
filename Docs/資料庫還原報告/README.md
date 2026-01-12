# 資料庫備份還原報告工具

## 📁 檔案說明

本資料夾包含 SQL Server 備份與還原記錄的查詢與匯出工具。

### 📄 SQL 查詢語法
1. **SQL_Backup_Restore_Queries.sql** - 完整的備份還原查詢語法集
2. **備份記錄查詢語法.sql** - 備份記錄查詢（簡化版）
3. **備份記錄查詢語法_完整版.sql** - 備份記錄查詢（完整版）

### 🐍 Python 匯出程式
4. **export_backup_report.py** - 備份記錄標準匯出
5. **export_backup_report_full.py** - 備份記錄完整版匯出
6. **export_backup_report_98.py** - 備份記錄（98 筆版本）
7. **export_drill_record_table.py** - 備份還原演練紀錄表匯出
8. **requirements.txt** - Python 套件需求檔

### 📋 文件
9. **README.md** - 本說明文件
10. **README_Python.md** - Python 程式詳細說明
11. **RTO_RPO_Plan.md** - RTO/RPO 規劃文件
12. **Nginx不中斷服務維護方案_GCP.md** - Nginx 不中斷服務維護方案
13. **Nginx不中斷服務說明.md** - Nginx 不中斷服務說明

## 🎯 主要功能

### 1. 備份記錄查詢與匯出
自動執行 SQL Server 備份記錄查詢，並將結果匯出至 Excel 檔案（多分頁）。

### 輸出檔案

**1. 備份檔記錄.xlsx**
包含以下 6 個分頁：

| 分頁編號 | 分頁名稱 | 說明 |
|---------|---------|------|
| 1 | **演練還原記錄總覽** | SQL Server 全年度演練還原記錄（2024年後） |
| 2 | 備份記錄摘要 | 按資料庫彙總的備份統計 |
| 3 | 最近備份記錄 | 最近 100 筆備份詳細資訊 |
| 4 | 還原記錄統計 | 按年度統計的還原記錄 |
| 5 | 備份還原配對分析 | 備份與還原關聯分析 |
| 6 | 備份健康檢查 | 資料庫備份狀態健康檢查 |

**2. 備份還原演練紀錄表.xlsx**
包含 RTO/RPO 演練記錄，包含：
- 演練日期
- 備份時間與還原時間
- RTO/RPO 目標與實測值
- 演練結果與備註

### 2. RTO/RPO 規劃與演練
- RTO (Recovery Time Objective): 恢復時間目標 = 48 小時
- RPO (Recovery Point Objective): 資料復原點目標 = 1-4 小時
- 定期演練並記錄實際恢復時間

### 3. Nginx 不中斷服務方案
GCP 環境下的 Nginx 高可用性架構文件與維護方案。

## 📋 使用前準備

### 1. Python 環境設置

安裝必要套件：

```bash
pip install -r requirements.txt
```

主要套件包含：
- `pyodbc` - SQL Server 連線
- `pandas` - 資料處理
- `openpyxl` - Excel 檔案處理

### 2. 確認網路路徑可存取

確保以下路徑可以存取：
```
\\140.125.180.162\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\☆行政同仁共用資料夾\114年度\結案報告
```

### 3. 確認 SQL Server 連線權限

- Server: 140.125.243.100
- Database: msdb
- 需要讀取 `backupset`, `restorehistory` 等系統表的權限

## 🚀 執行方式

### 方式 1：匯出備份記錄（標準版）

```bash
cd c:\code\udb\Docs\資料庫還原報告
python export_backup_report.py
```

### 方式 2：匯出備份記錄（完整版）

```bash
python export_backup_report_full.py
```

### 方式 3：匯出備份記錄（98 筆版本）

```bash
python export_backup_report_98.py
```

### 方式 4：匯出演練紀錄表

```bash
python export_drill_record_table.py
```

輸出位置：`\\140.125.180.162\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\☆行政同仁共用資料夾\114年度\結案報告\`

## 📊 執行流程

1. ✓ 連接到 SQL Server (msdb 資料庫)
2. ✓ 執行查詢取得備份/還原記錄
3. ✓ 資料處理與整理
4. ✓ 匯出到 Excel（多分頁）
5. ✓ 自動格式化：
   - 自動調整欄寬
   - 自動篩選
   - 凍結首列
   - 首列加粗
   - 套用表格樣式

## 📖 Python 程式說明

### export_backup_report.py
標準版備份記錄匯出程式，包含：
- 備份記錄摘要
- 最近備份記錄
- 還原記錄統計
- 備份健康檢查

### export_backup_report_full.py
完整版備份記錄匯出，包含更詳細的欄位與統計資訊。

### export_backup_report_98.py
98 筆版本，適用於特定需求的備份記錄匯出。

### export_drill_record_table.py
匯出 RTO/RPO 演練紀錄表，包含：
- 演練日期
- 備份/還原時間
- RTO/RPO 目標與實測值
- 演練結果

詳細說明請參閱 [README_Python.md](README_Python.md)

## ⚠️ 注意事項

### 1. 權限要求
- 需要 SQL Server msdb 資料庫讀取權限
- 需要目標資料夾的寫入權限

### 2. 網路路徑
- 如果網路路徑無法存取，請改用本機路徑
- 網路路徑需要完整 UNC 格式：`\\伺服器\共用資料夾\...`

### 3. Python 環境
確保已安裝 Python 3.x 並安裝必要套件：
```bash
pip install -r requirements.txt
```

### 4. 舊檔案處理
- 程式會自動覆寫同名舊檔案
- 建議先備份重要的舊版本

## 🐛 常見問題

### Q1: 無法連接到 SQL Server
**A:** 檢查：
- 伺服器位址是否正確 (140.125.243.100)
- 使用者名稱與密碼是否正確
- 網路連線是否正常
- SQL Server 是否啟用 SQL 驗證
- 防火牆是否允許連線

### Q2: 找不到 pyodbc 模組
**A:** 安裝必要套件：
```bash
pip install -r requirements.txt
```

或單獨安裝：
```bash
pip install pyodbc pandas openpyxl
```

### Q3: 網路路徑無法存取
**A:** 
- 確認網路磁碟機是否已連接
- 嘗試先在檔案總管開啟該路徑
- 或改用本機路徑測試
- 檢查是否有寫入權限

### Q4: Excel 檔案被占用
**A:** 
- 關閉已開啟的 Excel 檔案
- 或修改程式輸出路徑

## 📝 輸出範例

執行成功後會顯示：

```
正在連接到 SQL Server: 140.125.243.100
✓ 連線成功

正在查詢備份記錄...
✓ 查詢完成: 4 筆記錄

正在查詢備份記錄摘要...
✓ 查詢完成: 6 筆記錄

正在查詢最近備份記錄...
✓ 查詢完成: 43 筆記錄

正在查詢還原記錄統計...
✓ 查詢完成: 2 筆記錄

正在查詢備份與還原配對分析...
✓ 查詢完成: 6 筆記錄

✓ 查詢完成

正在處理資料...
正在匯出至 Excel...
目標檔案: \\140.125.180.162\...\備份檔記錄.xlsx

✓✓✓ 匯出完成！✓✓✓
檔案位置: \\140.125.180.162\...\備份檔記錄.xlsx

【匯出摘要】
  - 備份記錄摘要: 6 筆
  - 最近備份記錄: 43 筆
  - 還原記錄統計: 2 筆
  - 備份健康檢查: 6 筆
```

## 🔧 進階使用

### 自動化排程

可以建立 Windows 工作排程器定期執行：

1. 開啟「工作排程器」
2. 建立基本工作
3. 動作選擇「啟動程式」
4. 程式：`python.exe`
5. 引數：`"c:\code\udb\Docs\資料庫還原報告\export_backup_report.py"`
6. 起始位置：`c:\code\udb\Docs\資料庫還原報告`

### 修改查詢條件

如需修改查詢條件（例如：日期範圍、資料庫篩選），請編輯：
- 各 Python 程式中的 SQL 查詢語句
- 或參考 `SQL_Backup_Restore_Queries.sql` 中的查詢範例

### 自訂輸出格式

如需修改 Excel 輸出格式，請編輯 Python 程式中的 `to_excel()` 相關設定：
- 欄位選擇
- 欄位順序
- 格式設定
- 分頁名稱

## 📚 相關文件

- [README_Python.md](README_Python.md) - Python 程式詳細技術文件
- [RTO_RPO_Plan.md](RTO_RPO_Plan.md) - RTO/RPO 規劃與目標
- [Nginx不中斷服務維護方案_GCP.md](Nginx不中斷服務維護方案_GCP.md) - Nginx HA 維護方案
- [Nginx不中斷服務說明.md](Nginx不中斷服務說明.md) - Nginx HA 架構說明

## 📞 支援

如有問題，請聯繫系統管理員。

---

**建立日期：** 2026-01-12  
**最後更新：** 2026-01-12  
**版本：** 2.0  
**維護單位：** 資訊部門
