# Accounting Cash Flows Persistence Narrative

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-04-30
- Contract binding: `../accounting-cash-flows-persistence.contract.yaml`
- Changelog:
  - 1.3.0 / 2026-04-30: Bound `RPT_SEQ` as the first persistence data-model column from the HEIP ERD DDL.
  - 1.2.0 / 2026-04-23: Added source XLSX to MSSQL acceptance verification for row values and numeric sums.
  - 1.1.0 / 2026-04-23: Bound `CASH_FLOWS_KEY` to legacy SysSequenceService key formatting and interface usage.
  - 1.0.1 / 2026-04-23: Bound `CashFlowsStatementDataModel` public constructor parameters to exact `ACCOUNTING_CASH_FLOWS_STATEMENT` column names.
  - 1.0.0 / 2026-04-23: Added report-specific JSON and MSSQL persistence behavior.

## Version 1.3.0

`Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_CASH_FLOWS_STATEMENT.md` is the DDL source for container schema generation. The table includes `RPT_SEQ INT NOT NULL` as the first column, so `CashFlowsStatementDataModel`, `CashFlowsStatementDataTable`, MSSQL persistence, and acceptance comparisons must carry `RPT_SEQ` instead of relying on the previous hand-written container DDL.

## Version 1.2.0

MSSQL 驗收不能只看資料表筆數。驗收工具必須重新讀取來源 XLSX 的 `財2-1` sheet，套用與 CLI 相同的 header alias、年度、學校代碼、金額、`YEAR_TYPE`、`DATA_SOURCE` 規則，再以 `CASH_FLOWS_KEY`、`CASH_FLOWS_SERIAL_KEY` 排序後逐列比對資料庫欄位。

需要逐列比對的欄位包含 key、serial、年度、年度類型、資料來源、學校 key、六個金額欄位，以及 `HAVE_DATA`、`ACTIVE`、`TRX_USER_KEY`、`TRX_USER_SERIAL_KEY`。`TRX_DATE` 是匯入時間，不與來源檔比對。

六個數字欄位 `AVAILABLE_FUNDS`、`BUSINESS`、`INVESTMENT`、`FINANCING`、`REMITTANCE_SPREAD`、`TOTAL` 必須另外做來源總和與資料庫總和比對。這個 gate 用來避免只通過 row count，但實際數字被位移、截斷、格式轉換錯誤或欄位映射錯誤。

## Version 1.1.0

`CASH_FLOWS_KEY` must be supplied by the SysSequenceService interface using the legacy `GetsysKey("SEQ_RPT", count)` behavior. For example, a current value of `0` yields `000000000001`. The persistence adapter may use Dapper internally, but the observable key values must remain equivalent to ImportExcel.

## Version 1.0.1

`CashFlowsStatementDataModel` is the persistence data model, so its public constructor parameters are part of the database contract. They must use the exact `ACCOUNTING_CASH_FLOWS_STATEMENT` column names, including `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY`; application-style aliases such as `TransactionDate` or `TransactionUserKey` are not valid in this model.

## Version 1.0.0

新增 `ACCOUNTING_CASH_FLOWS_STATEMENT` 的 report-specific persistence contract。這份 contract 把 cash-flow write plan 映射到獨立 persistence data model，避免 XLSX DTO、business/domain model、DB data model 混用。

## Data Model Bindings

`CashFlowsStatementDataModel` 的 public 欄位名稱必須與 ImportExcel 寫入 `ACCOUNTING_CASH_FLOWS_STATEMENT` 的資料表欄位完全一致，不得自行改成 application 命名。欄位順序從 `RPT_SEQ` 開始，接著才是 `CASH_FLOWS_KEY` 與 `CASH_FLOWS_SERIAL_KEY`。`CASH_FLOWS_KEY` 由 key allocator 配置，`CASH_FLOWS_SERIAL_KEY` 固定為 1；`RPT_SEQ` 由 write-plan row index 帶入，`HAVE_DATA`、`ACTIVE`、`TRX_USER_KEY`、`TRX_USER_SERIAL_KEY` 沿用既有 write-plan 固定值。

## Adapter Bindings

JSON adapter 寫出 artifact，stdout 只回 summary。MSSQL adapter 使用 transaction 與 bulk insert 寫入 `ACCOUNTING_CASH_FLOWS_STATEMENT`。每個報表要有自己的 persistence adapter；共用 infrastructure 只提供 context、transaction、bulk 與 key allocation 能力。

## Acceptance Bindings

`verify_cash_flows_mssql_acceptance.py` 是 MSSQL acceptance 的機械化驗收工具。它直接讀來源 XLSX，不讀 CLI 輸出的 JSON artifact，避免驗收只是在比對同一條程式路徑的結果。工具輸出 `ipweb.accounting.cash-flows.mssql-acceptance.v1` JSON，`success=false` 時會列出 row count、cell、numeric sum 或 `SYS_SEQ` mismatch。
