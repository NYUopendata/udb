# ACCOUNTING_CASH_FLOWS_STATEMENT Migration PRD

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-10-06
- Changelog:
  - 2026-10-06: 校正現行學校查詢說明，對齊已核准的 shared.university_lookup 3.0.0；不變更 runtime。
  - 2.0.0 / 2026-10-02: Bind current provider and single-query-service behavior; preserve initial prototype context as history.
  - 1.1.0 / 2026-04-23: Added config-driven preprocessing scope, optional read-only university lookup, shared domain boundary, and lookup failure constraints.
  - 1.0.0 / 2026-04-23: Established the initial 財2-1 dry-run import PRD.

## Context
`FrmAccountingCashFlowsStatement.cs` 將 WinForms 檔案選取、Excel 解析、欄位映射、資料補值、sequence 取得與 SQL 寫入混在同一個表單。這次 migration 先將 `財2-1` 轉為 .NET 10 CLI prototype，目標是讓匯入行為可測、可審查、可用 contract 持續約束。

Source Excel 先經 Python 前處理，不修改原檔，並由 JSON config 宣告「檔名 pattern、sheet、扁平化標題陣列」。目前 mapping 先覆蓋 `財2-1`，輸出單 sheet 驗收檔；驗收檔只保留一列 configured header 與資料列，不包含統計說明、備註與資料來源區塊。

## Outcome
- CLI讀normalized `財2-1` xlsx，依明示target輸出JSON artifact或MSSQL寫入，stdout輸出summary。
- write plan 保留 legacy 主要語意：年度、學校代碼補零、學校可用資金、業務/投資/融資現金流、匯率變動、合計、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`。
- JSON／dry-run仍查學校，MSSQL由交易內SEQ_RPT配號。不存在passthrough公開模式。
- 學校查詢遵循 [shared.university_lookup 3.0.0](../../contracts/shared-university-lookup.contract.yaml)：保留既有四字元匹配、ACTIVE=Y、IS_OLD 為 NULL 或非 Y、DISTINCT key/name 與唯一候選拒絕；不以 CURRENT／state 限制來源 master，Closed、Reorganized 或無 state 的合格來源仍回傳來源 key。不存在可選策略，`--university-lookup` 依 runtime2.0 拒絕。無匹配沿既有報表 empty-key 處理，不自行改為新業務錯誤。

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

## Historical Review Gates — initial prototype
- PO review：通過。v1 驗收聚焦在財2-1 dry-run write plan，不含正式 DB 寫入。
- System architecture review：通過。DB 與 university lookup 以 interface 隔離，v1 使用 passthrough。
- QA planner review：通過。測試涵蓋 known contract drift、header alias、資料一致性、invalid input halt。
- Implementation review 1：legacy 等價性。
- Implementation review 2：typed pipeline/analyzer boundary。
- Implementation review 3：security/data integrity/test coverage。
- Implementation review 4：generic preprocessor contract/no dual path。
