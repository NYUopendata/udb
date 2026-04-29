# Contract Narrative: ACCOUNTING_WEB_ADDRESS

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-29
- Contract binding: `../accounting-web-address.contract.yaml`
- Changelog:
  - 1.2.0 / 2026-04-29: Replaced web-address Seed adapter wrappers with direct Seed stage interfaces.
  - 1.1.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration and legacy executor sunset evidence.
  - 1.0.0 / 2026-04-23: Established the shared W2 `財1-4` and W3 `財2-4(0130已提供)` CLI import narrative.

## Version 1.2.0

`web-address import` is the tenth direct Seed-stage convergence slice. The report stage classes now implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly, so `WebAddressSeedPipeline` binds `WebAddressReadSourceStage`, `WebAddressValidateStage`, `WebAddressApplyBusinessRulesStage`, `WebAddressShapeTargetStage`, `WebAddressPrepareWriteStage`, `WebAddressCommitStage`, and `WebAddressProjectResultStage` without `WebAddressSeed*Stage` adapter wrappers.

This is a runtime-binding change only. Shared W2 `財1-4` and W3 `財2-4(0130已提供)` source interpretation, target table, nullable year behavior, web-address normalization, write-plan shape, JSON/MSSQL provider behavior, and public CLI outcome remain unchanged.

## Version 1.1.0

The shared web-address importer now delegates orchestration to `Infrastructure.Seed.DataPipeline` through adapter mode. Existing web-address stages remain the behavior authority for W2 `財1-4` and W3 `財2-4(0130已提供)`, while Seed owns the seven canonical roles, fail-stop behavior, and internal execution status.

This migration also triggered the transition-test sunset condition: every accounting importer has left the local `TrackedPipelineExecutor` boundary. The local executor and `MigratedImporterBoundaryTests` were removed in the same batch. The local `IStage` contract remains temporarily because report stages are still adapter-mode behavior sources; direct Seed-stage convergence is a separate post-adapter cleanup.

## Version 1.0.0

This contract covers the web-address reports for public and private institutions. Both source sheets use `FrmAccountingWebAddress.cs` and persist to `ACCOUNTING_WEB_ADDRESS`, so the CLI migration uses one shared importer with source-variant header aliases.

## Context Bindings

- W2 `財1-4` binds to normalization config `accounting-public-web-address`.
- W3 `財2-4(0130已提供)` binds to normalization config `accounting-private-web-address`.
- `ImportExcel/OpenData/Financial/FrmAccountingWebAddress.cs` is the legacy behavior source.
- `ACCOUNTING_WEB_ADDRESS` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with `設立別`, `學校類別`, `學校代碼`, `學校名稱`, and `財務公告網址`. Source workbook immutability and data checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_direct`.
- Shared Seed support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: no `WebAddressSeed*Stage` adapter wrappers, successful stage trace order, and missing required header halt before write stages.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.web_address.persistence`.

## Rule Bindings

The source sheets do not provide a year column, so `YEAR` is nullable. `DATA_SOURCE` is file-name based and falls back to `N/A` when source tokens are absent. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include functional import tests for both source variants, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final source-to-MSSQL acceptance comparing ordered values, generated numeric fields, and sequence position.

The Seed adapter amendment adds constructor-boundary tests that reject the removed local executor, stage-trace order tests, fail-stop assertions, shared-support architecture coverage, and renewed W2/W3 JSON plus MSSQL verifier acceptance.
