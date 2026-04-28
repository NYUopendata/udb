# Contract Narrative: ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-28
- Contract binding: `../accounting-private-capital-expenditure.contract.yaml`
- Changelog:
  - 1.1.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W3 `財2-8`.
  - 1.0.0 / 2026-04-24: Established the W3 `財2-8` CLI import narrative.

## Version 1.1.0

This amendment moves `private-capital-expenditure import` orchestration to `Infrastructure.Seed.DataPipeline` in adapter mode. The existing private-capital-expenditure stages remain the behavior source for header validation, one-source-row to seven-capital-expenditure-row expansion, amount parsing, write-plan shape, persistence behavior, and public CLI outcome projection.

Seed owns the canonical stage order and halt-on-failure behavior. Public `StageTrace` remains legacy-compatible and lists only successful stages until the CLI runtime contract explicitly exposes Seed internal `NotRun` state.

## Version 1.0.0

This contract covers W3 `財2-8`, the private-school capital-expenditure report. The CLI migration must preserve `FrmAccountingPrivateCapitalExpenditure.cs` behavior, especially one-source-row to seven-capital-expenditure-row expansion, file-name based `YEAR_TYPE`, and the legacy `LIBEARY` item token.

## Context Bindings

- `finance_statement_2_8` binds to source sheet `財2-8`.
- `accounting-private-capital-expenditure` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingPrivateCapitalExpenditure.cs` is the legacy behavior source.
- `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, and seven capital-expenditure amount columns. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Pipeline Bindings

- Runtime contract: `accounting.cli_runtime.environment`.
- Runtime mode: `infrastructure_seed_data_pipeline_adapter`.
- Shared adapter support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Failure policy: validation errors halt the Seed pipeline; skipped stages are internal Seed trace authority; CLI output projects successful legacy-compatible stages only.
- Required tests: constructor boundary rejecting `TrackedPipelineExecutor`, successful stage trace order, and missing required header halt before write stages.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.private_capital_expenditure.persistence`.

## Rule Bindings

Each source school row expands into `EQUIPMENT`, `LIBEARY`, `INTANGIBLE`, `LAND`, `BUILDING`, `OTHER`, and `TOTAL` rows. `LIBEARY` is intentionally preserved because the legacy importer writes that exact token. `YEAR_TYPE` follows the legacy file-name rule: private-school files resolve to `SY`, public-school files resolve to `FY`, unmatched names resolve to `N/A`. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include row-expansion functional tests, amount parsing tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums.
