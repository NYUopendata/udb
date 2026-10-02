# Accounting First-Rollout Migration Checklist

Document metadata:
- Version: 1.14.0
- Status: active
- Last updated: 2026-05-20
- Changelog:
  - 1.14.0 / 2026-05-20: Clarified that this checklist is the accounting-first rollout board under the shared report-migration SOP.
  - 1.13.0 / 2026-04-27: Recorded formal production MSSQL insert acceptance for W4 `114年全部畫面`; production repeat-update was intentionally skipped to avoid extra LOG mutation.
  - 1.12.0 / 2026-04-27: Marked W4 `114年全部畫面` as `CLI_DONE` after real normalized-workbook JSON/MSSQL insert acceptance, repeat-import update acceptance, LOG verification, and cleanup evidence.
  - 1.11.0 / 2026-04-27: Updated W4 `114年全部畫面` after paired-row normalization and private CPA audit source-profile implementation; kept it `CLI_PENDING` until DB lookup/MSSQL acceptance is recorded.
  - 1.10.0 / 2026-04-27: Added preprocessor filename policy and data-row preservation gates; recorded that W4 `114年全部畫面` uses declared merged-cell materialization while W4 `尚需追蹤名單1` remains strict row-preserve.
  - 1.9.0 / 2026-04-27: Added importer sign-off gate for schema type, length, nullability, and column-order verification across production contract, Docker schema, DataTable, and persistence data model.
  - 1.8.0 / 2026-04-24: Production MSSQL acceptance verified for W1 `財2-1`, `財2-2`, `財2-3` (102 rows each). Fixed systemic TRX_DATE type mismatch across all persistence classes (production DB uses varchar(19), not datetime). Fixed Python 3.10 dt.UTC compatibility in normalize_accounting_excel.py.
  - 1.7.0 / 2026-04-24: Marked W3 `財2-10` as `CLI_DONE` after balance-of-payments implementation and normalized-workbook MSSQL acceptance.
  - 1.6.0 / 2026-04-24: Marked W3 `財2-8` as `CLI_DONE` after private-capital-expenditure implementation and normalized-workbook MSSQL acceptance.
  - 1.5.0 / 2026-04-24: Marked W3 `財2-7` as `CLI_DONE` after private-current-expenditure implementation and normalized-workbook MSSQL acceptance.
  - 1.4.0 / 2026-04-24: Marked W3 `財2-6` as `CLI_DONE` after private-all-incomes implementation and normalized-workbook MSSQL acceptance.
  - 1.3.0 / 2026-04-24: Marked W2 `財1-6-113` and W2 `財1-6-114` as `CLI_DONE` after shared financial-situation implementation and dual-sheet MSSQL acceptance.
  - 1.2.0 / 2026-04-24: Recorded W1 `財2-1` full normalized-corpus MSSQL acceptance evidence and clarified that checklist-governed CLI imports consume normalized workbooks without changing any sheet status.
  - 1.1.0 / 2026-04-24: Marked W2 `財1-5` as `CLI_DONE` after related-ratio implementation and MSSQL acceptance.
  - 1.0.0 / 2026-04-23: Scanned all sheets from the four accounting source workbooks and established the migration checklist.

## Source Scope

Source folder: `/home/cys/計畫工作/115/會計處`

Machine-readable checklist: `src/cli/docs/shared-workbook-normalization/migration-checklist.yaml`

This checklist is the accounting-first rollout board for the shared SOP in `migration-sop.md`. Later non-accounting series should reuse the same SOP and gates, but keep their own rollout board instead of redefining the process.

| Alias | Source Excel |
| --- | --- |
| W1 | `(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx` |
| W2 | `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx` |
| W3 | `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` |
| W4 | `財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx` |

## Scan Summary

- Workbooks scanned: 4.
- Sheets scanned: 18.
- Report sheets with normalization config: 14.
- Normalization scan result: 14 passed, 0 failed.
- Support-only sheets: 4.
- Source scope does not contain a `財2-5` sheet.

## Status Legend

- `SUPPORT_ONLY`: Reference, lookup, or summary sheet. Do not migrate as a report table importer.
- `NORMALIZATION_READY`: Source sheet can be normalized by `accounting-normalization.headers.json`.
- `CLI_DONE`: CLI parser/persistence path exists for this report.
- `CLI_PENDING`: CLI importer, persistence data model, repository, and acceptance checks still need implementation.
- `DOMAIN_DECISION`: Business/domain meaning must be confirmed before persistence behavior is finalized.

## Sheet Checklist

