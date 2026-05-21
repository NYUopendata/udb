# Direct Seed Cash-Flows Contract Review Rounds

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-29
- Scope: `accounting.cash_flows_statement.import` 3.4.0 direct Seed-stage convergence.

## Round 1 - Scope Review

### PO Review

- Verdict: pass.
- Finding: Direct Seed-stage convergence must not change 財2-1 source interpretation, target table, public CLI outcome, JSON behavior, MSSQL behavior, or source-to-database acceptance meaning.
- Required change: Contract 3.4.0 must state runtime-only conversion.

### System Architecture Review

- Verdict: pass with condition.
- Finding: Cash-flow may remove adapter wrappers first, but global analyzer adapter exception cannot be removed until the remaining report wrappers are converted.
- Required change: Architecture guard must prove no `CashFlowsSeed*Stage` wrapper remains while other reports may still be adapter-mode.

### QA Review

- Verdict: pass.
- Finding: Existing cash-flow functional tests already cover successful seven-stage trace and fail-stop before write stages.
- Required change: Add a red-first architecture test for absence of cash-flow adapter wrappers.

## Round 2 - Implementation Review

### PO Review

- Verdict: pass.
- Finding: No business mapping or persistence contract change is introduced.

### System Architecture Review

- Verdict: pass.
- Finding: `CashFlowsSeedPipeline` binds the report stages directly through Seed stage interfaces.
- Deferred condition: Do not remove adapter exception from analyzer until all remaining report wrappers are gone.

### QA Review

- Verdict: pass.
- Finding: Red-first architecture test failed before implementation because `CashFlowsSeed*Stage` wrappers existed.

## Round 3 - Closeout Review

### PO Review

- Verdict: pass.
- Evidence required: existing cash-flow functional tests pass.

### System Architecture Review

- Verdict: pass.
- Evidence required: architecture test proves the cash-flow direct Seed slice has no adapter wrappers.

### QA Review

- Verdict: pass.
- Evidence required: targeted cash-flow functional tests and related unit tests pass before full suite.
