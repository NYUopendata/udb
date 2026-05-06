# Related-Ratio Seed Adapter QA Review Gate

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Scope: QA gate for W2 `財1-5` `related-ratio import` Seed adapter-mode adoption.
- Changelog:
  - 1.0.0 / 2026-04-28: Recorded Existing, Exploratory, and QA reviewer gate checks across three rounds.

## Gate Rule

QA gate is not a single reviewer sign-off. It must run three reviewer roles across three rounds:

- Existing reviewer: compares against legacy behavior, existing tests, and completed accounting migration patterns.
- Exploratory reviewer: probes unknown risks, dependency restoration, failure modes, and weak architecture boundaries.
- QA reviewer: rejects weak tests, confirms GWT/AAA alignment, verifies red/green evidence, and checks acceptance sufficiency.

## Round 1 - Existing Behavior Parity

### Existing Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Existing tests asserted row expansion and percent conversion, but did not assert public stage trace order.
- Missing failure scenario: Missing required ratio header did not assert the exact halt point.
- Over-coupled assertion: Do not assert Seed concrete adapter class names in public behavior tests.
- Required red test: Migrated importer must not expose the local legacy executor dependency.
- Required acceptance evidence: Re-run related-ratio functional tests after adapter wiring.

### Exploratory Reviewer

- Verdict: pass with conditions.
- Weak-test finding: Constructor-boundary tests alone are insufficient; they need behavior tests for success and failure.
- Missing failure scenario: Missing required cash-flow ratio header must stop before write stages.
- Over-coupled assertion: Public CLI tests should assert `StageTrace` names, not Seed internal step object names.
- Required red test: Boundary test fails before implementation because `RelatedRatioImporter` still accepts the local executor.
- Required acceptance evidence: Capture the failing test before code changes and the green result after implementation.

### QA Reviewer

- Verdict: pass with conditions.
- Weak-test finding: A test that only checks no exception is not acceptable.
- Missing failure scenario: Deterministic issue code and field must be asserted for missing required ratio header.
- Over-coupled assertion: Do not use implementation-only checks as the sole evidence for Seed migration.
- Required red test: Boundary test plus behavior assertions are required before implementation closeout.
- Required acceptance evidence: Functional tests must prove row values, trace order, deterministic issue, and no persistence on failure.

## Round 2 - Failure And Side-Effect Guard

### Existing Reviewer

- Verdict: pass.
- Weak-test finding: Closed by public stage trace assertions on the successful import path.
- Missing failure scenario: Closed by missing required cash-flow ratio header failure.
- Over-coupled assertion: Behavior tests assert public traces and deterministic issues rather than Seed class names.
- Required red test: Captured for constructor boundary.
- Required acceptance evidence: Targeted related-ratio tests passed.

### Exploratory Reviewer

- Verdict: pass with follow-up.
- Weak-test finding: The constructor-boundary test is acceptable only because it is paired with success and failure behavior tests.
- Missing failure scenario: Closed; missing header returns no persistence result and stops after `ReadSource`.
- Over-coupled assertion: Seed `NotRun` remains internal and is not required in public CLI JSON.
- Required red test: Captured.
- Required acceptance evidence: Stage analyzer tests passed; adapter exception remains narrow.

### QA Reviewer

- Verdict: pass.
- Weak-test finding: Closed by row-value, trace-order, deterministic issue, and no-persistence assertions.
- Missing failure scenario: Full solution passed after adapter wiring.
- Over-coupled assertion: No legacy tests were deleted in this batch.
- Required red test: Covered by Round 1.
- Required acceptance evidence: Full CLI solution passed.

## Round 3 - Release Gate

### Existing Reviewer

- Verdict: pass.
- Weak-test finding: None after acceptance.
- Missing failure scenario: None blocking; JSON and MSSQL both completed with seven public traces.
- Over-coupled assertion: None.
- Required red test: None after green.
- Required acceptance evidence: Completed real W2 `財1-5` normalized workbook JSON/MSSQL acceptance.

### Exploratory Reviewer

- Verdict: pass with follow-up.
- Weak-test finding: The verifier can produce a false `DATA_SOURCE` mismatch if it reads the original workbook path while the CLI imported the normalized workbook path.
- Missing failure scenario: Source-to-database verifier covered 46 source rows, 184 database rows, sequence value, and numeric sums after adapter wiring.
- Over-coupled assertion: None.
- Required red test: None after green.
- Required acceptance evidence: Completed verifier with the actual normalized workbook used by CLI import.

### QA Reviewer

- Verdict: pass.
- Weak-test finding: None blocking after acceptance.
- Missing failure scenario: None blocking.
- Over-coupled assertion: None.
- Required red test: None after green.
- Required acceptance evidence: Agent-effectiveness evaluation must be updated before choosing the third importer.

## Gate Summary

- Current batch verdict: `QA_PASS`.
- Completed implementation closeout conditions: red-first boundary test captured, related-ratio functional tests green, analyzer tests green, full solution green, JSON/MSSQL acceptance complete, and source-to-database verifier green.
- Conditions before next importer: update the effectiveness evaluation with observed Seed/typed-pipeline benefit, adapter duplication, and the `DATA_SOURCE` verifier-path finding.
