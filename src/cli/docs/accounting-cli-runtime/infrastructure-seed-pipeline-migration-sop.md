# Infrastructure.Seed Pipeline Migration SOP

Document metadata:
- Version: 1.1.1
- Status: active
- Last updated: 2026-04-28
- Owner: Accounting CLI migration
- Scope: Accounting import pipeline migration from local legacy executor to `Infrastructure.Seed.DataPipeline`.
- Changelog:
  - 1.1.1 / 2026-04-28: Updated current pilot status after the ninth Seed adapter importer completed.
  - 1.1.0 / 2026-04-28: Added the mandatory agent-effectiveness evaluation step after each importer acceptance.
  - 1.0.0 / 2026-04-27: Established the standard operating procedure for adapter-mode migration, acceptance, and legacy removal gates.

## 1. Purpose

This SOP defines the repeatable process for replacing accounting import pipeline orchestration with `Infrastructure.Seed.DataPipeline`.

The expected migration path is gradual:

1. Start with adapter mode.
2. Keep legacy stage behavior stable while Seed owns orchestration.
3. Repeat importer by importer with contract, tests, acceptance, and review gates.
4. Remove legacy runtime only after all removal gates pass.

## 2. Non-Goals

This SOP does not authorize immediate deletion of all legacy pipeline code.

Do not remove the local legacy executor, local `IStage` contract, or legacy-only tests until every importer has completed Seed migration and equivalent tests exist.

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
- Existing public CLI outcome remains stable.
- Public `StageTrace` compatibility is explicitly stated.
- Legacy stage calls are allowed only inside Seed adapter boundary during adapter mode.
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
- Analyzer rejects direct legacy stage execution outside the approved adapter boundary.
- Analyzer allows only the Seed adapter boundary.

Exit criteria:

- Red evidence is captured or explicitly reconstructed and documented.
- Tests fail for the expected reason before implementation.

### Step 5 - Add Seed Pipeline Adapter

Create an importer-specific Seed pipeline wrapper.

Adapter-mode rules:

- Seed definition owns the canonical seven-stage role order.
- Existing legacy stage classes remain the behavior source.
- Legacy `Execute()` calls are wrapped only inside Seed adapter code.
- Adapter maps legacy success and validation failures to Seed result semantics.
- Adapter maps Seed execution result back to the existing CLI outcome type.

Exit criteria:

- Importer public entry delegates to the Seed pipeline wrapper.
- Existing CLI output shape remains backward compatible.
- No unrelated importer is changed.

### Step 6 - Analyzer Guard

Update analyzer policy only as narrowly as required.

Required behavior:

- Direct concrete legacy stage calls remain rejected.
- Direct interface-typed `IStage<TInput,TOutput>.Execute()` calls remain rejected.
- Seed adapter boundary is the only approved exception.

Exit criteria:

- Analyzer tests cover positive and negative cases.
- Exception is documented as temporary adapter-mode policy.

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

- Documentation states whether migration is adapter-mode or full replacement.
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
- Seed adapter or full replacement status.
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

- `src/cli/src/IPWeb.AccountingImport.Cli/Accounting/TrackedPipelineExecutor.cs`
- `src/cli/src/IPWeb.AccountingImport.Contracts/Pipeline/IStage.cs`
- Legacy-only tests with equivalent Seed-era replacements.
- Temporary analyzer exceptions that exist only for adapter mode.

## 11. Current Pilot Status

As of 2026-04-28:

- Current migrated importers: `financial-situation import`, `related-ratio import`, `balance-of-payments import`, `balance-sheet import`, `tuitions-fees-income import`, `cash-flows import`, `private-current-expenditure import`, `private-capital-expenditure import`, and `private-all-incomes import`.
- Status: Seed adapter-mode completed for the nine listed importers.
- Real workbook acceptance: W4 `財2-9/114年全部畫面`, W2 `財1-5`, W3 `財2-10`, W1 `財2-3`, W1 `財2-2`, W1 `財2-1`, W3 `財2-7`, W3 `財2-8`, and W3 `財2-6` passed JSON, MSSQL insert, and verifier.
- Agent-effectiveness evaluation: recorded per migrated importer in `infrastructure-seed-agent-effectiveness-evaluation.md`.
- Legacy runtime status: not removed.
- Next migration: select the next remaining importer and repeat this SOP from Step 1.
