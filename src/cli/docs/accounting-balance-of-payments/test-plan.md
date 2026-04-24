# ACCOUNTING_BALANCE_OF_PAYMENTS Test Plan

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.1.0 / 2026-04-24: Marked test plan implemented after red-first, green tests, normalized-workbook MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Established GWT and AAA cases for W3 `財2-10` migration.

## GWT Scenarios

- Given a W3 `財2-10` source workbook that matches the approved balance-of-payments report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted `財2-10` workbook, when the user requests a non-writing import, then the system produces one reviewable balance row for each source school row without database side effects.
- Given legacy `財2-10` balance columns, when the report is imported, then the same four financial values are recognized as in the legacy ImportExcel flow.
- Given a report missing school code, year, or a required balance column, when the report is imported, then it is rejected before writeable rows are produced.
- Given accepted rows are committed to the report table, when keys are assigned, then each row receives the legacy report key shape and ordered `RPT_SEQ`.
- Given a normalized workbook has been committed to the report table, when final acceptance runs, then every compared table value and every numeric column total matches the source-derived business data.

## AAA Test Cases

- Arrange a workbook using the current official `財2-10` normalized header vocabulary; Act import without writing; Assert one source row maps to one target row with `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, and `ACCUMULATED_PROFIT_AND_LOSS`.
- Arrange a workbook using a file name that matches accounting legacy naming; Act import; Assert `DATA_SOURCE` resolves to `ACCOUNTING`.
- Arrange a workbook missing `學校代碼`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook missing `累積餘絀`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange amount cells with normalized numeric values; Act import; Assert stored values preserve worksheet business values.
- Arrange a report-key sequence with a known starting point; Act assign report keys; Assert the first assigned key matches the legacy key format.
- Arrange source data and committed table rows for `財2-10`; Act final acceptance; Assert source row count, row values, numeric totals, and sequence position match.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_BALANCE_OF_PAYMENTS` table columns in order.
- DataTable column names must equal the target table columns in order, including `RPT_SEQ`.
- Persistence shape must not include a `YEAR_TYPE` column.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys and bulk insert inside one context transaction.
- Architecture tests must keep accounting pipeline code independent from infrastructure adapters.
