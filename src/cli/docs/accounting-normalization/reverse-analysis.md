# Accounting Excel Normalization Reverse Analysis

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.0.0 / 2026-04-23: Documented accounting source workbook inventory, legacy mappings, header observations, and normalization constraints.

## Context
- Source folder: `/home/cys/計畫工作/115/會計處`
- Target legacy area: `ImportExcel/OpenData/Financial`
- Normalization boundary: source Excel is read-only; generated acceptance workbooks live outside the repo.
- Current gap: the first prototype normalizes `財2-1` through a single configured header row. The other accounting workbooks contain single-row headers, multi-row grouped headers, support sheets, and sheets with unlabelled data columns.

## Outcome
- Establish a generic preprocessor contract that can normalize all configured accounting sheets through one contract path.
- Keep sheet-to-import-program traceability explicit, including Chinese sheet names and target legacy form names.
- Classify unsupported/support sheets explicitly instead of silently treating them as imported data.
- Keep column-count mismatch as a deterministic failure with no generated artifacts for the failed mapping.

## Constraints
- No source workbook mutation.
- No code-path branching by sheet name or form name.
- No previous hard-coded fallback header detection.
- Config is the source of truth for filename pattern, sheet name, source header block, output flattened header row, and stop rules.
- Blank trailing cells may be materialized as empty cells up to the configured output width; non-empty overflow beyond configured width is a mismatch.
- Source data values must be preserved byte-for-byte at the cell-text level after normalization.
- Generated workbooks are artifacts, not repository source.

## Structure
- `sourceHeaders`: ordered source header row block used only to locate where data begins.
- `headers`: single flattened output header row used by downstream acceptance/import.
- `stopBefore`: row-leading markers that stop data capture.
- `target`: traceability metadata for legacy import program and table; not used to branch preprocessor behavior.
- `batchResult`: one succeeded/failed item per matched mapping.

## Excel Sheet Inventory

| Source Excel | Sheet | Legacy mapping | Chinese purpose | Header shape | Decision |
| --- | --- | --- | --- | --- | --- |
| `(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx` | `學校清單` | none | 學校清單 | single row | support sheet, not normalized |
| `(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx` | `財2-1` | `FrmAccountingCashFlowsStatement.cs` -> `ACCOUNTING_CASH_FLOWS_STATEMENT` | 私立學校可用資金、本學年現金增減情形 | 2-row grouped | normalize |
| `(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx` | `財2-2` | `FrmAccountingTuitionsFeesIncome.cs` -> `ACCOUNTING_TUITIONS_FEES_INCOME` | 私立學校學雜費收入占總收入比率 | single row | normalize |
| `(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx` | `財2-3` | `FrmAccountingBalanceSheet.cs` -> `ACCOUNTING_BALANCE_SHEET` | 私立學校負債占總資產比率 | single row | normalize |
| `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx` | `學校清單` | none | 學校清單 | single row | support sheet, not normalized |
| `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx` | `財1-4` | `FrmAccountingWebAddress.cs` -> `ACCOUNTING_WEB_ADDRESS` | 國立學校財務報表公告網址 | single row | normalize |
| `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx` | `財1-5` | `FrmAccountingRelatedRatio.cs` -> `ACCOUNTING_RELATED_RATIO` | 國立學校財務相關比率 | single row | normalize |
| `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx` | `財1-6-113年度查核(已更新至115年3月) ` | `FrmAccountingFinancialSituation.cs` -> `ACCOUNTING_FINANCIAL_SITUATION` | 查核國立各校財務狀況結果及追蹤辦理情形 | 3-row grouped | normalize |
| `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx` | `財1-6-114年度查核(已更新至115年3月) ` | `FrmAccountingFinancialSituation.cs` -> `ACCOUNTING_FINANCIAL_SITUATION` | 查核國立各校財務狀況結果及追蹤辦理情形 | 3-row grouped | normalize |
| `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` | `學校清單` | none | 學校清單 | single row | support sheet, not normalized |
| `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` | `財2-4(0130已提供)` | `FrmAccountingWebAddress.cs` -> `ACCOUNTING_WEB_ADDRESS` | 私立學校財務報表公告網址 | single row | normalize |
| `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` | `財2-6` | `FrmAccountingPrivateAllIncomes.cs` -> `ACCOUNTING_PRIVATE_ALL_INCOMES` | 私立學校各項收入情形 | 3-row grouped | normalize |
| `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` | `財2-7` | `FrmAccountingPrivateCurrentExpenditure.cs` -> `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` | 私立學校各項經常支出情形 | 3-row grouped | normalize |
| `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` | `財2-8` | `FrmAccountingPrivateCapitalExpenditure.cs` -> `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE` | 私立學校各項資本支出情形 | 2-row grouped | normalize |
| `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` | `財2-10` | `FrmAccountingBalanceOfPayments.cs` -> balance of payments handler | 私立學校收支餘絀情形表 | 2-row grouped | normalize |
| `財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx` | `114年全部畫面` | `FrmAccountingFinancialSituation.cs` candidate | 委託會計師檢查私立各校財務之結果及追蹤辦理情形 | 3-row grouped with paired result-explanation rows | normalize with declared merged-cell materialization and paired-row merge |
| `財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx` | `尚需追蹤名單1` | `FrmAccountingFinancialSituation.cs` candidate | 尚需追蹤改善名單 | 4-row grouped | normalize |
| `財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx` | `尚需追蹤名單` | none | 彙總清單 | grouped summary | support sheet, not normalized |

## Legacy Header Observations
- Most legacy forms read only the first row of a normalized sheet as `iheaderRow`.
- Existing forms often expect `學校代碼`, while source workbooks use `學校統計處代碼`; normalized headers may use canonical import wording while preserving source cell values.
- `FrmAccountingPrivateAllIncomes.cs` and `FrmAccountingPrivateCurrentExpenditure.cs` rely on category text plus `金額/%` in the flattened header.
- `FrmAccountingFinancialSituation.cs` recognizes audit situation columns by header text containing `未發現重大異常情形`, `建議改進事項(件)`, `更正事項(件)`, `收回事項(件)`, `查明事項(件)`, `其他事項(件)`, and `本部持續追蹤改善結果說明`.
- `財2-9/114年全部畫面` has source data in column K without a visible source header. The normalization config must either preserve it with an explicit configured header or fail deterministically; the proposed v2 config preserves it as `須持續追蹤改善件數`.
