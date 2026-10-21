# Infrastructure.Seed Pipeline Adoption Plan

Document metadata:
- Version: 1.8.0
- Status: active
- Last updated: 2026-10-02
- Changelog:
  - 1.8.0 / 2026-10-02: Mark all ten accounting pipelines direct and preserve adapter-era status as history.
  - 1.7.3 / 2026-04-29: Completed the second direct Seed-stage convergence slice by removing W1 `財2-2` tuition-fees-income adapter stage wrappers.
  - 1.7.2 / 2026-04-29: Completed the first direct Seed-stage convergence slice by removing W1 `財2-1` cash-flow adapter stage wrappers.
  - 1.7.1 / 2026-04-29: Removed remaining local legacy pipeline residue from analyzer compatibility checks, Seed wrapper naming, and transition-only constructor tests.
  - 1.7.0 / 2026-04-29: Started direct Seed-stage convergence by removing the local `IStage` contract and rebinding analyzer checks to `[Stage]` classes.
  - 1.6.9 / 2026-04-28: Added shared W2 `財1-4` and W3 `財2-4` web-address as the tenth completed Seed adapter-mode importer and recorded local executor sunset cleanup.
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

This plan controls how accounting import pipelines move from local runtime contracts to `Infrastructure.Seed.DataPipeline` from the `kernal` repository.

The first adoption was adapter mode. All ten active accounting importers now use direct Seed stage interfaces. No accounting adapter-to-direct migration remains.

Operational steps for each importer are defined in `infrastructure-seed-pipeline-migration-sop.md`.

Agent-effectiveness evaluation items are defined in `infrastructure-seed-agent-effectiveness-evaluation.md`. This evaluation measures whether `Infrastructure.Seed`, contract-driven review, typed stage boundaries, analyzer guards, and acceptance evidence reduce agent implementation mistakes.

## Current Status

十條會計pipeline、70個stage bindings均直接由report stages實作Seed介面。保留report-neutral context、trace及error mapping；不再保留AccountingSeedStageAdapter或report Seed*Stage wrappers。現行架構與驗收狀態見 [audit board](../accounting/stage-role-refactor-2026-10-02/audit-board.yaml)。內部NotRun與公開成功StageTrace是不同契約，不能將未公開NotRun誤當仍有adapter需要移轉。

## Historical Pilot Scope — 2026-04-29

以下scope中的status／acceptance僅記錄該日證據，不表示目前仍有八條adapter。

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
- Tenth consumer: `accounting.web_address.import`.
- Covered source profiles: public `財1-4` and private `財2-4(0130已提供)`.
- Runtime dependency: `Infrastructure.Seed` 3.2.0.
- Package source: repository-local `src/cli/packages`, declared by `src/cli/NuGet.config`.
- Public compatibility surface: existing CLI outcome and `StageTrace` projection.
- Shared adapter support: `AccountingSeedPipelineSupport` owns the common Seed context, stage success trace recording, stage behavior exception mapping, and Seed error-to-validation issue mapping for migrated importers.
- Acceptance status: current W4 `財2-9/114年全部畫面` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Related-ratio acceptance status: current W2 `財1-5` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Balance-of-payments acceptance status: current W3 `財2-10` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Balance-sheet acceptance status: current W1 `財2-3` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Tuition-fees-income acceptance status: current W1 `財2-2` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Tuition-fees-income direct-stage status: second direct Seed-stage importer; `TuitionsFeesIncomeSeed*Stage` adapter wrappers were removed and report stages now implement Seed stage interfaces directly.
- Cash-flow acceptance status: current W1 `財2-1` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Cash-flow direct-stage status: first direct Seed-stage importer; `CashFlowsSeed*Stage` adapter wrappers were removed and report stages now implement Seed stage interfaces directly.
- Private-current-expenditure acceptance status: current W3 `財2-7` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Private-capital-expenditure acceptance status: current W3 `財2-8` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Private-all-incomes acceptance status: current W3 `財2-6` normalized workbook passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Web-address acceptance status: current W2 `財1-4` and W3 `財2-4(0130已提供)` normalized workbooks passed JSON import, MSSQL insert, and source-to-database verifier checks after adapter wiring.
- Local executor status: `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/TrackedPipelineExecutor.cs` was removed after all ten accounting importers left the local executor boundary.
- Transition test status: `MigratedImporterBoundaryTests` was removed after its sunset condition was reached.

## Runtime Contract

