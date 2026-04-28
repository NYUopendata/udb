# Infrastructure.Seed Pipeline Adoption Plan

Document metadata:
- Version: 1.6.8
- Status: active
- Last updated: 2026-04-28
- Changelog:
  - 1.6.8 / 2026-04-28: Added W3 `財2-6` private-all-incomes as the ninth completed Seed adapter-mode importer.
  - 1.6.7 / 2026-04-28: Added W3 `財2-8` private-capital-expenditure as the eighth completed Seed adapter-mode importer.
  - 1.6.6 / 2026-04-28: Added W3 `財2-7` private-current-expenditure as the seventh completed Seed adapter-mode importer.
  - 1.6.5 / 2026-04-28: Added W1 `財2-1` cash-flow as the sixth completed Seed adapter-mode importer and renamed the shared import exception to avoid cash-flow-specific helper coupling.
  - 1.6.4 / 2026-04-28: Added W1 `財2-2` tuition-fees-income as the fifth completed Seed adapter-mode importer using the shared accounting Seed support helper.
  - 1.6.3 / 2026-04-28: Added W1 `財2-3` balance-sheet as the fourth completed Seed adapter-mode importer using the shared accounting Seed support helper.
  - 1.6.2 / 2026-04-28: Added the repo-local shared accounting Seed support helper for context, stage execution wrapping, and Seed error mapping.
  - 1.6.1 / 2026-04-28: Tightened the transition test sunset rule to trigger when no accounting importer still uses the local legacy executor.
  - 1.6.0 / 2026-04-28: Added transition architecture guard for migrated importers and its sunset deletion rule.
  - 1.5.0 / 2026-04-28: Added W3 `財2-10` balance-of-payments as the third completed Seed adapter-mode importer and recorded the shared-adapter design trigger.
  - 1.4.0 / 2026-04-28: Added W2 `財1-5` related-ratio as the second completed Seed adapter-mode importer.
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
- Second consumer: `accounting.related_ratio.import`.
- Covered source profile: public `財1-5`.
- Third consumer: `accounting.balance_of_payments.import`.
- Covered source profile: private `財2-10`.
- Fourth consumer: `accounting.balance_sheet.import`.
- Covered source profile: private `財2-3`.
- Fifth consumer: `accounting.tuitions_fees_income.import`.
- Covered source profile: private `財2-2`.
- Sixth consumer: `accounting.cash_flows_statement.import`.
- Covered source profile: private `財2-1`.
- Seventh consumer: `accounting.private_current_expenditure.import`.
- Covered source profile: private `財2-7`.
- Eighth consumer: `accounting.private_capital_expenditure.import`.
- Covered source profile: private `財2-8`.
- Ninth consumer: `accounting.private_all_incomes.import`.
- Covered source profile: private `財2-6`.
- Runtime dependency: `Infrastructure.Seed` 3.2.0.
- Package source: repository-local `src/cli/packages`, declared by `src/cli/NuGet.config`.
- Public compatibility surface: existing CLI outcome and `StageTrace` projection.
- Shared adapter support: `AccountingSeedPipelineSupport` owns the common Seed context, stage success trace recording, legacy-stage exception mapping, and Seed error-to-validation issue mapping for migrated importers.
- Acceptance status: current W4 `財2-9/114年全部畫面` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Related-ratio acceptance status: current W2 `財1-5` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Balance-of-payments acceptance status: current W3 `財2-10` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Balance-sheet acceptance status: current W1 `財2-3` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Tuition-fees-income acceptance status: current W1 `財2-2` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Cash-flow acceptance status: current W1 `財2-1` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Private-current-expenditure acceptance status: current W3 `財2-7` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Private-capital-expenditure acceptance status: current W3 `財2-8` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Private-all-incomes acceptance status: current W3 `財2-6` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.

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
- Transition architecture tests prove migrated importers no longer reference the local legacy executor.
- Architecture tests prove the shared accounting Seed support helper stays report-neutral.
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
- `src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/MigratedImporterBoundaryTests.cs`
- Legacy-only tests that assert the local executor contract after equivalent Seed tests exist.
- Analyzer exceptions that exist only to protect the temporary legacy bridge.

## Transition Test Sunset Rule

`MigratedImporterBoundaryTests` exists only while migrated and non-migrated importers coexist. It protects the adapter-mode boundary by requiring migrated importers to reference their Seed pipeline and not the local `TrackedPipelineExecutor`.

This test is not a permanent architecture rule. It must remain green only while at least one accounting importer still references the local `TrackedPipelineExecutor`. When no accounting importer references that executor anymore, the test intentionally fails with a sunset message. At that point, run the legacy-removal batch and delete `MigratedImporterBoundaryTests` together with the local executor, legacy pipeline contracts, and legacy-only tests.

## Legacy Test Removal Rule

Do not delete a legacy test because it is old. Delete it only when there is a replacement Seed-era test with the same observable risk:

- Stage order and responsibility shape.
- Failure halt before side-effect stages.
- Validation issue mapping.
- Public CLI outcome compatibility.
- Report-specific source-to-target data equivalence.

## Next Adoption Steps

1. Keep `financial-situation import`, `related-ratio import`, `balance-of-payments import`, `balance-sheet import`, `tuitions-fees-income import`, `cash-flows import`, `private-current-expenditure import`, `private-capital-expenditure import`, and `private-all-incomes import` in adapter mode.
2. Use `AccountingSeedPipelineSupport` for the next importer instead of creating another report-specific Seed context, stage adapter, or error mapper.
3. Keep report-specific Seed definitions, prepare/commit/project input wrappers, and outcome construction in each importer until a stronger shared abstraction is justified.
4. Carry forward the finding that verifier source path must match the actual imported normalized file when fields are inferred from file name.
5. Keep `MigratedImporterBoundaryTests` updated for every importer that is migrated during adapter mode.
6. Retire the legacy executor and delete the transition boundary test only after all importers have moved, not after these nine pilots.
