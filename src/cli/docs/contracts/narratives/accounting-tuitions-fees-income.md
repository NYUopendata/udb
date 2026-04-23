# Contract Narrative: ACCOUNTING_TUITIONS_FEES_INCOME

Document metadata:
- Version: 1.0.0
- Status: approved_for_implementation
- Last updated: 2026-04-23
- Contract binding: `../accounting-tuitions-fees-income.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-23: Established the W1 `財2-2` CLI import narrative.

## Version 1.0.0

This contract covers W1 `財2-2`, the private-school tuition-fees-income-to-total-income ratio report. The CLI migration must preserve the legacy `FrmAccountingTuitionsFeesIncome.cs` behavior while using the same provider-selected persistence pattern established by cash-flow migration.

## Context Bindings

- `finance_statement_2_2` binds to source sheet `財2-2`.
- `accounting-tuitions-fees-income` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingTuitionsFeesIncome.cs` is the legacy behavior source.
- `ACCOUNTING_TUITIONS_FEES_INCOME` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with `學年度`, `學校代碼`, `學雜費收入`, `總收入`, and `學雜費收入占總收入比率%`. Source workbook immutability and data checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Persistence Bindings

The import uses the same provider model as cash flow: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.tuitions_fees_income.persistence`.

## Rule Bindings

`YEAR_TYPE`, `DATA_SOURCE`, school-code normalization, and university-key lookup follow the cash-flow legacy-equivalence rules. Numeric amount parsing accepts legacy accounting tokens. The normalized percent header contains `%`, so percent values are stored without multiplying by 100, matching the legacy `Percent.Parse(value, false)` call.

## Quality Bindings

The first implementation pass must include functional import tests, exact persistence data model shape tests, JSON artifact tests, MSSQL adapter tests, and final source-to-MSSQL acceptance comparing ordered values and numeric sums.

