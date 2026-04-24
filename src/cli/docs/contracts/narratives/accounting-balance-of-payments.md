# Contract Narrative: ACCOUNTING_BALANCE_OF_PAYMENTS

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Contract binding: `../accounting-balance-of-payments.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-24: Established the W3 `財2-10` CLI import narrative.

## Version 1.0.0

This contract covers W3 `財2-10`, the private-school balance-of-payments report. The CLI migration must preserve `FrmAccountingBalanceOfPayments.cs` and `ImportAccountingBalanceOfPaymentsHandler.cs` behavior, especially one-source-row to one-target-row mapping, file-name based `DATA_SOURCE`, and direct persistence of the four balance columns.

## Context Bindings

- `finance_statement_2_10` binds to source sheet `財2-10`.
- `accounting-balance-of-payments` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingBalanceOfPayments.cs` and `ImportExcel/OpenDataInputModel/Financial/BalanceOfPayments/Commands/ImportAccountingBalanceOfPaymentsHandler.cs` are the legacy behavior sources.
- `ACCOUNTING_BALANCE_OF_PAYMENTS` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, and four balance columns: `各項收入`, `各項支出`, `本期餘絀`, and `累積餘絀`. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.balance_of_payments.persistence`.

## Rule Bindings

Each source school row maps to one persistence row. `DATA_SOURCE` follows the legacy file-name rule through `DataSource.FromString`; unmatched names resolve to `N/A`. School-code lookup follows the legacy `UniversityInfo.FromString` semantics through the read-only Dapper query service. The legacy DTO exposes `YearType`, but the handler does not use it and the target table has no `YEAR_TYPE` column, so the CLI migration must not synthesize or persist `YEAR_TYPE`.

## Quality Bindings

The first implementation pass must include row-mapping functional tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums for all four balance columns.
