# Private-All-Incomes Seed Adapter QA Review Gate

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Scope: QA gate for W3 `財2-6` `private-all-incomes import` Seed adapter migration.
- Changelog:
  - 1.0.0 / 2026-04-28: Added three-round Existing/Exploratory/QA review gate for W3 `財2-6`.

## Review Rule

The adapter migration must pass three QA review roles across three rounds:

- Existing reviewer: verifies parity with already implemented behavior and previous acceptance surface.
- Exploratory reviewer: probes weak assumptions, package/source boundaries, missing headers, row expansion, and shared-helper misuse.
- QA reviewer: rejects implementation-only tests and requires deterministic evidence across red-first, green, and acceptance.

## Round 1 - Test Design

### Existing Reviewer

- Status: pass with conditions.
- Required proof: Existing normalized workbook import assertions for row count, income type order, `YEAR_TYPE`, `DATA_SOURCE`, university key, amount values, and percent values must remain green.
- Required proof: Existing JSON and MSSQL provider-selected persistence behavior must remain unchanged.

### Exploratory Reviewer

- Status: pass with conditions.
- Required proof: The shared helper cannot reference private-all-incomes-specific types.
- Required proof: Missing required percent header halts before write stages.

### QA Reviewer

- Status: pass with conditions.
- Required proof: Red-first constructor-boundary test fails while `PrivateAllIncomesImporter` still accepts `TrackedPipelineExecutor`.
- Required proof: Green behavior tests must assert public `StageTrace` order, deterministic issue code, no persistence result, and no write-stage trace on validation failure.

## Round 2 - Implementation Gate

### Existing Reviewer

- Status: pass.
- Evidence: `PrivateAllIncomesImporterFunctionalTests` passed, 3 tests.

### Exploratory Reviewer

- Status: pass.
- Evidence: `AccountingSeedSupportBoundaryTests` passed after adding `PrivateAllIncomes` to migrated prefixes.

### QA Reviewer

- Status: pass.
- Evidence: `MigratedImporterBoundaryTests` includes `PrivateAllIncomesImporter -> PrivateAllIncomesSeedPipeline`; architecture suite passed, 6 tests.

## Round 3 - Closeout Gate

### Existing Reviewer

- Status: pass.
- Evidence: Real W3 `財2-6` JSON and MSSQL acceptance preserved 102 source rows to 816 prepared/database rows.

### Exploratory Reviewer

- Status: pass.
- Evidence: Source-to-MSSQL verifier passed against the imported normalized workbook path; row count, `SEQ_RPT`, and numeric sums for `RPT_SEQ`, `NT`, and `INCOMES_PERCENT` matched.
- Finding: Verifier must use the same normalized workbook path as CLI import for file-name-inferred fields.

### QA Reviewer

- Status: pass.
- Evidence: Full `src/cli` solution tests passed: analyzer 7, functional 53, architecture 6, integration 4, unit 107.
