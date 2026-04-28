# Contract Narrative: ACCOUNTING_PRIVATE_ALL_INCOMES

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-28
- Contract binding: `../accounting-private-all-incomes.contract.yaml`
- Changelog:
  - 1.1.0 / 2026-04-28: Added `Infrastructure.Seed.DataPipeline` adapter-mode orchestration for W3 `財2-6`.
  - 1.0.0 / 2026-04-24: Established the W3 `財2-6` CLI import narrative.

## Version 1.1.0

This amendment moves W3 `財2-6` orchestration to `Infrastructure.Seed.DataPipeline` adapter mode through the shared accounting Seed support helper. Existing report stages remain the behavior source for header validation, one-source-row to eight-income-row expansion, amount and percent parsing, write-plan shaping, persistence, and public CLI outcome projection.

Seed owns the canonical stage order and halt-on-failure behavior. Public `StageTrace` remains legacy-compatible and lists only successful stages until the CLI runtime contract explicitly exposes Seed internal `NotRun` state.

## Version 1.0.0

This contract covers W3 `財2-6`, the private-school all-incomes report. The CLI migration must preserve `FrmAccountingPrivateAllIncomes.cs` behavior, especially one-source-row to eight-income-row expansion and file-name based `YEAR_TYPE`.

## Context Bindings

- `finance_statement_2_6` binds to source sheet `財2-6`.
- `accounting-private-all-incomes` binds to the normalization config mapping.
- `ImportExcel/OpenData/Financial/FrmAccountingPrivateAllIncomes.cs` is the legacy behavior source.
- `ACCOUNTING_PRIVATE_ALL_INCOMES` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with year, school code, and eight income amount/percent pairs. Source workbook immutability and checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Pipeline Bindings

- Runtime mode: `Infrastructure.Seed.DataPipeline` adapter mode.
- Shared adapter support: `AccountingSeedPipelineSupport`.
- Stage order: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- Public CLI `StageTrace` remains the successful-stage compatibility projection.
- Seed internal trace remains the authority for skipped/not-run stage status until the CLI contract explicitly changes.
- Validation failures must halt before write stages.
- `PrivateAllIncomesImporter` must not accept the local legacy `TrackedPipelineExecutor`.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.private_all_incomes.persistence`.

## Rule Bindings

Each source school row expands into `TUITION`, `INDUSTRY`, `GRANTS`, `RECEIVED`, `INTEREST`, `INVEST`, `OTHER`, and `TOTAL` rows. `YEAR_TYPE` follows the legacy file-name rule: private-school files resolve to `SY`, unmatched names resolve to `N/A`. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include row-expansion functional tests, amount/percent parsing tests, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final normalized-workbook-to-MSSQL acceptance comparing ordered rows plus numeric sums.
