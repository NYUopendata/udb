# dbpatch (local)

本目錄提供本機可重現環境：SQL Server container + 一次性 runner。
Runner 會執行：bootstrap schema/seed → 套用 patch（含 Step 4 THROW 硬驗證）。

## 使用方式

1) 複製環境變數

- 將 `.env.example` 複製為 `.env` 並填入 `SA_PASSWORD`、`PATCH_ID_SUFFIX`

2) 啟動

- 直接執行：`docker compose --env-file .env up --build --abort-on-container-exit --exit-code-from dbpatch`

### 自動清理 volume（建議）

- Windows PowerShell：
	`docker compose --env-file .env up --build --abort-on-container-exit --exit-code-from dbpatch; docker compose --env-file .env down -v --remove-orphans`

- bash：
	`docker compose --env-file .env up --build --abort-on-container-exit --exit-code-from dbpatch; docker compose --env-file .env down -v --remove-orphans`

3) 結束清理

- 手動清理：`docker compose --env-file .env down -v --remove-orphans`
