# ACCOUNTING_FINANCIAL_SITUATION Test Plan

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.1.0 / 2026-04-24: Marked test plan implemented after red-first, green tests, dual-sheet MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Established GWT and AAA cases for W2 `財1-6-113` plus `財1-6-114` migration.

## GWT Scenarios

- Given a W2 `財1-6` source workbook that matches the approved financial-situation report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted `財1-6` workbook, when the user requests a non-writing import, then only non-empty business situation items become reviewable rows without database side effects.
- Given a source row with trace explanation text, when the report is imported, then the same source row produces a `TRACE` situation row with `COUNT = 0`.
- Given a source row with business result or comment notes, when the row expands, then every produced situation row carries the same business note values.
- Given a report missing school code, year, audit range, or a required situation column, when the report is imported, then it is rejected before writeable rows are produced.
- Given accepted expanded rows are committed to the report table, when keys are assigned, then each expanded row receives the legacy report key shape, ordered `RPT_SEQ`, and `ACTIVE = T`.
- Given a normalized workbook has been committed to the report table, when final acceptance runs, then every compared table value and every numeric column total matches the source-derived business data.

## AAA Test Cases

- Arrange a workbook using the current official `財1-6` normalized header vocabulary; Act import without writing; Assert only non-empty situation cells expand into rows.
- Arrange a workbook with `建議改進事項`, `收回事項`, and trace explanation; Act import; Assert situation order is `IMPROVE`, `RECOVER`, `TRACE`.
- Arrange a workbook with `結果` and `備註`; Act import; Assert each produced row carries the same business note values.
- Arrange a workbook missing `學校代碼`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook missing `本部持續追蹤改善結果說明`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a report-key sequence with a known starting point; Act assign report keys; Assert the first assigned key matches the legacy key format.
- Arrange source data and committed table rows for `財1-6-113` or `財1-6-114`; Act final acceptance; Assert source row count, expanded row count, row values, numeric totals, and sequence position match.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_FINANCIAL_SITUATION` table columns in order.
- DataTable column names must equal the target table columns in order, including `RPT_SEQ`.
- Nullable text columns must materialize as database nulls, not implicit empty strings.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys and bulk insert inside one context transaction.
- Architecture tests must keep accounting pipeline code independent from infrastructure adapters.
