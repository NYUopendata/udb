# Contract Narrative: ACCOUNTING_RELATED_RATIO

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-29
- Contract binding: `../accounting-related-ratio.contract.yaml`
- Changelog:
  - 1.2.0 / 2026-04-29: Replaced related-ratio Seed adapter wrappers with direct Seed stage interfaces.
  - 1.1.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W2 `財1-5`.
  - 1.0.0 / 2026-04-23: Established the W2 `財1-5` CLI import narrative.

## Version 1.2.0

`related-ratio import` is the fifth direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `RelatedRatioSeedPipeline` binds `RelatedRatioReadSourceStage`, `RelatedRatioValidateStage`, `RelatedRatioApplyBusinessRulesStage`, `RelatedRatioShapeTargetStage`, `RelatedRatioPrepareWriteStage`, `RelatedRatioCommitStage`, and `RelatedRatioProjectResultStage` without `RelatedRatioSeed*Stage` adapter wrappers.

This is a runtime-binding change only. W2 `財1-5` source interpretation, target table, one-source-row to four-ratio-row expansion, percent parsing, write-plan shape, JSON/MSSQL provider behavior, and public CLI outcome remain unchanged.

## Version 1.1.0

This amendment moves W2 `財1-5` orchestration to `Infrastructure.Seed.DataPipeline` adapter mode. Existing report stages remain the behavior source for header validation, four-row ratio expansion, percent parsing, write-plan shaping, persistence, and public CLI outcome projection.

The observable contract is backward compatible: successful imports still report the same table name, source/prepared row counts, persistence summary, issues, and seven public `StageTrace` names. Seed owns the ordered pipeline execution and halt-on-first-failed-stage behavior.

## Version 1.0.0

This contract covers W2 `財1-5`, the public-school financial related-ratio report. The CLI migration must preserve `FrmAccountingRelatedRatio.cs` behavior, especially one-source-row to four-ratio-row expansion.

## Context Bindings

- `finance_statement_1_5` binds to source sheet `財1-5`.
- `accounting-public-related-ratio` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingRelatedRatio.cs` is the legacy behavior source.
- `ACCOUNTING_RELATED_RATIO` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, fund name, and four ratio columns. Source workbook immutability and data checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `RelatedRatioSeed*Stage` adapter wrappers, successful stage trace order, and missing `營運活動淨現金流量占流動負債比率(%)` header halt after `ReadSource`.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.related_ratio.persistence`.

## Rule Bindings

Each source school row expands into `TotalIncome`, `Debts`, `Quick`, and `CashFlow` rows. Normal percent headers store the numeric value as supplied by the worksheet; legacy `100` headers multiply fractional values by 100. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include row-expansion functional tests, percent parsing tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final source-to-MSSQL acceptance comparing ordered values and numeric sums.

The Seed adapter amendment must also include:

- A red-first boundary test proving `RelatedRatioImporter` no longer accepts the local legacy pipeline executor.
- A successful import test asserting the seven public stage traces remain in order.
- A missing required ratio header test asserting failure after `ReadSource` and before write stages.
