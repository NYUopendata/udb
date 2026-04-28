# Infrastructure.Seed Pipeline Adoption Plan

Document metadata:
- Version: 1.3.0
- Status: active
- Last updated: 2026-04-28
- Changelog:
  - 1.3.0 / 2026-04-28: Added the agent-effectiveness evaluation artifact for measuring Seed and typed pipeline benefits.
  - 1.2.0 / 2026-04-27: Added the formal SOP reference for importer-by-importer Seed pipeline migration.
  - 1.1.0 / 2026-04-27: Recorded that the financial-situation pilot completed a real W4 `財2-9/114年全部畫面` JSON, MSSQL insert, and verifier acceptance run.
  - 1.0.0 / 2026-04-27: Defined adapter-mode adoption, verification expectations, and legacy pipeline/test removal gates for accounting import pipelines.

## Purpose

This plan controls how accounting import pipelines move from the local legacy pipeline executor to `Infrastructure.Seed.DataPipeline` from the `kernal` repository.

The first adoption is adapter mode. Seed becomes the orchestrator, while existing report stages remain the behavior source until every importer has a Seed definition, parity tests, and acceptance evidence.

Operational steps for each importer are defined in `infrastructure-seed-pipeline-migration-sop.md`.

Agent-effectiveness evaluation items are defined in `infrastructure-seed-agent-effectiveness-evaluation.md`. This evaluation measures whether `Infrastructure.Seed`, contract-driven review, typed stage boundaries, analyzer guards, and acceptance evidence reduce agent implementation mistakes.

## Current Pilot Scope

- First consumer: `accounting.financial_situation.import`.
- Covered source profiles: public `財1-6` and private CPA audit `財2-9/114年全部畫面`.
- Runtime dependency: `Infrastructure.Seed` 3.2.0.
- Package source: repository-local `src/cli/packages`, declared by `src/cli/NuGet.config`.
- Public compatibility surface: existing CLI outcome and `StageTrace` projection.
- Acceptance status: current W4 `財2-9/114年全部畫面` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.

## Adapter Contract

- Seed owns stage order, halt-on-failure behavior, and internal step status.
- Legacy stages remain callable only inside Seed DataPipeline stage adapters.
- `IPAC013` continues to reject direct legacy stage execution outside executor/adapter boundaries.
- CLI `StageTrace` reports only successful legacy-compatible stages until all importers migrate.
- Seed step traces are the internal authority for `Succeeded`, `Failed`, and `NotRun` status.

## Required Tests During Adapter Mode

- Successful import preserves the public stage trace order.
- Validation failure halts before later business/write stages.
- Write-related stages are not invoked after validation failure.
- Analyzer tests prove the adapter exception is narrow and direct stage calls still fail elsewhere.
- Existing report functional tests and persistence tests remain green.

## Legacy Removal Gates

Legacy pipeline runtime can be removed only after all gates below are complete:

1. All accounting importers have Seed DataPipeline definitions using the seven canonical roles.
2. All importer commands pass existing JSON/MSSQL functional and acceptance tests through Seed execution.
3. A shared Seed adapter or direct Seed-stage implementation replaces report-specific bridge code where duplication is measurable.
4. `rg "new TrackedPipelineExecutor|TrackedPipelineExecutor\\(" src/cli/src src/cli/tests` returns no runtime usage except deletion-target files.
5. `rg "IPWeb.AccountingImport.Contracts.Pipeline.IStage|using IPWeb.AccountingImport.Contracts.Pipeline" src/cli/src` confirms no active report stage depends on the local legacy `IStage` contract.
6. Replacement tests cover Seed definition structure, fail-stop `NotRun` behavior, error mapping, and CLI trace projection.
7. The dependency path is settled as `PackageReference` to `Infrastructure.Seed` 3.2.0 from a documented package source; committed code must not require an undocumented absolute local path, sibling checkout, or submodule.

After all gates pass, remove:

- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/TrackedPipelineExecutor.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/Pipeline/IStage.cs`
- Legacy-only tests that assert the local executor contract after equivalent Seed tests exist.
- Analyzer exceptions that exist only to protect the temporary legacy bridge.

## Legacy Test Removal Rule

Do not delete a legacy test because it is old. Delete it only when there is a replacement Seed-era test with the same observable risk:

- Stage order and responsibility shape.
- Failure halt before side-effect stages.
- Validation issue mapping.
- Public CLI outcome compatibility.
- Report-specific source-to-target data equivalence.

## Next Adoption Steps

1. Keep the financial-situation pilot in adapter mode while migrating the second importer; the full `src/cli` suite and one real W4 workbook acceptance run are already green for this pilot.
2. Extract the repeated adapter pattern only after a second importer migrates and duplication is concrete.
3. Migrate the next importer with the smallest persistence risk, then compare the Seed definition and failure behavior against this pilot.
4. Retire the legacy executor only after all importers have moved, not after this first pilot.
