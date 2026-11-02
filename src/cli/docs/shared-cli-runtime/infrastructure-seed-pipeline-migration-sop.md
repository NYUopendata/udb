# Infrastructure.Seed Pipeline Migration SOP

Document metadata:
- Version: 1.3.1
- Status: active
- Last updated: 2026-10-02
- Owner: Accounting CLI migration
- Scope: Accounting import pipeline migration from local legacy executor to `Infrastructure.Seed.DataPipeline`.
- Changelog:
  - 1.3.1 / 2026-10-02: Separate ten-direct-pipeline current status from historical pilot state.
  - 1.3.0 / 2026-10-01: Added the post-implementation Roslyn architecture conformance gate before analyzer guards and full green; linked approved design-change criteria to the shared migration SOP.
  - 1.2.3 / 2026-04-29: Recorded the second direct Seed-stage slice after W1 `財2-2` tuition-fees-income removed its adapter stage wrappers.
  - 1.2.2 / 2026-04-29: Added the direct Seed-stage path after W1 `財2-1` cash-flow removed its adapter stage wrappers.
  - 1.2.1 / 2026-04-29: Recorded cleanup of remaining local legacy pipeline analyzer, wrapper naming, and transition-test residue.
  - 1.2.0 / 2026-04-29: Recorded direct Seed-stage convergence start: `尚需追蹤名單1` domain review completed, local `IStage` removed, and analyzer checks rebound to `[Stage]`.
  - 1.1.2 / 2026-04-28: Updated current status after all ten active importers completed adapter migration and the local executor sunset cleanup ran.
  - 1.1.1 / 2026-04-28: Updated current pilot status after the ninth Seed adapter importer completed.
  - 1.1.0 / 2026-04-28: Added the mandatory agent-effectiveness evaluation step after each importer acceptance.
  - 1.0.0 / 2026-04-27: Established the standard operating procedure for adapter-mode migration, acceptance, and legacy removal gates.

## 1. Purpose

This SOP defines the repeatable process for replacing accounting import pipeline orchestration with `Infrastructure.Seed.DataPipeline`.

The expected migration path is gradual:

1. Start with adapter mode.
2. Keep existing report stage behavior stable while Seed owns orchestration.
3. Repeat importer by importer with contract, tests, acceptance, and review gates.
4. Convert adapter-mode importers to direct Seed stage implementations one importer at a time after tests and review evidence exist.
5. Remove temporary adapter exceptions only after all remaining adapter wrappers are gone.

## 2. Non-Goals

This SOP does not authorize immediate deletion of all legacy pipeline code.

Do not remove legacy-only tests until equivalent Seed-era tests exist. The local legacy executor has already been removed after all ten active importers left that boundary. The local `IStage` contract was removed after analyzer rules were rebound to `[Stage]`.

## 3. Preconditions

Before starting an importer migration, confirm:

- `Infrastructure.Seed` version is selected and documented.
- Dependency is resolved through package or DLL reference, not submodule.
- `src/cli/NuGet.config` or equivalent package source is present when using repository-local packages.
- Current branch has no unrelated staged changes.
- Existing importer behavior and acceptance evidence are known.
- Contract-driven review participants are assigned:
  - PO
  - System Architecture
  - QA
- QA gate reviewer roles are assigned:
  - Existing reviewer
  - Exploratory reviewer
  - QA reviewer

## 4. Standard Procedure

### Step 1 - Select Importer

Pick one importer only.

Selection rule:

- Prefer a low-risk importer after the first pilot.
- Do not migrate multiple importers in the same batch unless their write scopes and acceptance data are independent.
- Record source profile, target table, JSON behavior, MSSQL behavior, and current normalized workbook candidates.

Exit criteria:

- Importer name and scope are documented.
- Existing behavior baseline is identified.

### Step 2 - Contract Amendment

Update or add the importer contract before runtime code changes.

Required contract points:

- Seed owns orchestration order and fail-stop behavior.
- Expected stage responsibilities, dependency boundaries, generic/interface composition, and permitted extension scope are explicit; design changes require review before implementation.
- Existing public CLI outcome remains stable.
- Public `StageTrace` compatibility is explicitly stated.
- Stage behavior calls are allowed only inside Seed DataPipeline stage boundaries.
- JSON and MSSQL acceptance requirements are listed.
- Legacy removal impact is recorded.

