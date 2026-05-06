# Web-Address Seed Adapter QA Review Gate

Document metadata:
- Version: 1.0.1
- Status: active
- Last updated: 2026-04-30
- Scope: QA gate for shared W2 `財1-4` and W3 `財2-4(0130已提供)` `web-address import` Seed adapter migration.
- Changelog:
  - 1.0.1 / 2026-04-30: Updated required proof wording after HEIP ERD confirmed `ACCOUNTING_WEB_ADDRESS.YEAR` is not nullable.
  - 1.0.0 / 2026-04-28: Added three-round Existing/Exploratory/QA review gate for shared web-address importer and local executor sunset cleanup.

## Review Rule

The adapter migration must pass three QA review roles across three rounds:

- Existing reviewer: verifies parity with already implemented shared W2/W3 behavior and previous acceptance surface.
- Exploratory reviewer: probes weak assumptions, package/source boundaries, missing headers, shared destination behavior, and sunset cleanup.
- QA reviewer: rejects implementation-only tests and requires deterministic evidence across red-first, green, acceptance, and cleanup.

## Round 1 - Test Design

### Existing Reviewer

- Status: pass with conditions.
- Required proof: Existing W2 `財1-4` and W3 `財2-4(0130已提供)` import assertions for row count, required year, university key, data source, and web address must remain green.
- Required proof: Existing JSON and MSSQL provider-selected persistence behavior must remain unchanged.

### Exploratory Reviewer

- Status: pass with conditions.
- Required proof: The shared helper cannot reference web-address-specific types.
- Required proof: Missing required school-code header halts before write stages.
- Required proof: W2 and W3 both continue to use one shared importer and one target table.

### QA Reviewer

- Status: pass with conditions.
- Required proof: Red-first constructor-boundary test fails while `WebAddressImporter` still accepts `TrackedPipelineExecutor`.
- Required proof: Green behavior tests must assert public `StageTrace` order, deterministic issue code, no persistence result, and no write-stage trace on validation failure.

## Round 2 - Implementation Gate

### Existing Reviewer

- Status: pass.
- Evidence: `WebAddressImporterFunctionalTests` passed, 5 tests.

### Exploratory Reviewer

- Status: pass.
- Evidence: `AccountingSeedSupportBoundaryTests` passed after adding `WebAddress` to migrated prefixes.

### QA Reviewer

- Status: pass.
- Evidence: The transition boundary test reached sunset after `WebAddressImporter` migrated. The local executor and the transition test were removed, then architecture tests passed, 5 tests.

## Round 3 - Closeout Gate

### Existing Reviewer

- Status: pass.
- Evidence: Real W2 `財1-4` JSON and MSSQL acceptance preserved 46 source rows to 46 prepared/database rows.
- Evidence: Real W3 `財2-4(0130已提供)` JSON and MSSQL acceptance preserved 104 source rows to 104 prepared/database rows.

### Exploratory Reviewer

- Status: pass.
- Evidence: Source-to-MSSQL verifier passed for both normalized workbook paths; row count, `SEQ_RPT`, and numeric sums for `RPT_SEQ` matched.
- Finding: Verifier password must be provided explicitly through `--password` or `MSSQL_SA_PASSWORD`.

### QA Reviewer

- Status: pass.
- Evidence: Targeted web-address functional tests passed, architecture tests passed after sunset cleanup, final `src/cli` suite passed, and final cleanup returned `SEQ_RPT` to 0.
