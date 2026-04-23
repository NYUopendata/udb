# Contract Narrative: ACCOUNTING_RELATED_RATIO

Document metadata:
- Version: 1.0.0
- Status: approved_for_implementation
- Last updated: 2026-04-23
- Contract binding: `../accounting-related-ratio.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-23: Established the W2 `財1-5` CLI import narrative.

## Version 1.0.0

This contract covers W2 `財1-5`, the public-school financial related-ratio report. The CLI migration must preserve `FrmAccountingRelatedRatio.cs` behavior, especially one-source-row to four-ratio-row expansion.

## Context Bindings

- `finance_statement_1_5` binds to source sheet `財1-5`.
- `accounting-public-related-ratio` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingRelatedRatio.cs` is the legacy behavior source.
- `ACCOUNTING_RELATED_RATIO` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, fund name, and four ratio columns. Source workbook immutability and data checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.related_ratio.persistence`.

## Rule Bindings

Each source school row expands into `TotalIncome`, `Debts`, `Quick`, and `CashFlow` rows. Normal percent headers store the numeric value as supplied by the worksheet; legacy `100` headers multiply fractional values by 100. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include row-expansion functional tests, percent parsing tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final source-to-MSSQL acceptance comparing ordered values and numeric sums.