| Source | Sheet | Physical rows x cols | Data rows | Config id | Legacy target | Migration state | Next action |
| --- | --- | ---: | ---: | --- | --- | --- | --- |
| W1 | `學校清單` | 164 x 6 | - | - | - | `SUPPORT_ONLY` | Use only as university reference/seed evidence. |
| W1 | `財2-1` | 139 x 11 | 102 | `accounting-cash-flows-statement` | `FrmAccountingCashFlowsStatement.cs` -> `ACCOUNTING_CASH_FLOWS_STATEMENT` | `NORMALIZATION_READY`, `CLI_DONE` | Baseline importer completed; full normalized-corpus MSSQL acceptance now recorded with numeric-sum evidence. |
| W1 | `財2-2` | 118 x 8 | 102 | `accounting-tuitions-fees-income` | `FrmAccountingTuitionsFeesIncome.cs` -> `ACCOUNTING_TUITIONS_FEES_INCOME` | `NORMALIZATION_READY`, `CLI_DONE` | Completed with report-specific CLI importer, JSON/MSSQL providers, and source-to-MSSQL numeric acceptance. |
| W1 | `財2-3` | 122 x 8 | 102 | `accounting-balance-sheet` | `FrmAccountingBalanceSheet.cs` -> `ACCOUNTING_BALANCE_SHEET` | `NORMALIZATION_READY`, `CLI_DONE` | CLI migration implemented with JSON/MSSQL providers and source-to-MSSQL numeric-sum acceptance. |
| W2 | `學校清單` | 163 x 5 | - | - | - | `SUPPORT_ONLY` | Use only as university reference/seed evidence. |
| W2 | `財1-4` | 59 x 5 | 46 | `accounting-public-web-address` | `FrmAccountingWebAddress.cs` -> `ACCOUNTING_WEB_ADDRESS` | `NORMALIZATION_READY`, `CLI_DONE` | Completed through shared `web-address import` with W3 `財2-4(0130已提供)`. |
| W2 | `財1-5` | 74 x 9 | 46 | `accounting-public-related-ratio` | `FrmAccountingRelatedRatio.cs` -> `ACCOUNTING_RELATED_RATIO` | `NORMALIZATION_READY`, `CLI_DONE` | Completed with ordered four-row expansion, report-specific persistence, and MSSQL numeric-sum acceptance. |
| W2 | `財1-6-113年度查核(已更新至115年3月) ` | 29 x 14 | 8 | `accounting-public-financial-situation-113` | `FrmAccountingFinancialSituation.cs` -> `ACCOUNTING_FINANCIAL_SITUATION` | `NORMALIZATION_READY`, `CLI_DONE` | Completed through shared public `financial-situation import` with 22 expanded MSSQL-verified rows. |
| W2 | `財1-6-114年度查核(已更新至115年3月) ` | 29 x 14 | 8 | `accounting-public-financial-situation-114` | `FrmAccountingFinancialSituation.cs` -> `ACCOUNTING_FINANCIAL_SITUATION` | `NORMALIZATION_READY`, `CLI_DONE` | Completed through shared public `financial-situation import` with 21 expanded MSSQL-verified rows. |
| W3 | `學校清單` | 163 x 5 | - | - | - | `SUPPORT_ONLY` | Use only as university reference/seed evidence. |
| W3 | `財2-4(0130已提供)` | 113 x 5 | 104 | `accounting-private-web-address` | `FrmAccountingWebAddress.cs` -> `ACCOUNTING_WEB_ADDRESS` | `NORMALIZATION_READY`, `CLI_DONE` | Completed through shared `web-address import` with W2 `財1-4`. |
| W3 | `財2-6` | 117 x 21 | 102 | `accounting-private-all-incomes` | `FrmAccountingPrivateAllIncomes.cs` -> `ACCOUNTING_PRIVATE_ALL_INCOMES` | `NORMALIZATION_READY`, `CLI_DONE` | Completed with ordered eight-row expansion, report-specific persistence, and normalized-workbook MSSQL numeric-sum acceptance. |
| W3 | `財2-7` | 118 x 25 | 102 | `accounting-private-current-expenditure` | `FrmAccountingPrivateCurrentExpenditure.cs` -> `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` | `NORMALIZATION_READY`, `CLI_DONE` | Completed with ordered ten-row expansion, report-specific persistence, and normalized-workbook MSSQL numeric-sum acceptance. |
| W3 | `財2-8` | 114 x 12 | 102 | `accounting-private-capital-expenditure` | `FrmAccountingPrivateCapitalExpenditure.cs` -> `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE` | `NORMALIZATION_READY`, `CLI_DONE` | Completed with ordered seven-row expansion, preserved `LIBEARY` token, and normalized-workbook MSSQL numeric-sum acceptance. |
| W3 | `財2-10` | 117 x 9 | 102 | `accounting-balance-of-payments` | `FrmAccountingBalanceOfPayments.cs` -> `ACCOUNTING_BALANCE_OF_PAYMENTS` | `NORMALIZATION_READY`, `CLI_DONE` | Completed with direct row mapping, preserved omission of `YEAR_TYPE`, and normalized-workbook MSSQL numeric-sum acceptance. |
| W4 | `114年全部畫面` | 96 x 13 | 36 | `accounting-private-cpa-audit-114` | `FrmAccountingFinancialSituation.cs` -> `ACCOUNTING_FINANCIAL_SITUATION` | `NORMALIZATION_READY`, `CLI_DONE` | Completed through shared `financial-situation import`: 36 normalized rows expand to 100 MSSQL rows; test-container insert/update verified row values, LOG rows, numeric sums, and `SEQ_RPT`; formal production insert acceptance also passed. |
| W4 | `尚需追蹤名單1` | 68 x 13 | 44 | `accounting-private-cpa-follow-up-list` | `FrmAccountingFinancialSituation.cs` -> `ACCOUNTING_FINANCIAL_SITUATION` | `NORMALIZATION_READY`, `CLI_PENDING`, `DOMAIN_DECISION` | Domain review completed in `../accounting/financial-situation/follow-up-list-domain-review.md`; do not implement importer until PO confirms standalone, financial-situation amendment, or support-only semantics. |
| W4 | `尚需追蹤名單` | 19 x 6 | - | - | - | `SUPPORT_ONLY` | Keep as summary/reference evidence; do not migrate as a report importer unless PO creates a separate report requirement. |

