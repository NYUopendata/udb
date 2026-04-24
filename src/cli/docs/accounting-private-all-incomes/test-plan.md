# ACCOUNTING_PRIVATE_ALL_INCOMES Test Plan

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.1.0 / 2026-04-24: Marked test plan implemented after red-first, green tests, normalized-workbook MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Established GWT and AAA cases for W3 `財2-6` migration.

## GWT Scenarios

- Given a W3 `財2-6` source workbook that matches the approved private all-incomes report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted `財2-6` workbook, when the user requests a non-writing import, then the system produces eight reviewable income rows for each source school row without database side effects.
- Given legacy `財2-6` grouped headers, when the report is imported, then the same income types are recognized as in the legacy ImportExcel flow.
- Given a report missing school code, year, or a required amount/percent column, when the report is imported, then it is rejected before writeable rows are produced.
- Given accepted expanded rows are committed to the report table, when keys are assigned, then each expanded row receives the legacy report key shape and ordered `RPT_SEQ`.
- Given a normalized workbook has been committed to the report table, when final acceptance runs, then every compared expanded table value and every numeric column total matches the source-derived business data.

## AAA Test Cases

- Arrange a workbook using the current official `財2-6` normalized header vocabulary; Act import without writing; Assert one source row expands to `TUITION`, `INDUSTRY`, `GRANTS`, `RECEIVED`, `INTEREST`, `INVEST`, `OTHER`, and `TOTAL`.
- Arrange a workbook using a file name that matches private-school legacy naming; Act import; Assert `YEAR_TYPE` resolves to `SY`.
- Arrange a workbook missing `學校代碼`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook missing one required percent column; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange amount and percent cells with normalized numeric values; Act import; Assert stored values preserve worksheet business values.
- Arrange a report-key sequence with a known starting point; Act assign report keys; Assert the first assigned key matches the legacy key format.
- Arrange source data and committed table rows for `財2-6`; Act final acceptance; Assert source row count, expanded row count, row values, numeric totals, and sequence position match.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_PRIVATE_ALL_INCOMES` table columns in order.
- DataTable column names must equal the target table columns in order, including `RPT_SEQ`.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys and bulk insert inside one context transaction.
- Architecture tests must keep accounting pipeline code independent from infrastructure adapters.
