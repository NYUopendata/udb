# Tuitions-Fees-Income Seed Adapter QA Review Gate

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Scope: QA gate for `accounting.tuitions_fees_income.import` Seed adapter migration.
- Changelog:
  - 1.0.0 / 2026-04-28: Added three-round Existing/Exploratory/QA review gate for W1 `財2-2`.

## Review Rule

The adapter migration must pass three QA review roles across three rounds:

- Existing reviewer: verifies parity with already implemented behavior and previous acceptance surface.
- Exploratory reviewer: probes weak assumptions, package/source boundaries, missing headers, and shared-helper misuse.
- QA reviewer: rejects implementation-only tests and requires deterministic evidence across red-first, green, and acceptance.

## Round 1 - Test Design

### Existing Reviewer

- Status: pass with conditions.
- Required proof: Existing normalized workbook import assertions for row count, table name, `YEAR_TYPE`, `DATA_SOURCE`, university key, tuition income, total income, and income percent must remain green.
- Required proof: Legacy non-percent header behavior still multiplies fractional values by 100.

### Exploratory Reviewer

- Status: pass with conditions.
- Required proof: The shared helper cannot reference tuition-fees-income-specific types.
- Required proof: Missing `總收入` halts after `ReadSource` and before `PrepareWrite`.

### QA Reviewer

- Status: pass with conditions.
- Required proof: Red-first constructor-boundary test fails while `TuitionsFeesIncomeImporter` still accepts `TrackedPipelineExecutor`.
- Required proof: Green behavior tests must assert public `StageTrace` order, deterministic issue code, no persistence result, and no write-stage trace on validation failure.

## Round 2 - Implementation Gate

### Existing Reviewer

- Status: pass.
- Evidence: `TuitionsFeesIncomeImporterFunctionalTests` passed, 4 tests.

### Exploratory Reviewer

- Status: pass.
- Evidence: `AccountingSeedSupportBoundaryTests` passed inside the architecture suite after adding `TuitionsFeesIncome` to migrated prefixes.

### QA Reviewer

- Status: pass.
- Evidence: `MigratedImporterBoundaryTests` includes `TuitionsFeesIncomeImporter -> TuitionsFeesIncomeSeedPipeline`; architecture suite passed, 6 tests.

## Round 3 - Closeout Gate

### Existing Reviewer

- Status: pass.
- Evidence: Real W1 `財2-2` JSON and MSSQL acceptance preserved 102 source rows to 102 prepared/database rows.

### Exploratory Reviewer

- Status: pass.
- Evidence: Source-to-MSSQL verifier passed against the imported normalized workbook path; row count, `SEQ_RPT`, and numeric sums for `TUITION_INCOME`, `TOTAL_INCOME`, and `INCOME_PERCENT` matched.
- Finding: Verifier must use the same normalized workbook path as CLI import for file-name-inferred fields.

### QA Reviewer

- Status: pass.
- Evidence: Full `src/cli` solution tests passed: analyzer 7, functional 49, architecture 6, integration 4, unit 107.
