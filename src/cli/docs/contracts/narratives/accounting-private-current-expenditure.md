# Contract Narrative: ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-29
- Contract binding: `../accounting-private-current-expenditure.contract.yaml`
- Changelog:
  - 1.2.0 / 2026-04-29: Replaced private-current-expenditure Seed adapter wrappers with direct Seed stage interfaces.
  - 1.1.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W3 `財2-7`.
  - 1.0.0 / 2026-04-24: Established the W3 `財2-7` CLI import narrative.

## Version 1.2.0

`private-current-expenditure import` is the seventh direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `PrivateCurrentExpenditureSeedPipeline` binds `PrivateCurrentExpenditureReadSourceStage`, `PrivateCurrentExpenditureValidateStage`, `PrivateCurrentExpenditureApplyBusinessRulesStage`, `PrivateCurrentExpenditureShapeTargetStage`, `PrivateCurrentExpenditurePrepareWriteStage`, `PrivateCurrentExpenditureCommitStage`, and `PrivateCurrentExpenditureProjectResultStage` without `PrivateCurrentExpenditureSeed*Stage` adapter wrappers.

This is a runtime-binding change only. W3 `財2-7` source interpretation, target table, one-source-row to ten-expenditure-row expansion, amount and percent parsing, write-plan shape, JSON/MSSQL provider behavior, and public CLI outcome remain unchanged.

## Version 1.1.0

This amendment moves `private-current-expenditure import` orchestration to `Infrastructure.Seed.DataPipeline` in adapter mode. The existing private-current-expenditure stages remain the behavior source for header validation, one-source-row to ten-expenditure-row expansion, amount and percent parsing, write-plan shape, persistence behavior, and public CLI outcome projection.

Seed owns the canonical stage order and halt-on-failure behavior. Public `StageTrace` remains legacy-compatible and lists only successful stages until the CLI runtime contract explicitly exposes Seed internal `NotRun` state.

## Version 1.0.0

This contract covers W3 `財2-7`, the private-school current-expenditure report. The CLI migration must preserve `FrmAccountingPrivateCurrentExpenditure.cs` behavior, especially one-source-row to ten-expenditure-row expansion and file-name based `YEAR_TYPE`.

## Context Bindings

- `finance_statement_2_7` binds to source sheet `財2-7`.
- `accounting-private-current-expenditure` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingPrivateCurrentExpenditure.cs` is the legacy behavior source.
- `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, and ten expenditure amount/percent pairs. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `PrivateCurrentExpenditureSeed*Stage` adapter wrappers, successful stage trace order, and missing required header halt before write stages.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.private_current_expenditure.persistence`.

## Rule Bindings

Each source school row expands into `PERSONNEL`, `AGENCY`, `DEPRECIATION`, `SCHOLARSHIP`, `SUBSIDIZE`, `MAINTENANCE`, `INTEREST_EXPENSE`, `INVESTMENT_LOSS`, `OTHER`, and `TOTAL` rows. `YEAR_TYPE` follows the legacy file-name rule: private-school files resolve to `SY`, unmatched names resolve to `N/A`. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include row-expansion functional tests, amount/percent parsing tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums.