Exit criteria:

- Contract YAML is updated.
- Narrative binding is updated.
- Contracts changelog is updated.

### Step 3 - Contract Review, Three Rounds

Run three review rounds before implementation closeout.

Each round must include:

- PO review: confirms business behavior, import destination, source profile, and acceptance meaning.
- System Architecture review: confirms dependency direction, package strategy, boundary, and removal gates.
- QA review: confirms tests are observable, red-first where applicable, and acceptance is sufficient.

Exit criteria:

- Review artifact exists.
- Each role has a verdict and required changes.
- Blockers are resolved or explicitly deferred with owner and condition.

### Step 4 - Red-First Tests

Add tests that fail before the adapter implementation.

Minimum scenarios:

- Successful import projects the seven public stage traces in order:
  - `ReadSource`
  - `Validate`
  - `ApplyBusinessRules`
  - `ShapeTarget`
  - `PrepareWrite`
  - `Commit`
  - `ProjectResult`
- Validation failure stops before write stages.
- Missing required header or source failure stops at the earliest observable stage.
- Analyzer rejects direct report stage behavior execution outside the approved adapter boundary.
- Analyzer allows only the Seed adapter boundary.

Exit criteria:

- Red evidence is captured or explicitly reconstructed and documented.
- Tests fail for the expected reason before implementation.

### Step 5 - Add Seed Pipeline Adapter Or Direct Stage Binding

Create an importer-specific Seed pipeline wrapper, or bind report stages directly to Seed interfaces when the importer is ready for direct-stage convergence.

Adapter-mode rules:

- Seed definition owns the canonical seven-stage role order.
- Existing report stage classes remain the behavior source.
- Stage behavior `Execute()` calls are wrapped only inside Seed adapter code.
- Adapter maps report-stage success and validation failures to Seed result semantics.
- Adapter maps Seed execution result back to the existing CLI outcome type.

Direct-stage rules:

- Existing report stage classes implement the relevant `Infrastructure.Seed.DataPipeline` stage interfaces directly.
- Public stage `Execute` methods remain available for existing unit tests unless a separate contract removes them.
- Seed execution uses explicit stage interface implementations, not ordinary direct calls from importer code.
- Report-specific `*Seed*Stage` adapter wrapper classes are removed only for the selected importer.

Exit criteria:

- Importer public entry delegates to the Seed pipeline wrapper.
- Existing CLI output shape remains backward compatible.
- No unrelated importer is changed.
- Architecture tests prove the selected direct-stage importer no longer has report-specific adapter wrappers.

### Step 5a - Post-Implementation Architecture Scan And Conformance Review

