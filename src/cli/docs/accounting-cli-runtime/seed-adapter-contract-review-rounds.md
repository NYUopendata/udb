# Seed Adapter Contract Review Rounds

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-27
- Scope: `accounting.cli_runtime.environment` 1.1.0 and `accounting.financial_situation.import` 1.2.0 Seed adapter amendment.
- Changelog:
  - 1.0.0 / 2026-04-27: Recorded PO, system architecture, and QA contract review across three rounds for the Seed adapter adoption.

## Review Rule

Every contract amendment in this batch must pass three review roles across three rounds before commit:

- PO review: business semantics, source profile meaning, acceptance expectation, and user-facing compatibility.
- System Architecture review: dependency direction, pipeline authority, adapter boundary, package strategy, and legacy removal rule.
- QA review: testability, failure scenarios, red/green evidence, acceptance data, and weak-test rejection.

Each round records findings, decisions, required contract changes, required test or acceptance changes, and unresolved risks.

## Round 1 - Scope And Risk Discovery

### PO Review

- Status: pass with conditions.
- Finding: The business-visible behavior must not change. `financial-situation import` still covers public `財1-6` and private CPA audit `財2-9/114年全部畫面` as one shared `ACCOUNTING_FINANCIAL_SITUATION` import path.
- Finding: Public CLI outcome compatibility matters because downstream command tests and operators already read `StageTrace`, row counts, table name, issues, and persistence summaries.
- Decision: Seed may replace orchestration authority, but not report-row business rules or public CLI outcome shape in this batch.
- Required contract change: Add adapter-mode scope and state that CLI `StageTrace` remains a successful-stage compatibility projection.
- Required test or acceptance change: Assert successful public trace order and failure trace truncation.
- Unresolved risk: Seed internal `NotRun` step traces are not exposed in CLI JSON yet.

### System Architecture Review

- Status: pass with conditions.
- Finding: `Infrastructure.Seed.DataPipeline` is a better bottom-layer runtime than the local small executor because it owns canonical stage roles, strict linear definitions, fail-stop execution, and step traces.
- Finding: Replacing every importer at once would create unnecessary risk.
- Decision: Use adapter mode only for `financial-situation import` first.
- Required contract change: Bind `Infrastructure.Seed` 3.2.0 as the runtime foundation and declare first consumer scope.
- Required test or acceptance change: Add analyzer guard coverage so the adapter exception does not weaken general direct-stage-call protection.
- Unresolved risk: Report-specific wrappers may duplicate until a second importer proves the common abstraction.

### QA Review

- Status: pass with conditions.
- Finding: Existing functional tests prove values, but did not explicitly assert Seed adapter stage order and fail-stop projection.
- Finding: A direct-stage-call analyzer exception can be too broad if it accepts interface-typed calls or helper methods outside Seed adapters.
- Decision: Add tests for public stage trace order, count-mismatch halt, missing-header halt, concrete direct call rejection, interface-typed direct call rejection, and Seed adapter allowance.
- Required contract change: Add adapter error mapping and fail-stop policy to the YAML contract.
- Required test or acceptance change: Run targeted financial-situation functional tests and analyzer tests before full suite.
- Unresolved risk: Real workbook acceptance still needs to be repeated after the adapter change before promoting the next importer.

## Round 2 - Amendment Tightening

### PO Review

- Status: pass.
- Finding: Package-based dependency is acceptable because it does not add a submodule or require a sibling checkout.
- Decision: `Infrastructure.Seed` must be consumed through `PackageReference`; repo-local package source is acceptable for this pilot.
- Required contract change: Replace sibling/submodule wording with `src/cli/packages` package source and `src/cli/NuGet.config`.
- Required test or acceptance change: Full restore must prove the package path works.
- Unresolved risk: Future Seed upgrades must intentionally replace the nupkg and bump contract version.

### System Architecture Review

- Status: pass.
- Finding: Adapter classes should be the only place where legacy stage `Execute` calls are allowed.
- Finding: A common helper taking `IStage<TInput,TOutput>` can accidentally normalize direct calls outside the allowed adapter boundary.
- Decision: The adapter helper accepts `Func<TInput,TOutput>` and concrete legacy `Execute` calls occur only inside Seed stage adapter classes.
- Required contract change: Keep `IPAC013` exception scoped to Seed DataPipeline stage adapters only.
- Required test or acceptance change: Add interface-typed direct-call analyzer test.
- Unresolved risk: The old local executor remains in the tree until all importers migrate.

### QA Review

- Status: pass with conditions.
- Finding: Full suite with `--no-restore` is not enough after changing dependency strategy.
- Decision: Run `dotnet test src/cli/IPWeb.AccountingImport.slnx` with restore.
- Required contract change: Record package source resolution in runtime contract and evidence.
- Required test or acceptance change: Acceptance report must state full suite with restore passed.
- Unresolved risk: This does not replace real workbook MSSQL acceptance.

## Round 3 - Sign-Off Before Commit

### PO Review

- Status: pass with conditions.
- Finding: Operator-facing behavior is unchanged in tests. The public result still contains the same table, counts, issues, and successful-stage trace projection.
- Decision: This batch may proceed to commit after evidence is recorded.
- Required contract change: None after Round 2.
- Required test or acceptance change: Before moving to the second importer, repeat at least one real financial-situation normalized workbook import.
- Unresolved risk: Seed `NotRun` traces remain internal until a later CLI contract decides whether to expose them.

### System Architecture Review

- Status: pass.
- Finding: Dependency is now package-based and documented. No submodule or sibling project reference is required.
- Decision: Keep legacy executor and legacy `IStage` until all importer migration gates pass.
- Required contract change: Legacy removal gates stay in `infrastructure-seed-adoption-plan.md`.
- Required test or acceptance change: Do not remove analyzer bridge exceptions until no adapter bridge remains.
- Unresolved risk: Common adapter extraction should wait until a second importer migrates.

### QA Review

- Status: pass with conditions.
- Finding: Targeted and full test suites pass. The remaining acceptance gap is real workbook execution after adapter wiring.
- Decision: Commit can be prepared after current artifacts are staged intentionally, excluding unrelated `handoff-to-kernal`.
- Required contract change: None.
- Required test or acceptance change: Record real workbook acceptance before declaring the adapter pattern reusable for other importers.
- Unresolved risk: Package provenance depends on local `kernal` tag `v3.2.0`; future package publication should replace repo-local nupkg when available.
