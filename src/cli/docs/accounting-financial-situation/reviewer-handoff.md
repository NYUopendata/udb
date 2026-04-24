# FinancialSituation Upsert Reviewer Handoff

**目標分支**：`feature/accounting-cash-flows-cli-prototype`  
**批次範圍**：`ACCOUNTING_FINANCIAL_SITUATION` upsert amendment  
**狀態**：ready for review  
**日期**：2026-04-24

---

## 1. 審查目的

本批次將 `financial-situation import` 的 MSSQL persistence 從 **pure insert** 擴充為：

- `113` 既有資料：依 `(YEAR, UNIVERSITY_KEY, AUDIT_RANGE, SITUATION)` 走 **update**
- `114` 新資料：維持 **insert**
- update 前先將舊版本寫入 `ACCOUNTING_FINANCIAL_SITUATION_LOG`
- `FinancialSituationPersistenceResult` 額外回報：
  - `InsertedRowCount`
  - `UpdatedRowCount`

這一批不改 importer pipeline 的 business rules、header parsing、row expansion、dry-run/json provider；變更集中在 **persistence contract / MSSQL adapter / verifier / test DB schema**。

---

## 2. 建議審查順序

1. 契約與證據
   - [accounting-financial-situation-persistence.contract.yaml](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/docs/contracts/accounting-financial-situation-persistence.contract.yaml)
   - [accounting-financial-situation-persistence.md](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/docs/contracts/narratives/accounting-financial-situation-persistence.md)
   - [migration-contract-review.md](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/docs/accounting-financial-situation/migration-contract-review.md)
   - [test-plan.md](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/docs/accounting-financial-situation/test-plan.md)
   - [acceptance-report.md](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/docs/accounting-financial-situation/acceptance-report.md)

2. 核心實作
   - [FinancialSituationContracts.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/src/IPWeb.AccountingImport.Contracts/Accounting/FinancialSituationContracts.cs)
   - [IFinancialSituationQueryService.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/src/IPWeb.AccountingImport.Cli/Queries/IFinancialSituationQueryService.cs)
   - [SqlFinancialSituationQueryService.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/src/IPWeb.AccountingImport.Cli/Queries/SqlFinancialSituationQueryService.cs)
   - [SqlFinancialSituationPersistence.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlFinancialSituationPersistence.cs)
   - [FinancialSituationLogDataModel.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/FinancialSituationLogDataModel.cs)
   - [FinancialSituationLogDataTable.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/FinancialSituationLogDataTable.cs)
   - [FinancialSituationCommand.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/FinancialSituationCommand.cs)

3. 測試與驗收工具
   - [FinancialSituationPersistenceTests.cs](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/tests/IPWeb.AccountingImport.UnitTests/FinancialSituationPersistenceTests.cs)
   - [verify_financial_situation_mssql_acceptance.py](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/tools/verify_financial_situation_mssql_acceptance.py)
   - [02-accounting-schema.sql](/home/cys/mnt/e/work/repos/IP_Web.Git/docker/accounting-import-mssql/sql/02-accounting-schema.sql)
   - [04-clear-report-tables.sql](/home/cys/mnt/e/work/repos/IP_Web.Git/docker/accounting-import-mssql/sql/04-clear-report-tables.sql)

---

## 3. 這批實際改了什麼

### 3.1 Contracts

- 新增 `FinancialSituationExistingRecord`
- `FinancialSituationPersistenceResult` 增加：
  - `InsertedRowCount`
  - `UpdatedRowCount`
- persistence contract 升到 `1.1.0`
- 把 `ACCOUNTING_FINANCIAL_SITUATION_LOG`、match key、update path、insert-only sequence allocation 都寫進契約

### 3.2 MSSQL persistence

- 新增 read-only query port：`IFinancialSituationQueryService`
- Dapper adapter：`SqlFinancialSituationQueryService`
- `SqlFinancialSituationPersistence` 分流：
  - unmatched -> insert
  - matched -> log snapshot + in-place update
- update 僅更新：
  - `RESULT`
  - `COMMENT`
  - `FINANCIAL_SITUATION_SERIAL_KEY = existing + 1`
  - `TRX_DATE`