After implementation filling / direct-stage binding, and before Step 6 guards and Step 7 full green, follow the canonical [shared migration SOP architecture gate](../shared-workbook-normalization/migration-sop.md#實作後架構掃描與設計符合性-gate). It applies to accounting and student consumers alike.

Required evidence:

- Use Roslyn semantic symbols / operations and actual MSBuild inputs to trace the public entry, executor definition argument, seven-role generic bindings, calls, construction and interface/delegate bindings.
- Compare approved expected architecture to actual nodes and relationships; inspect stage responsibilities, effects, dependency direction, multi-source composition, persistence boundary and additional entry points.
- Review new helpers / abstractions against design authorization and necessity. Static or visibility alone is not a violation; stage-internal use alone is not approval evidence. Composition already allowed by the design does not require a separate change proposal for each implementation.
- If the existing design can support the requirement, correct the drift. If it cannot, or forces concrete design smells, submit a reasoned design change and review it before updating contracts, tests and implementation.
- Save expected / actual / marked difference diagrams and findings with source location, governing contract / design, revision, verdict, review reference and analysis limits.

Exit criteria:

- Architecture verdict is PASS or PASS_WITH_CONDITIONS with no unresolved condition affecting current correctness or boundaries; otherwise FAIL blocks green / acceptance closeout.
- Necessary design changes are reviewed and the approved baseline is updated; the implementation itself is not treated as its own approval.
- Re-scan after corrections or any later test / acceptance fix affecting architecture.
- Finding an executor path is orchestration evidence, not proof of complete architectural conformance.

### Step 6 - Analyzer Guard

Update analyzer policy only as narrowly as required.

Required behavior:

- Direct concrete report stage behavior calls remain rejected.
- Guard the specific bypass / unapproved extension routes identified by Step 5a, including helper or persistence-port calls where relevant; do not implement a blanket static/public ban.
- Direct `[Stage].Execute()` calls remain rejected outside Seed DataPipeline stage implementations.
- Seed DataPipeline stage boundaries are the only approved exception.

Exit criteria:

- Analyzer tests cover positive and negative cases.
- Exception is documented as temporary migration policy until all adapter wrappers are removed.

### Step 7 - Functional And Unit Tests

Run importer-scoped tests first, then the full accounting CLI suite.

Required commands:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter <ImporterSpecificFilter>
dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Exit criteria:

- Importer-scoped tests pass.
- Analyzer tests pass.
- Full `src/cli` suite passes.

## 5. Acceptance Procedure

### Step 8 - JSON Acceptance

Run at least one real normalized workbook through JSON target.

Record:

- Workbook path.
- Sheet name.
- `success`.
- `sourceRowCount`.
- `preparedRowCount`.
- Public `StageTrace`.
- Output artifact path.

Exit criteria:

- JSON import succeeds.
- No database side effects occur.

### Step 9 - MSSQL Acceptance

Run the same workbook, or a documented paired workbook, through MSSQL target.

Record:

- Runtime profile.
- Target database/container.
- Insert/update counts.
- Committed row count.
- Public `StageTrace`.

Exit criteria:

- MSSQL import succeeds.
- Insert/update counts match contract expectation.

### Step 10 - Source-To-Database Verifier

Run the report-specific verifier where available.

Record:

- Source row count.
- Expanded row count.
- Database row count.
- Sequence value before and after import.
- Numeric sums.
- Mismatches.

Exit criteria:

- Verifier returns `success = true`.
- Numeric sums match.
- No unexpected LOG rows are created in insert-only scenarios.

## 6. QA Review Gate, Three Rounds

After implementation and acceptance, run the QA gate.

Each round must include:

- Existing reviewer: legacy parity, historical tests, migration patterns.
- Exploratory reviewer: edge cases, dependency restore, source profile risks, package portability.
- QA reviewer: weak tests, failure coverage, red/green evidence, acceptance sufficiency.

Exit criteria:

- Gate artifact exists.
- Verdict is `QA_PASS` or `QA_PASS_WITH_CONDITIONS`.
- Commit is blocked if unresolved conditions affect current importer correctness.

## 7. Documentation Closeout

Update all relevant documentation before commit:

- Architecture conformance report, diagrams, findings and necessary design-review references.
- Contract YAML.
- Contract narrative.
- Contract changelog.
- Test plan.
- Acceptance report.
- Worklog.
- Handoff.
- Seed adoption plan or this SOP if process changes.
- Agent-effectiveness evaluation in `infrastructure-seed-agent-effectiveness-evaluation.md`.

Exit criteria:

- Documentation states whether migration is adapter-mode, direct Seed-stage mode, or full replacement.
- Legacy removal conditions are still accurate.
- Any hook or environment exception is documented.
- The evaluation records whether `Infrastructure.Seed`, typed boundaries, contract traceability, analyzer guards, and acceptance evidence constrained agent implementation errors.

## 8. Agent-Effectiveness Evaluation

After JSON/MSSQL/verifier acceptance, evaluate the importer from the `Infrastructure.Seed` and contract-driven typed pipeline perspective.

This is not a legacy analysis step.

Required evaluation dimensions:

- Pipeline shape constraint.
- Typed boundary constraint.
- Contract-driven traceability.
- Agent shortcut prevention.
- Error localization and fail-stop.
- Acceptance strength.
- Seed API and adapter usability.

Write the result to `infrastructure-seed-agent-effectiveness-evaluation.md`.

Decision rules:

- Do not wait until all importers are migrated.
- Record every importer immediately after acceptance.
- Do not extract bottom-layer abstraction from one importer alone unless there is a correctness blocker.
- After 2 to 3 importers, review repeated findings and decide whether to change adapter abstraction, typed pipeline contracts, analyzer policy, or `Infrastructure.Seed`.

## 9. Commit And Push

Before commit:

```bash
git diff --check
git status --short
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Staging rule:

- Stage only the current importer migration batch.
- Do not stage unrelated handoff, primitive, local settings, or generated output.
- Confirm package artifacts are intentionally tracked when package mode is used.

Commit message must include:

- Change type and importer.
- Seed adapter, direct Seed-stage, or full replacement status.
- Verification commands.
- Real workbook acceptance summary.
- Any pre-commit hook exception and reason.

Exit criteria:

- Commit is created.
- Branch is pushed when requested.
- Remaining working tree items are known and explained.

## 10. Legacy Removal Procedure

Only start removal after all importers have completed Seed migration.

Required removal gates:

1. Every accounting importer has a Seed DataPipeline definition with the seven canonical roles.
2. Every importer passes JSON, MSSQL, and verifier acceptance where available.
3. Shared Seed adapter or direct Seed-stage implementation has replaced importer-specific duplication where useful.
4. No active runtime usage of local `TrackedPipelineExecutor` remains.
5. No active report stage depends on local `IPWeb.AccountingImport.Contracts.Pipeline.IStage`.
6. Replacement tests cover stage order, fail-stop behavior, error mapping, CLI trace projection, and data equivalence.
7. Dependency source is documented and reproducible without sibling checkout or submodule.

Verification commands:

```bash
rg "new TrackedPipelineExecutor|TrackedPipelineExecutor\\(" src/cli/src src/cli/tests
rg "IPWeb.AccountingImport.Contracts.Pipeline.IStage|using IPWeb.AccountingImport.Contracts.Pipeline" src/cli/src
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

After all gates pass, remove:

- Legacy-only tests with equivalent Seed-era replacements.
- Temporary analyzer exceptions that exist only for adapter mode.

Partial sunset already completed on 2026-04-28:

- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/TrackedPipelineExecutor.cs` was removed after all ten active accounting importers left the local executor boundary.
- `src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/MigratedImporterBoundaryTests.cs` was removed after its transition-only sunset condition was reached.
- Transition-only constructor tests that compared the old executor type name were removed after equivalent Seed pipeline boundary architecture coverage was added.
- `src/cli/src/IPWeb.AccountingImport.Contracts/Pipeline/IStage.cs` was removed after direct Seed-stage convergence started.

## 11. Current Pilot Status

截至2026-10-02，十條會計pipeline均為direct Seed stages，無剩餘adapter conversion。下一步依 [active audit board](../accounting/stage-role-refactor-2026-10-02/audit-board.yaml)，不是重新安排八條移轉。以下保留歷史證據，不能當作現況指令。

### Historical Snapshot

As of 2026-04-29:

- Current migrated importers: `financial-situation import`, `related-ratio import`, `balance-of-payments import`, `balance-sheet import`, `tuitions-fees-income import`, `cash-flows import`, `private-current-expenditure import`, `private-capital-expenditure import`, `private-all-incomes import`, and `web-address import`.
- Status: Seed adapter-mode completed for all ten active accounting importers; `cash-flows import` and `tuitions-fees-income import` are direct Seed-stage importers.
- Real workbook acceptance: W4 `財2-9/114年全部畫面`, W2 `財1-5`, W3 `財2-10`, W1 `財2-3`, W1 `財2-2`, W1 `財2-1`, W3 `財2-7`, W3 `財2-8`, W3 `財2-6`, W2 `財1-4`, and W3 `財2-4(0130已提供)` passed JSON, MSSQL insert, and verifier.
- Agent-effectiveness evaluation: recorded per migrated importer in `infrastructure-seed-agent-effectiveness-evaluation.md`.
- Legacy runtime status: local executor removed; local `IStage` removed; report behavior classes remain `[Stage]`-attributed. Cash-flow and tuition-fees-income stages implement Seed interfaces directly; remaining report behavior classes are invoked through Seed adapter stages. Active source and tests no longer contain the deleted local pipeline contract or transition-only constructor assertions.
- Next migration: convert the next selected adapter-mode importer to direct Seed-stage mode after contract review, red-first wrapper-removal coverage, and targeted functional/unit tests.
