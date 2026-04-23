# Contract Narrative: ACCOUNTING_BALANCE_SHEET

Document metadata:
- Version: 1.0.0
- Status: approved_for_implementation
- Last updated: 2026-04-23
- Contract binding: `../accounting-balance-sheet.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-23: Established the W1 `財2-3` CLI import narrative.

## Version 1.0.0

This contract covers W1 `財2-3`, the private-school liabilities-to-assets ratio report. The CLI migration must preserve `FrmAccountingBalanceSheet.cs` behavior while using the existing provider-selected persistence pattern.

## Context Bindings

- `finance_statement_2_3` binds to source sheet `財2-3`.
- `accounting-balance-sheet` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingBalanceSheet.cs` is the legacy behavior source.
- `ACCOUNTING_BALANCE_SHEET` is the target table.

## Rule Bindings

`YEAR_TYPE`, `DATA_SOURCE`, school-code normalization, and university-key lookup follow the established legacy-equivalence rules. The normalized percent header contains `%`, so percent values are stored without multiplying by 100; the legacy non-`%` header multiplies fractional values by 100.