- update 不重新配 `FINANCIAL_SITUATION_KEY`
- `SEQ_RPT` 只對 insert rows 配發

### 3.3 Test DB / verifier

- docker test DB 新增 `ACCOUNTING_FINANCIAL_SITUATION_LOG`
- clear script 增加 LOG table cleanup
- verifier 升到 dual-mode：
  - `insert`
  - `update`
- update mode 會檢查：
  - main rows count
  - log rows count
  - numeric sums
  - `SEQ_RPT` 不前進
  - main serial key 與 log serial key

---

## 4. Reviewer 應特別看什麼

### A. 等價性

1. match key 是否就是：
   - `YEAR`
   - `UNIVERSITY_KEY`
   - `AUDIT_RANGE`
   - `SITUATION`
2. update 路徑是否真的沒有重新配 key
3. update 是否只改 `RESULT` / `COMMENT` / `TRX_DATE` / serial
4. `ACTIVE` 是否在 main / log 都保持 `T`

### B. 資料完整性

1. log snapshot 是否保留舊 serial
2. log row 是否保留舊 business values，而不是新值
3. mixed insert/update 是否仍在單一 transaction 內完成
4. insert rows 的 `SEQ_RPT` 配發數量是否只等於 insert count

### C. 架構方向

1. importer pipeline 沒有新增對 infrastructure adapter 的依賴
2. query 仍是 read-only adapter
3. Contracts 沒反向依賴 Cli

### D. 驗收工具

1. verifier 的 `update` mode 是否只要求：
   - main table row values
   - log row count / serial / non-empty key / non-empty `LOG_DATE`
   - `SEQ_RPT` 不增加
2. verifier 的 `insert` mode 是否維持原本 insert 規則

---

## 5. 已完成證據

### Red-first

先加 upsert tests 後，編譯紅在缺：

- `IFinancialSituationQueryService`
- `FinancialSituationExistingRecord`
- `FinancialSituationLogDataModel`
- `FinancialSituationLogDataTable`
- persistence result counts

### Green

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

結果：

- Analyzer: `5`
- Architecture: `4`
- Functional: `43`
- Integration: `4`
- Unit: `107`
- Total: `163 passed`

另外：

```bash
python3 -m py_compile src/cli/tools/verify_financial_situation_mssql_acceptance.py
```

通過。

### MSSQL acceptance

#### `113` update mode

流程：

1. 先 bootstrap import 一次，建立 22 筆既有資料
2. 再第二次 import 同一份 normalized workbook
3. verifier 以 `--mode update` 驗證

結果：

- main rows: `22`
- log rows: `22`
- `InsertedRowCount = 0`
- `UpdatedRowCount = 22`
- `SEQ_RPT` 維持 `22`
- numeric sums matched:
  - `RPT_SEQ = 231`
  - `YEAR = 2486`
  - `COUNT = 65`

#### `114` insert mode

流程：

1. reset test DB
2. import `財1-6-114`
3. verifier 以 `--mode insert` 驗證

結果：

- main rows: `21`
- log rows: `0`
- `InsertedRowCount = 21`
- `UpdatedRowCount = 0`
- `SEQ_RPT = 21`
- numeric sums matched:
  - `RPT_SEQ = 210`
  - `YEAR = 2394`
  - `COUNT = 61`

### Cleanup

驗收後已重新執行：

```bash
docker/accounting-import-mssql/run.sh
```

目前 test DB 狀態：

- `ACCOUNTING_FINANCIAL_SITUATION = 0 rows`
- `ACCOUNTING_FINANCIAL_SITUATION_LOG = 0 rows`
- `SYS_SEQ.SEQ_RPT = 0`

---

## 6. Reviewer 目前不需要處理的事

- 不需要 review raw Excel preprocessing
- 不需要 review `financial-situation` importer 的 row expansion，本批沒改 business rules
- 不需要 review W4 private variants，這批沒有碰
- 不需要 review production DB readiness，這批 acceptance 全部在 docker test DB

---

## 7. 舊 handoff 說明

[upsert-handoff.md](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/docs/accounting-financial-situation/upsert-handoff.md) 是**實作前 handoff / 需求拆解稿**。  
review 請以本檔和 contract / acceptance evidence 為主，不要再把舊 handoff 當成目前實作狀態。
