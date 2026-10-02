# Import CLI MSSQL Test Database

本資料夾提供 CLI accounting 與校務評鑑 import 整合驗收用的可拋棄 SQL Server 容器資料庫。

## 使用方式

```bash
cp docker/accounting-import-mssql/.env.example docker/accounting-import-mssql/.env
bash docker/accounting-import-mssql/run.sh
bash docker/accounting-import-mssql/write-cli-appsettings-local.sh
```

`run.sh` 會先從 `Docs/ERD/HEIP_114_PRODUCTION/tables` 產生 QueryService base table、accounting table 與校務評鑑主表 schema SQL，從既有 database patch 產生校務評鑑 log table，並從 `Docs/ERD/HEIP_114_PRODUCTION/views` 產生本機用的 `OPENDATA_B_SBRD_UNIVERSITY_MTL` view projection table。接著從 `SOURCE_EXCEL_DIR` 的 Excel `學校清單` 產生本機 seed SQL，最後透過 docker compose 啟動 MSSQL 並初始化 schema。

University seed 解析已抽到 shared module：`src/cli/tools/acceptance/acceptance_db/university_seed.py`。此資料夾仍是 accounting first-adopter compose wrapper；新的跨表冊 bootstrap renderer 是 `src/cli/tools/acceptance/bootstrap_acceptance_db.py`。

Agent 建立全新、不覆蓋既有資料的驗收環境，使用 `core/operations/import-acceptance-db/run.py`，操作契約見該目錄 README。本目錄舊 `run.sh` 會清空既有報表，不應用於非破壞性重跑。

`write-cli-appsettings-local.sh` 會把 CLI local override 寫成：

```text
EnvironmentName = Test
ConnectionStrings:HEIP_Conn_Debug = Server=localhost,14334;Database=IPWEB_ACCOUNTING_IT;User Id=sa;Password=<MSSQL_SA_PASSWORD>;Encrypt=True;TrustServerCertificate=True
ConnectionStrings:HEIP_Conn_Test = Server=localhost,14334;Database=IPWEB_ACCOUNTING_IT;User Id=sa;Password=<MSSQL_SA_PASSWORD>;Encrypt=True;TrustServerCertificate=True
```

CLI 設定解析比照 ImportExcel 的 `appSettings -> connectionStrings` 模式：

- `Debug`：只允許 `json` dry-run，`opendata -> HEIP_Conn_Debug`
- `Test`：允許 `json|mssql`，`opendata -> HEIP_Conn_Test`
- `Production`：允許 `json|mssql`，`opendata -> HEIP_Conn_Production`，實際真實連線請放在 local override，不進 repo

Tracked `appsettings.debug.json` / `appsettings.test.json` / `appsettings.production.json`
只保留 profile shape 與 alias；live connection string 由 local override 提供。

## 重置

只停止容器：

```bash
bash docker/accounting-import-mssql/down.sh
```

停止並移除資料 volume：

```bash
bash docker/accounting-import-mssql/down.sh -v
```

## 初始化內容

- `SYS_B_UNIVERSITY`，`CREATE TABLE` 來源為 `Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_B_UNIVERSITY.md`
- `SSYS_COMBOBOX_LIST`，`CREATE TABLE` 來源為 `Docs/ERD/HEIP_114_PRODUCTION/tables/SSYS_COMBOBOX_LIST.md`
- `OPENDATA_B_SBRD_UNIVERSITY_MTL`，ERD 來源是 view；container 使用從 `Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_B_SBRD_UNIVERSITY_MTL.md` 欄位結構產生的本機 projection table
- ImportExcel 財務匯入對應的 accounting report tables，其 `CREATE TABLE` 來源為 `Docs/ERD/HEIP_114_PRODUCTION/tables/*.md`
- `SIRD_INSTITUTIONAL_EVALUATION`，`CREATE TABLE` 來源為 `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_institutional_evaluation.md`
- `sird_institutional_evaluation_log`，`CREATE TABLE` 來源為 `Docs/DatabasePatches/20260113_sird_institutional_evaluation_cycle3_fix.sql`

資料庫固定使用 `Chinese_Taiwan_Stroke_CI_AS`，與 2026-08-31 唯讀觀察到的 `HEIP_114_PRODUCTION` 一致。既有 volume 若採不同 collation，必須用 `down.sh -v` 移除後重建。

報表與校務評鑑資料表在每次 init 後保持空表。QueryService 支撐表會依 Excel `學校清單` 建立 fake but deterministic university seed。

匯入後可執行 `docker/accounting-import-mssql/sql/91-verify-imported-not-null.sql`，檢查所有 `ACCOUNTING_%` 表中 ERD 定義為 `NOT NULL` 的欄位是否出現 `NULL` 或空字串。

## 校務評鑑 G1 驗收

正式作業入口與完整命令由 [`core/operations/institutional-evaluation-import/README.md`](../../core/operations/institutional-evaluation-import/README.md) 管理。最低驗收順序為：

1. fresh container／volume 初始化，確認校務評鑑主表、log 與 `SEQ_RPT` 為 0；
2. 套用 evidence 專屬的 365 筆舊有效基準 seed；
3. 以 `Test` profile 真正執行 CLI `--target mssql` 新增 100 筆 `ACTIVE=N`；
4. 用 `src/cli/tools/verify_institutional_evaluation_mssql_acceptance.py` 逐列驗證；
5. 在明確交易內執行替換程序並 `ROLLBACK`，驗證交易內 200 筆 audit 與回滾後狀態；
6. 清場、重建基準並完整重跑第二次，確認兩輪 semantic SHA-256 相同；
7. 最終清空並執行 `sql/90-verify.sql`，再移除本容器與專用 volume。

G1 只驗收本機 disposable `Test` 資料庫，不授權 production 寫入，也不得把帳密或連線字串寫入 evidence。
