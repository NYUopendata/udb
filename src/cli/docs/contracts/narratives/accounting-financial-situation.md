# Contract Narrative: ACCOUNTING_FINANCIAL_SITUATION

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Contract binding: `../accounting-financial-situation.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-24: Established and implemented the shared W2 `財1-6-113` plus `財1-6-114` CLI import narrative.

## Version 1.0.0

This contract covers the public-school financial-situation report family in W2. The CLI migration must preserve `FrmAccountingFinancialSituation.cs` behavior, especially variable row expansion and the `TRACE` row shape.

## Context Bindings

- `finance_statement_1_6_113` binds to source sheet `財1-6-113年度查核(已更新至115年3月)`.
- `finance_statement_1_6_114` binds to source sheet `財1-6-114年度查核(已更新至115年3月)`.
- `accounting-public-financial-situation-113` and `accounting-public-financial-situation-114` bind to the normalization config mappings.
- `ImportExcel/OpenData/Financial/FrmAccountingFinancialSituation.cs` is the legacy behavior source.
- `ACCOUNTING_FINANCIAL_SITUATION` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, audit range, six count columns, one trace-explanation column, and comment. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.financial_situation.persistence`.

## Rule Bindings

Each source school row expands only for non-empty situation cells. Expansion order follows the normalized header order and remains `NONE`, `IMPROVE`, `REVISE`, `RECOVER`, `INQUIRY`, `OTHER`, then `TRACE`. `TRACE` stores the source text in `FACTOR` and always writes `COUNT = 0`. This report preserves legacy `ACTIVE = T`, unlike the other completed accounting reports.

## Quality Bindings

The first implementation pass must include variable-row expansion tests, optional result/comment propagation tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums for `RPT_SEQ`, `YEAR`, and `COUNT`.
