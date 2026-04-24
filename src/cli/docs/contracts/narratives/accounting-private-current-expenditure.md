# Contract Narrative: ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Contract binding: `../accounting-private-current-expenditure.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-24: Established the W3 `財2-7` CLI import narrative.

## Version 1.0.0

This contract covers W3 `財2-7`, the private-school current-expenditure report. The CLI migration must preserve `FrmAccountingPrivateCurrentExpenditure.cs` behavior, especially one-source-row to ten-expenditure-row expansion and file-name based `YEAR_TYPE`.

## Context Bindings

- `finance_statement_2_7` binds to source sheet `財2-7`.
- `accounting-private-current-expenditure` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingPrivateCurrentExpenditure.cs` is the legacy behavior source.
- `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, and ten expenditure amount/percent pairs. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.private_current_expenditure.persistence`.

## Rule Bindings

Each source school row expands into `PERSONNEL`, `AGENCY`, `DEPRECIATION`, `SCHOLARSHIP`, `SUBSIDIZE`, `MAINTENANCE`, `INTEREST_EXPENSE`, `INVESTMENT_LOSS`, `OTHER`, and `TOTAL` rows. `YEAR_TYPE` follows the legacy file-name rule: private-school files resolve to `SY`, unmatched names resolve to `N/A`. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include row-expansion functional tests, amount/percent parsing tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums.
