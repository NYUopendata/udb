# Seed Adapter QA Review Gate

Document metadata:
- Version: 1.1.0
- Status: active
- Last updated: 2026-04-27
- Scope: QA gate for `financial-situation import` Seed adapter-mode adoption.
- Changelog:
  - 1.1.0 / 2026-04-27: Closed the real workbook acceptance condition with W4 `財2-9/114年全部畫面` JSON, MSSQL insert, and verifier evidence.
  - 1.0.0 / 2026-04-27: Recorded Existing, Exploratory, and QA reviewer gate checks across three rounds.

## Gate Rule

QA gate is not a single reviewer sign-off. It must run three reviewer roles across three rounds:

- Existing reviewer: compares against legacy behavior, existing tests, and completed migration patterns.
- Exploratory reviewer: probes unknown risks, edge cases, dependency restoration, and failure modes.
- QA reviewer: rejects weak tests, confirms GWT/AAA alignment, verifies red/green evidence, and checks acceptance sufficiency.

Each round records weak-test findings, missing failure scenarios, over-coupled assertions, required red tests, required acceptance evidence, and verdict.

## Round 1 - Existing Behavior Parity

### Existing Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Previous financial-situation tests asserted expanded row values but not public stage trace order.
- Missing failure scenario: Existing count mismatch and missing-header tests did not assert where the pipeline halted.
- Over-coupled assertion: Do not assert Seed concrete class names in public CLI tests; assert public trace and outcome behavior.
- Required red test: Successful import should require seven public stage traces in legacy order.
- Required acceptance evidence: Re-run financial-situation functional tests after adapter wiring.

### Exploratory Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Dependency strategy can pass locally if restore assets still point at sibling source.
- Missing failure scenario: Package restore through repo-local source must be tested explicitly.
- Over-coupled assertion: Avoid assuming a sibling `kernal` checkout exists.
- Required red test: Restore must fail without a declared package source; then pass with `src/cli/NuGet.config`.
- Required acceptance evidence: Run full solution test with restore, not only `--no-restore`.

### QA Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Adapter analyzer allowance could hide general direct-stage calls.
- Missing failure scenario: Interface-typed `IStage<TInput,TOutput>.Execute` direct calls must also be rejected.
- Over-coupled assertion: Adapter allowance should be based on Seed DataPipeline interface boundary, not arbitrary class naming alone.
- Required red test: Interface-typed direct stage call reports `IPAC013`.
- Required acceptance evidence: Analyzer test suite passes after adding the guard.

## Round 2 - Failure And Side-Effect Guard

### Existing Reviewer

- Verdict: pass.
- Weak-test finding: None after stage trace assertions were added.
- Missing failure scenario: The private CPA audit count mismatch must not reach `ShapeTarget`, `PrepareWrite`, or `Commit`.
- Over-coupled assertion: Do not assert Seed internal `NotRun` traces until they are public contract.
- Required red test: Count mismatch outcome traces stop after `Validate`.
- Required acceptance evidence: Persistence recorder remains untouched on failure.

### Exploratory Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Missing header failure may happen before source row count is known.
- Missing failure scenario: Missing required trace header should stop after `ReadSource`.
- Over-coupled assertion: Do not require `PrepareWrite` absence only; assert the exact public successful trace projection for this failure.
- Required red test: Missing required header outcome traces equal `ReadSource`.
- Required acceptance evidence: Functional test confirms no persistence result.

### QA Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Tests should not only verify no exception; they must assert deterministic issue code.
- Missing failure scenario: Unexpected exception mapping remains covered only through generic mapper behavior.
- Over-coupled assertion: Avoid checking private adapter context internals in functional tests.
- Required red test: Missing header retains `MissingRequiredHeader` issue and field.
- Required acceptance evidence: Full functional tests pass.

## Round 3 - Release Gate

### Existing Reviewer

- Verdict: pass.
- Weak-test finding: No blocker in current existing behavior tests.
- Missing failure scenario: Closed by the W4 `財2-9/114年全部畫面` real workbook JSON, MSSQL insert, and verifier acceptance run.
- Over-coupled assertion: None.
- Required red test: None for this gate.
- Required acceptance evidence: Completed; the verifier matched 36 source rows, 100 expanded database rows, and numeric sums for `COUNT`, `RPT_SEQ`, and `YEAR`.

### Exploratory Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Package provenance is local.
- Missing failure scenario: Future machines need `src/cli/packages` tracked and `NuGet.config` unignored.
- Over-coupled assertion: None.
- Required red test: None after restore passed with repo-local package source.
- Required acceptance evidence: `git status --ignored` confirms `src/cli/NuGet.config` and required nupkg files are not ignored.

### QA Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Red-first evidence is reconstructed for the uncommitted batch rather than captured before every implementation edit.
- Missing failure scenario: The next importer must restart from contract amendment and red-first before code edits.
- Over-coupled assertion: None.
- Required red test: For the next importer, add failing Seed adapter tests before implementation.
- Required acceptance evidence: Current batch may commit only after review artifacts, test evidence, and package artifacts are staged together.

## Gate Summary

- Current batch verdict: `QA_PASS`.
- Conditions before commit: stage only this Seed adapter batch, exclude unrelated `src/cli/docs/handoff-to-kernal/`, and keep package artifacts plus `NuGet.config`.
- Conditions before next importer: start from contract amendment plus red-first tests, then repeat three-round contract review and three-round QA review gate before implementation closeout.
