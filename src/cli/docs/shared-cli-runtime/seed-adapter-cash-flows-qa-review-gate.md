# Cash-Flows Seed Adapter QA Review Gate

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Scope: QA gate for `accounting.cash_flows_statement.import` Seed adapter migration.
- Changelog:
  - 1.0.0 / 2026-04-28: Added three-round Existing/Exploratory/QA review gate for W1 `財2-1`.

## Review Rule

The adapter migration must pass three QA review roles across three rounds:

- Existing reviewer: verifies parity with already implemented behavior and previous acceptance surface.
- Exploratory reviewer: probes weak assumptions, package/source boundaries, missing headers, dry-run rules, and shared-helper misuse.
- QA reviewer: rejects implementation-only tests and requires deterministic evidence across red-first, green, and acceptance.

## Round 1 - Test Design

### Existing Reviewer

- Status: pass with conditions.
- Required proof: Existing normalized workbook import assertions for row count, `YEAR_TYPE`, `DATA_SOURCE`, university key, and cash-flow amounts must remain green.
- Required proof: Existing dry-run and provider-selected persistence behavior must remain unchanged.

### Exploratory Reviewer

- Status: pass with conditions.
- Required proof: The shared helper cannot reference cash-flow-specific types.
- Required proof: Missing business cash-flow header halts after `ReadSource` and before `PrepareWrite`.

### QA Reviewer

- Status: pass with conditions.
- Required proof: Red-first constructor-boundary test fails while `CashFlowsImporter` still accepts `TrackedPipelineExecutor`.
- Required proof: Green behavior tests must assert public `StageTrace` order, deterministic issue code, no persistence result, and no write-stage trace on validation failure.

## Round 2 - Implementation Gate

### Existing Reviewer

- Status: pass.
- Evidence: `CashFlowsImporterFunctionalTests` passed, 5 tests.

### Exploratory Reviewer

- Status: pass.
- Evidence: `AccountingSeedSupportBoundaryTests` passed after adding `CashFlows` to migrated prefixes and renaming the shared exception to `AccountingImportException`.

### QA Reviewer

- Status: pass.
- Evidence: `MigratedImporterBoundaryTests` includes `CashFlowsImporter -> CashFlowsSeedPipeline`; architecture suite passed, 6 tests.

## Round 3 - Closeout Gate

### Existing Reviewer

- Status: pass.
- Evidence: Real W1 `財2-1` JSON and MSSQL acceptance preserved 102 source rows to 102 prepared/database rows.

### Exploratory Reviewer

- Status: pass.
- Evidence: Source-to-MSSQL verifier passed against the imported normalized workbook path; row count, `SEQ_RPT`, and numeric sums for cash-flow amount columns matched.
- Finding: Verifier must use the same normalized workbook path as CLI import for file-name-inferred fields.

### QA Reviewer

- Status: pass.
- Evidence: Full `src/cli` solution tests passed: analyzer 7, functional 50, architecture 6, integration 4, unit 107.
