# dbpatch (local)

本目錄提供本機可重現環境：SQL Server container + 一次性 runner。
Runner 會執行：bootstrap schema/seed → 套用 patch（含 Step 4 THROW 硬驗證）。

## 使用方式

1) 複製環境變數

- 將 `.env.example` 複製為 `.env` 並填入 `SA_PASSWORD`、`PATCH_ID_SUFFIX`

2) 啟動

- 在本目錄執行：`docker compose --env-file .env up --build --abort-on-container-exit`

3) 結束清理

- `docker compose --env-file .env down -v`
