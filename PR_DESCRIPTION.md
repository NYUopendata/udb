# UDB 爬蟲匯出格式固定與自動驗證

## 變更摘要

本 PR 修正 `Tools/crawler_udb` 的匯出格式、學校數呈現、輸出資料夾與封裝位置，並新增自動格式驗證，確保後續輸出維持 20260803 舊版格式。

## 變更內容

### 1. 固定匯出格式

- CSV 與 Excel 明細固定五欄：`表冊名稱`、`篩選條件`、`篩選值`、`筆數`、`總計`。
- `總計`沿用右側舊版：每個篩選器最後一個選項的 `總計`欄填值，不新增 `篩選值=總計`資料列。
- Excel 類別頁籤順序固定為：學生類、教職類、研究類、校務類、財務類、校務評鑑、未分類。
- 表冊維持自然排序，數字依數值排序。
- `不篩選` 位於 `學校名稱` 前方。

### 2. 學校名稱與學校數

- `ddluniversityList` 加回正式 `FILTER_NAMES`。
- 每張有學校篩選器的表冊保留 `學校名稱` 摘要列。
- 學校數固定輸出為 `共N間`，例如 `共147間`。
- 不逐一輸出每間學校，只輸出學校數摘要與查詢筆數。
- 格式檢查器會拒絕缺少學校名稱摘要列的輸出。

### 3. 選單驗證流程

- 選項 1：全部檢測 → CSV/Excel 匯出 → 格式驗證。
- 選項 3：全部檢測 → 格式驗證 → 數據比對；格式不合規時停止比對。
- 選項 4：單表檢測 → CSV/Excel 匯出 → 格式驗證，並顯示輸出目的地。
- 選項 4 完成後視窗等待使用者按 Enter，不會直接關閉。
- 沒有取得資料時明確顯示未產生輸出檔案。

### 4. 輸出路徑

正式輸出根目錄固定為：

```text
\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具
```

每次執行的 CSV、Excel 與比對報告會放在 `{date}` 資料夾：

```text
\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具\2026090416\
```

`{date}` 固定格式為 `yyyyMMddHHmm`，不使用底線及秒數。

執行檔固定放在工具根目錄：

```text
\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具\UDB_Crawler.exe
```

### 5. 新增格式驗證工具

- `Tools/crawler_udb/core/ExportFormat.py`
  - 集中匯出欄位、類別順序、自然排序與總計欄規則。
- `Tools/crawler_udb/check_export_format.py`
  - 檢查 CSV/XLSX 表頭、頁籤、欄位、總計與學校名稱摘要。
- `Tools/crawler_udb/build_exe.spec`
  - PyInstaller 封裝設定，納入 `.env` 與驗證依賴。

執行方式：

```powershell
Set-Location Tools/crawler_udb
python check_export_format.py <CSV檔案> <Excel檔案>
```

通過回傳 `0` 並顯示 `[合規]`；不合規回傳非 `0` 並顯示錯誤明細。

## 驗證結果

- Python `py_compile`：通過。
- 20260803 舊版 CSV 基準：合規。
- 20260803 舊版 Excel 基準：合規。
- 缺少學校名稱的舊輸出：正確判定不合規。
- 修正後單表 CSV/Excel：格式驗證通過。
- 網路封裝版選項 4：實際產生 `學校名稱 = 共147間`。
- 網路封裝版輸出資料夾：實際建立 `2026090416` 格式資料夾。
- 網路封裝版 CSV/Excel：格式驗證成功。
- 網路封裝版啟動測試：結束碼 `0`。

## 部署與回滾

### 部署

1. 執行 `Tools/crawler_udb/build.bat`。
2. 確認 `dist\UDB_Crawler.exe` 與 `.env` 存在。
3. 將兩個檔案放至工具根目錄。
4. 執行選項 4，確認輸出目的地、`共N間` 與 `[驗證成功]`。
5. 確認輸出位於根目錄下的 `yyyyMMddHHmm` 資料夾。

### 回滾

本 PR 不涉及資料庫異動。回滾程式與 `.env` 即可恢復原版本，但會同時移除五欄格式、學校名稱強制驗證與自動格式檢查。

## Checklist

- [x] CSV/Excel 固定五欄格式
- [x] 總計欄符合舊版呈現
- [x] 學校名稱輸出為 `共N間`
- [x] 選項 1、3、4 自動格式驗證
- [x] 輸出資料夾使用 `yyyyMMddHHmm`
- [x] 執行檔固定放工具根目錄
- [x] 格式驗證器已加入
- [x] 架構與部署文件已更新
- [x] 已完成封裝與網路位置測試
- [x] 未納入無關工作區變更

## 相關文件

- [匯出格式規範](Tools/crawler_udb/docs/EXPORT_FORMAT_SPEC.md)
- [架構文件](Tools/crawler_udb/docs/ARCHITECTURE.md)
- [部署文件](Tools/crawler_udb/docs/DEPLOYMENT.md)
- [獨立 PR 文件](Docs/PR/20260904-crawler-export-format-validation.md)

**Branch:** `fix/crawler-menu-workflow`

**主要 Commit:** `7d0348f`、`b855fb5`

**測試日期:** 2026-09-04
