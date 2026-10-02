# Contract Narrative: ACCOUNTING_TUITIONS_FEES_INCOME

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-10-02
- Contract binding: `../accounting-tuitions-fees-income.contract.yaml`
- Changelog:
  - 2.0.0 / 2026-10-02: Remove the lookup selector under runtime2.0; shared-university-lookup2.1 remains authoritative.
  - 1.2.0 / 2026-04-29: Replaced tuition-fees-income Seed adapter wrappers with direct Seed stage interfaces.
  - 1.1.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W1 `財2-2`.
  - 1.0.0 / 2026-04-23: Established the W1 `財2-2` CLI import narrative.

## Version 2.0.0

學校查詢依shared-university-lookup2.1；只有一個QueryService行為。`--university-lookup`不再接受，依runtime2.0在IO前拒絕；既有artifact的Legacy名稱僅保留相容性。

## Version 1.2.0

`tuitions-fees-income import` is the second direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `TuitionsFeesIncomeSeedPipeline` binds `TuitionsFeesIncomeReadSourceStage`, `TuitionsFeesIncomeValidateStage`, `TuitionsFeesIncomeApplyBusinessRulesStage`, `TuitionsFeesIncomeShapeTargetStage`, `TuitionsFeesIncomePrepareWriteStage`, `TuitionsFeesIncomeCommitStage`, and `TuitionsFeesIncomeProjectResultStage` without `TuitionsFeesIncomeSeed*Stage` adapter wrappers.

This is a runtime-binding change only. W1 `財2-2` source interpretation, target table, amount and percent parsing, write-plan shape, JSON/MSSQL provider behavior, and public CLI outcome remain unchanged.

## Version 1.1.0

This amendment moves `tuitions-fees-income import` orchestration to `Infrastructure.Seed.DataPipeline` in adapter mode. The existing report-specific stages remain the behavior source for header validation, one-row tuition-fees-income mapping, amount and percent parsing, write-plan shape, persistence behavior, and public CLI outcome projection.

Seed owns the canonical stage order and halt-on-failure behavior. Public `StageTrace` remains legacy-compatible and lists only successful stages until the CLI runtime contract explicitly exposes Seed internal `NotRun` state.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `TuitionsFeesIncomeSeed*Stage` adapter wrappers, successful stage trace order, and missing `總收入` header halt after `ReadSource`.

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
