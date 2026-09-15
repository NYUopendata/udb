# 一覽表截圖工具

此工具會讀取 `.env` 中的網址清單，逐頁開啟一覽表網站，替換頁面 banner 後擷取整頁畫面。所有頁面會將 `2025` 替換成 `2026`、`114` 替換成 `115`，涵蓋頁面內容、下載項目與版權文字。

## 使用方式

1. 複製設定檔：

   ```powershell
   Copy-Item .env.example .env
   ```

2. 確認 `.env` 中的 `BANNER_PATH`、`OUTPUT_DIR` 與各筆 `PAGE_<編號>_URL`。
3. 執行 `run.bat` 開啟視窗介面，或手動執行：

   ```powershell
   python -m pip install -r requirements.txt
   python -m playwright install chromium
   python gui.py
   ```

視窗中可以直接設定來源年度、目標年度、原始年份、新年份、Banner 圖片路徑與輸出資料夾。選擇輸出資料夾時，程式會自動在路徑最後加上 `{date}`，實際輸出到執行日期資料夾。

輸出會寫入 `OUTPUT_DIR` 的日期資料夾，檔名為 `圖17.png` 至 `圖23.png`。網路路徑需具備讀寫權限；網站若暫時無法載入，該筆會記錄 `[失敗]` 並繼續處理其他網址。

## 設定重點

- `YEAR_REPLACE_PAGES=23`：指定要進行年度替換的頁面編號，可填逗號分隔清單。
- `HEADLESS=true`：背景執行；改成 `false` 可觀察瀏覽器畫面。
- banner 會以資料 URI 注入頁面，因此不需要將 UNC 圖片路徑暴露給瀏覽器。
