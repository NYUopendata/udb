# Contract Narrative: ACCOUNTING_BALANCE_SHEET

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-04-29
- Contract binding: `../accounting-balance-sheet.contract.yaml`
- Changelog:
  - 1.3.0 / 2026-04-29: Replaced balance-sheet Seed adapter wrappers with direct Seed stage interfaces.
  - 1.2.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W1 `財2-3`.
  - 1.1.0 / 2026-04-23: Accepted spreadsheet numeric percent tokens that normalize to exponent notation while preserving the business percent value.
  - 1.0.0 / 2026-04-23: Established the W1 `財2-3` CLI import narrative.

## Version 1.3.0

`balance-sheet import` is the third direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `BalanceSheetSeedPipeline` binds `BalanceSheetReadSourceStage`, `BalanceSheetValidateStage`, `BalanceSheetApplyBusinessRulesStage`, `BalanceSheetShapeTargetStage`, `BalanceSheetPrepareWriteStage`, `BalanceSheetCommitStage`, and `BalanceSheetProjectResultStage` without `BalanceSheetSeed*Stage` adapter wrappers.

This is a runtime-binding change only. W1 `財2-3` source interpretation, target table, amount and percent parsing, write-plan shape, JSON/MSSQL provider behavior, and public CLI outcome remain unchanged.

## Version 1.2.0

This amendment moves W1 `財2-3` orchestration to `Infrastructure.Seed.DataPipeline` adapter mode through the shared accounting Seed support helper. Existing report stages remain the behavior source for header validation, one-source-row to one-target-row mapping, amount and percent parsing, write-plan shaping, persistence, and public CLI outcome projection.

The observable contract is backward compatible: successful imports still report the same table name, source/prepared row counts, persistence summary, issues, and seven public `StageTrace` names. Seed owns ordered execution and halt-on-first-failed-stage behavior.

## Version 1.1.0

Implementation alignment found that the normalized workbook can preserve spreadsheet numeric values using exponent notation. The import accepts that numeric token shape for the percent field and stores the same business value under the normalized `%` header rule.

## Version 1.0.0

This contract covers W1 `財2-3`, the private-school liabilities-to-assets ratio report. The CLI migration must preserve `FrmAccountingBalanceSheet.cs` behavior while using the existing provider-selected persistence pattern.

## Context Bindings

- `finance_statement_2_3` binds to source sheet `財2-3`.
- `accounting-balance-sheet` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingBalanceSheet.cs` is the legacy behavior source.
- `ACCOUNTING_BALANCE_SHEET` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with `學年度`, `學校代碼`, `負債金額`, `資產金額`, and `負債占資產比率%`. Source workbook immutability and data checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `BalanceSheetSeed*Stage` adapter wrappers, successful stage trace order, and missing `資產金額` header halt after `ReadSource`.

## Persistence Bindings

The import uses the same provider model as cash flow: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.balance_sheet.persistence`.

## Rule Bindings

`YEAR_TYPE`, `DATA_SOURCE`, school-code normalization, and university-key lookup follow the established legacy-equivalence rules. The normalized percent header contains `%`, so percent values are stored without multiplying by 100; the legacy non-`%` header multiplies fractional values by 100.

## Quality Bindings

The implementation pass includes functional import tests, exact persistence data model shape tests, command guard tests, MSSQL adapter coverage through acceptance, and final source-to-MSSQL acceptance comparing ordered values and numeric sums.

The Seed adapter amendment must also include:

- A red-first boundary test proving `BalanceSheetImporter` no longer accepts the local legacy pipeline executor.
- A successful import test asserting the seven public stage traces remain in order.
- A missing required assets header test asserting failure after `ReadSource` and before write stages.