- Seed owns stage order, halt-on-failure behavior, and internal step status.
- Report stage behavior remains callable only through Seed DataPipeline stage implementations.
- `IPAC013` continues to reject direct `[Stage].Execute()` calls outside Seed DataPipeline stage boundaries.
- CLI `StageTrace` reports only successful legacy-compatible stages until all importers migrate.
- Seed step traces are the internal authority for `Succeeded`, `Failed`, and `NotRun` status.

## Required Tests During Adapter Mode

- Successful import preserves the public stage trace order.
- Validation failure halts before later business/write stages.
- Write-related stages are not invoked after validation failure.
- Analyzer tests prove the adapter exception is narrow and direct stage calls still fail elsewhere.
- Architecture tests prove the shared accounting Seed support helper stays report-neutral.
- Architecture tests prove public importers delegate to their report-specific Seed pipeline boundary.
- Existing report functional tests and persistence tests remain green.

## Legacy Removal Gates

Legacy pipeline runtime can be removed only after all gates below are complete:

1. All accounting importers have Seed DataPipeline definitions using the seven canonical roles.
2. All importer commands pass existing JSON/MSSQL functional and acceptance tests through Seed execution.
3. A shared Seed adapter or direct Seed-stage implementation replaces report-specific bridge code where duplication is measurable.
4. `rg "new TrackedPipelineExecutor|TrackedPipelineExecutor\\(" src/cli/src src/cli/tests` returns no local runtime usage; remaining matches must be Seed package aliases or historical docs.
5. `rg "IPWeb.AccountingImport.Contracts.Pipeline.IStage|using IPWeb.AccountingImport.Contracts.Pipeline" src/cli/src` confirms no active report stage depends on the local legacy `IStage` contract.
6. Replacement tests cover Seed definition structure, fail-stop `NotRun` behavior, error mapping, and CLI trace projection.
7. The dependency path is settled as `PackageReference` to `Infrastructure.Seed` 3.2.0 from a documented package source; committed code must not require an undocumented absolute local path, sibling checkout, or submodule.

Historical gate status (2026-04-29; not a current migration queue):

- Gates 1, 2, 4, and 7 are satisfied for the ten active accounting importers.
- Gate 3 is partially satisfied by `AccountingSeedPipelineSupport` and the cash-flow plus tuition-fees-income direct Seed-stage implementations.
- Gate 5 is satisfied: active report stage classes no longer implement the local `IPWeb.AccountingImport.Contracts.Pipeline.IStage` contract, and the local contract file was removed.
- Gate 6 is partially satisfied by behavior, fail-stop, analyzer, and Seed pipeline boundary tests. Seed internal `NotRun` projection remains the main open expansion before replacing the adapter helper/wrapper pattern.

Already removed:

- `src/cli/src/IPWeb.AccountingImport.Contracts/Pipeline/IStage.cs`
- Transition-only constructor tests that asserted the removed local executor type name.

Historical removal action (already completed for accounting):

- Remaining adapter wrapper duplication where a smaller Seed-native implementation has equivalent behavior, fail-stop, and trace tests.

## Transition Test Sunset Rule

`MigratedImporterBoundaryTests` existed only while migrated and non-migrated importers coexisted. It protected the adapter-mode boundary by requiring migrated importers to reference their Seed pipeline and not the local `TrackedPipelineExecutor`.

This test was not a permanent architecture rule. It intentionally failed when no accounting importer referenced the local `TrackedPipelineExecutor`. On 2026-04-28, `web-address import` migration triggered that condition, so the local executor and `MigratedImporterBoundaryTests` were removed. On 2026-04-29, the local `IStage` contract was removed and analyzer execution checks were rebound to `[Stage]` classes.

## Legacy Test Removal Rule

Do not delete a legacy test because it is old. Delete it only when there is a replacement Seed-era test with the same observable risk:

- Stage order and responsibility shape.
- Failure halt before side-effect stages.
- Validation issue mapping.
- Public CLI outcome compatibility.
- Report-specific source-to-target data equivalence.

## Next Adoption Steps

1. All ten accounting importers are direct; use the active audit board for remaining work, not an adapter-conversion queue.
2. Do not recreate a repo-local pipeline executor; orchestration authority is now the `Infrastructure.Seed.DataPipeline` package.
3. Keep report-specific Seed definitions, prepare/commit/project input wrappers, and outcome construction in each importer until a stronger shared abstraction is justified.
4. Carry forward the finding that verifier source path must match the actual imported normalized file when fields are inferred from file name.
5. Preserve existing Seed fail-stop coverage. Any future public trace projection change requires its own contract and observable tests, not another adapter conversion.
