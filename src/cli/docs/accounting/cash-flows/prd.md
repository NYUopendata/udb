# ACCOUNTING_CASH_FLOWS_STATEMENT Migration PRD

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.1.0 / 2026-04-23: Added config-driven preprocessing scope, optional read-only university lookup, shared domain boundary, and lookup failure constraints.
  - 1.0.0 / 2026-04-23: Established the initial 財2-1 dry-run import PRD.

## Context
`FrmAccountingCashFlowsStatement.cs` 將 WinForms 檔案選取、Excel 解析、欄位映射、資料補值、sequence 取得與 SQL 寫入混在同一個表單。這次 migration 先將 `財2-1` 轉為 .NET 10 CLI prototype，目標是讓匯入行為可測、可審查、可用 contract 持續約束。

Source Excel 先經 Python 前處理，不修改原檔，並由 JSON config 宣告「檔名 pattern、sheet、扁平化標題陣列」。目前 mapping 先覆蓋 `財2-1`，輸出單 sheet 驗收檔；驗收檔只保留一列 configured header 與資料列，不包含統計說明、備註與資料來源區塊。

## Outcome
- CLI 可讀 normalized `財2-1` xlsx，輸出 `ACCOUNTING_CASH_FLOWS_STATEMENT` dry-run write plan。
- write plan 保留 legacy 主要語意：年度、學校代碼補零、學校可用資金、業務/投資/融資現金流、匯率變動、合計、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`。
- v1 不連正式 DB、不取 sequence；預設以 deterministic temporary key 與 passthrough university key resolver 供驗收。
- 可選 `--university-lookup dapper` 只讀 `SYS_B_UNIVERSITY` 相關 lookup，以 readonly DTO 載入後建立 resolver；缺連線或查無 current university 時失敗且不產 write plan。

## Constraints
- 原始 Excel 不得被修改，前處理必須回報 source hash 前後一致。
- 前處理輸出的資料列 cell checksum 必須與 source 資料區一致。
- 前處理欄位數與 config header 數量不合時，該 mapping 必須跳過、不產 artifacts，並在 batch result 歸類為失敗。
- CLI 匯入失敗時不得產生 write plan。
- DB lookup 只能透過 Dapper read-only QueryService，所有讀取結果必須先落在 readonly DTO。
- specs 只描述行為與規則，不放實作程式碼。
- analyzer 必須限制 data contract immutable 與 stage 經 executor 執行。

## Structure
- Source preprocessing：source workbook + normalization config -> batch result + normalized workbook + manifest + validation report。
- Shared domain：全域 report/import value object 放在 `IP.Report.Domain`，不得依賴 QueryService 或 DB。
- QueryService：CLI 專案內的 Dapper adapter，透過 `appsettings.json` / `appsettings.local.json` 讀取 `ConnectionStrings:Opendata`。
- Contract first：PRD + machine contract + narrative。
- Typed pipeline：ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult。
- Tests：unit、functional、integration、analyzer 四層。

## Review Gates
- PO review：通過。v1 驗收聚焦在財2-1 dry-run write plan，不含正式 DB 寫入。
- System architecture review：通過。DB 與 university lookup 以 interface 隔離，v1 使用 passthrough。
- QA planner review：通過。測試涵蓋 known contract drift、header alias、資料一致性、invalid input halt。
- Implementation review 1：legacy 等價性。
- Implementation review 2：typed pipeline/analyzer boundary。
- Implementation review 3：security/data integrity/test coverage。
- Implementation review 4：generic preprocessor contract/no dual path。
