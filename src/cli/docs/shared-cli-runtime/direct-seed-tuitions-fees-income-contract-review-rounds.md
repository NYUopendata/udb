# Direct Seed Tuitions-Fees-Income Contract Review Rounds

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-29
- Scope: `accounting.tuitions_fees_income.import` 1.2.0 direct Seed-stage convergence.

## Round 1 - Scope Review

### PO Review

- Verdict: pass.
- Finding: Direct Seed-stage convergence must not change W1 `財2-2` source interpretation, target table, public CLI outcome, JSON behavior, MSSQL behavior, or source-to-database acceptance meaning.
- Required change: Contract 1.2.0 must state runtime-only conversion.

### System Architecture Review

- Verdict: pass with condition.
- Finding: Tuition-fees-income may remove adapter wrappers after cash-flow proved the pattern, but global adapter-mode support cannot be removed until all remaining report wrappers are converted.
- Required change: Architecture guard must prove no `TuitionsFeesIncomeSeed*Stage` wrapper remains while other reports may still be adapter-mode.

### QA Review

- Verdict: pass.
- Finding: Existing tuition-fees-income functional tests already cover successful seven-stage trace and missing-`總收入` fail-stop before write stages.
- Required change: Add a red-first architecture test for absence of tuition-fees-income adapter wrappers.

## Round 2 - Implementation Review

### PO Review

- Verdict: pass.
- Finding: No business mapping, percent parsing, table destination, or persistence contract change is introduced.

### System Architecture Review

- Verdict: pass.
- Finding: `TuitionsFeesIncomeSeedPipeline` binds report stages directly through Seed stage interfaces.
- Deferred condition: Do not remove adapter exception from analyzer until all remaining report wrappers are gone.

### QA Review

- Verdict: pass.
- Finding: Red-first architecture test failed before implementation because `TuitionsFeesIncomeSeed*Stage` wrappers existed.

## Round 3 - Closeout Review

### PO Review

- Verdict: pass.
- Evidence required: existing tuition-fees-income functional tests pass.

### System Architecture Review

- Verdict: pass.
- Evidence required: architecture test proves the tuition-fees-income direct Seed slice has no adapter wrappers.

### QA Review

- Verdict: pass.
- Evidence required: targeted tuition-fees-income functional tests and full suite pass before commit.
