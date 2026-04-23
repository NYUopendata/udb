# ACCOUNTING_CASH_FLOWS_STATEMENT Migration PRD

## Context
`FrmAccountingCashFlowsStatement.cs` 將 WinForms 檔案選取、Excel 解析、欄位映射、資料補值、sequence 取得與 SQL 寫入混在同一個表單。這次 migration 先將 `財2-1` 轉為 .NET 10 CLI prototype，目標是讓匯入行為可測、可審查、可用 contract 持續約束。

Source Excel 先經 Python 前處理，不修改原檔，拆出 `財2-1` 為單 sheet 驗收檔。驗收檔只保留一列扁平化標題與資料列，不包含統計說明、備註與資料來源區塊。

## Outcome
- CLI 可讀 normalized `財2-1` xlsx，輸出 `ACCOUNTING_CASH_FLOWS_STATEMENT` dry-run write plan。
- write plan 保留 legacy 主要語意：年度、學校代碼補零、學校可用資金、業務/投資/融資現金流、匯率變動、合計、`HAVE_DATA=Y`、`ACTIVE=N`、`TRX_USER_KEY=Robot`。
- v1 不連正式 DB、不取 sequence、不查 `SYS_B_UNIVERSITY`；以 deterministic temporary key 與 passthrough university key resolver 供驗收。

## Constraints
- 原始 Excel 不得被修改，前處理必須回報 source hash 前後一致。
- 前處理輸出的資料列 cell checksum 必須與 source 資料區一致。
- CLI 匯入失敗時不得產生 write plan。
- specs 只描述行為與規則，不放實作程式碼。
- analyzer 必須限制 data contract immutable 與 stage 經 executor 執行。

## Structure
- Source preprocessing：source workbook -> normalized workbook + manifest + validation report。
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
