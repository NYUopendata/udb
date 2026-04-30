# Accounting Test DB Narrative

Document metadata:
- Version: 1.4.2
- Status: implemented
- Last updated: 2026-04-30
- Contract binding: `../accounting-test-db.contract.yaml`
- Changelog:
  - 1.4.2 / 2026-04-30: Added `ACCOUNTING_FINANCIAL_SITUATION_LOG` as a documented SSOT entry in `ACCOUNTING_FINANCIAL_SITUATION.md`.
  - 1.4.1 / 2026-04-30: Added `ACCOUNTING_FINANCIAL_RATIO` to the ERD-backed accounting schema list because HEIP marks it IN_USE.
  - 1.4.0 / 2026-04-30: Replaced hand-written QueryService support DDL with schema generated from `Docs/ERD/HEIP_114_PRODUCTION`; the view-only lookup source is materialized as a local projection table.
  - 1.3.0 / 2026-04-30: Replaced hand-written accounting DDL with schema generated from `Docs/ERD/HEIP_114_PRODUCTION/tables`.
  - 1.2.0 / 2026-04-23: Replaced local SQL Server sequence binding with legacy `SYS_SEQ` table semantics.
  - 1.1.0 / 2026-04-23: Added local key source for persistence integration.
  - 1.0.0 / 2026-04-23: Added Docker MSSQL accounting import bootstrap.

## Version 1.0.0

建立 CLI accounting import 的本機 SQL Server 測試資料庫契約。這份 Markdown 承擔說明責任；YAML 只保留工具可解析的 runtime、seed、schema 與 verification 資料。

## Version 1.1.0

新增 persistence integration 所需的 `SEQ_RPT` local sequence/stub 與 verification binding。這只服務 CLI 本機整合測試；正式環境仍可用同一 key allocator interface 替換成 legacy SysSeq。

## Version 1.2.0

本機測試資料庫的 key source 改為 `SYS_SEQ` table，並 seed `ID = SEQ_RPT`、`NOW_VALUE = 0`。這讓 Docker acceptance 使用與 ImportExcel `SysSequenceService` 相同的資料來源與 12 碼 hex key 行為。

## Version 1.3.0

Accounting report table schema is no longer hand-maintained in `docker/accounting-import-mssql/sql/02-accounting-schema.sql`. `run.sh` renders `docker/accounting-import-mssql/.local/generated/02-accounting-schema.sql` from `Docs/ERD/HEIP_114_PRODUCTION/tables/*.md` before container initialization. The tracked `02-accounting-schema.sql` is a sentinel that fails fast if someone uses the old DDL path directly.

After imports commit rows, `docker/accounting-import-mssql/sql/91-verify-imported-not-null.sql` can be run to scan every `ACCOUNTING_%` table and report NOT NULL columns that contain NULL or blank text values.

## Version 1.4.0

QueryService support schema is no longer hand-maintained in `docker/accounting-import-mssql/sql/01-queryservice-schema.sql`. `run.sh` renders `docker/accounting-import-mssql/.local/generated/01-queryservice-schema.sql` before container initialization.

`SSYS_COMBOBOX_LIST` and `SYS_B_UNIVERSITY` use the exact `CREATE TABLE` blocks from `Docs/ERD/HEIP_114_PRODUCTION/tables`. `OPENDATA_B_SBRD_UNIVERSITY_MTL` is recorded in ERD as a view, so the container creates a local projection table from the view schema under `Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_B_SBRD_UNIVERSITY_MTL.md`; this keeps the local Dapper lookup runnable without claiming that the view is a base table.

## Version 1.4.1

`ACCOUNTING_FINANCIAL_RATIO` is included in the generated accounting schema because `Docs/ERD/HEIP_114_PRODUCTION/checklist.md` marks it as an IN_USE ImportExcel accounting table and `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_FINANCIAL_RATIO.md` provides its `CREATE TABLE` block.

## Version 1.4.2

`ACCOUNTING_FINANCIAL_SITUATION_LOG` no longer depends on code-only schema derivation. Its table schema and `CREATE TABLE` block are documented in the same SSOT file as the source table: `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_FINANCIAL_SITUATION.md`. The Docker schema generator reads that LOG `CREATE TABLE` block directly.

## Runtime Bindings

測試環境採兩個容器：SQL Server 長駐，初始化 runner 短生命週期執行後退出。SQL Server image 使用 Microsoft 官方 2022 Linux container，並透過 compose memory limit、memory reservation、shared memory、`MSSQL_MEMORY_LIMIT_MB` 限制本機資源使用。

## Seed Bindings

`UniversityInfo` seed 來自會計處 Excel 的 `學校清單` sheet。來源欄位固定為 `設立別 / 學校類別 / 學校代碼 / 學校名稱`。學校代碼正規化規則與 CLI domain `UniversityCode` 保持一致：純數字補左側 0 到 4 碼，非純數字維持原樣。

多本 Excel 若出現同一學校代碼但名稱或分類不同，採用使用者指定的「最新覆蓋」策略。generator 依檔案修改時間與檔名排序，後處理來源會覆蓋先前來源，衝突紀錄輸出到本機 `.local/generated/university-seed-report.json`。

## Schema Bindings

QueryService schema 只包含 `DapperUniversityQueryService` 查詢實際需要的三張支撐表。`SSYS_COMBOBOX_LIST` 與 `SYS_B_UNIVERSITY` 的 DDL source 是 `Docs/ERD/HEIP_114_PRODUCTION/tables` 中的 `CREATE TABLE` block；`OPENDATA_B_SBRD_UNIVERSITY_MTL` 在 HEIP ERD 是 view，因此本機 container 只依 view 欄位結構建立 projection table 供 seed 與 lookup 使用。

報表 schema 的 DDL source 是 `Docs/ERD/HEIP_114_PRODUCTION/tables` 中每張表冊的 `CREATE TABLE` block；CLI/ImportExcel 來源只用來決定本機 container 要納入哪些 accounting target tables。`ACCOUNTING_FINANCIAL_SITUATION_LOG` 的 SSOT 與 `ACCOUNTING_FINANCIAL_SITUATION` 放在同一份 ERD 文件中。

報表資料表初始化後必須為空，避免假資料污染後續整合測試的寫入行為；目前 seed QueryService legacy lookup 會讀取的學校基本資料，combo list 與 current state 則保留給其他查詢測試使用。

`SYS_SEQ` / `SEQ_RPT` 是 cash-flow MSSQL persistence smoke test 的本機 key source。初始化清空報表資料時也要重置 `NOW_VALUE`，讓測試資料可重跑且 deterministic。

## Verification Bindings

初始化最後執行 SQL verification：檢查必要資料表存在、QueryService legacy lookup 可取得 university rows、所有 accounting report tables row count 為 0，並確認關鍵 ERD 欄位如 `SSYS_COMBOBOX_LIST.COMBOBOX_KEY`、`SYS_B_UNIVERSITY.UNIVERSITY_SERIAL_KEY`、`OPENDATA_B_SBRD_UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY`、`ACCOUNTING_FINANCIAL_SITUATION.YEAR` 與 `ACCOUNTING_CASH_FLOWS_STATEMENT.RPT_SEQ` 是 NOT NULL。CLI smoke test 使用預設 legacy lookup 驗證 CLI 能透過 `ConnectionStrings:Opendata` 走 Dapper resolver。

Persistence smoke test 會另外驗證 cash-flow table insert 與 rollback 行為：成功路徑應寫入指定 row count，失敗路徑不得留下 partial rows。