## Target Table Groups

| Target table | Source sheets | Migration note |
| --- | --- | --- |
| `ACCOUNTING_CASH_FLOWS_STATEMENT` | W1 `財2-1` | Current CLI implementation baseline with full normalized-corpus MSSQL acceptance evidence. |
| `ACCOUNTING_TUITIONS_FEES_INCOME` | W1 `財2-2` | Independent importer. |
| `ACCOUNTING_BALANCE_SHEET` | W1 `財2-3` | Independent importer. |
| `ACCOUNTING_WEB_ADDRESS` | W2 `財1-4`, W3 `財2-4(0130已提供)` | Shared CLI importer implemented. |
| `ACCOUNTING_RELATED_RATIO` | W2 `財1-5` | Independent importer. |
| `ACCOUNTING_FINANCIAL_SITUATION` | W2 `財1-6-113年度查核(已更新至115年3月) `, W2 `財1-6-114年度查核(已更新至115年3月) `, W4 `114年全部畫面`, W4 `尚需追蹤名單1` | Shared persistence target; W2 public variants are implemented with dual-sheet MSSQL acceptance, W4 `114年全部畫面` is implemented with private CPA audit insert/update MSSQL acceptance plus formal production insert acceptance, and W4 `尚需追蹤名單1` still requires domain decision. |
| `ACCOUNTING_PRIVATE_ALL_INCOMES` | W3 `財2-6` | Implemented with grouped amount/% expansion and normalized-workbook MSSQL acceptance evidence. |
| `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` | W3 `財2-7` | Implemented with grouped amount/% expansion and normalized-workbook MSSQL acceptance evidence. |
| `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE` | W3 `財2-8` | Implemented with ordered capital-expenditure expansion and normalized-workbook MSSQL acceptance evidence. |
| `ACCOUNTING_BALANCE_OF_PAYMENTS` | W3 `財2-10` | Implemented with direct row mapping and normalized-workbook MSSQL acceptance evidence. |

## Migration Gates Per Report Sheet

For every `CLI_PENDING` report sheet:

- [ ] Contract entry exists and remains machine-readable.
- [ ] Legacy form/table equivalence is reviewed.
- [ ] Source headers and normalized headers are locked.
- [ ] Normalized output filename policy is locked in mapping config as fixed prefix plus report name.
- [ ] Data-row preservation policy is locked; any data-row transform is declared in mapping config and appears in the validation manifest.
- [ ] Read-from-xlsx DTO is created as a readonly data structure.
- [ ] Business/domain model is created or reused without mixing DTO/data model concerns.
- [ ] Persistence data model mirrors database columns.
- [ ] Schema type/length/nullability and column order are verified across production contract, Docker MSSQL schema, DataTable materialization, and persistence data model.
- [ ] Dapper repository or JSON writer implements the shared writer interface.
- [ ] Context transaction and bulk insert behavior is covered.
- [ ] Dry-run path reads `UNIVERSITY_KEY` but does not write.
- [ ] Acceptance compares row counts and numeric column sums against the normalized workbook consumed by the CLI through Python evidence.
