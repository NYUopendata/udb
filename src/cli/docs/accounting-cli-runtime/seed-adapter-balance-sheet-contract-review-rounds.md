# Balance-Sheet Seed Adapter Contract Review Rounds

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Scope: `accounting.balance_sheet.import` 1.2.0 Seed adapter amendment.
- Changelog:
  - 1.0.0 / 2026-04-28: Recorded PO, system architecture, and QA contract review across three rounds for W1 `財2-3` Seed adapter adoption.

## Review Rule

Every contract amendment in this batch must pass three review roles across three rounds before implementation closeout:

- PO review: business semantics, source meaning, operator-visible compatibility, and acceptance expectation.
- System Architecture review: runtime authority, dependency direction, adapter boundary, package strategy, shared helper use, and legacy removal rule.
- QA review: testability, red-first evidence, failure scenarios, acceptance data, and weak-test rejection.

## Round 1 - Scope And Risk Discovery

### PO Review

- Status: pass with conditions.
- Finding: W1 `財2-3` is already implemented and accepted; Seed adoption must not change one-source-row to one-target-row mapping, amount parsing, percent handling, or target table values.
- Finding: Public CLI outcome compatibility matters because acceptance scripts consume row counts, table name, issues, persistence summary, and `StageTrace`.
- Decision: Seed may own orchestration only. Existing balance-sheet semantics remain the behavior authority in this batch.
- Required contract change: Add adapter-mode scope, stage order, fail-stop policy, shared helper binding, and public trace projection to `accounting.balance_sheet.import`.
- Required test or acceptance change: Add success trace order and missing-assets-header halt assertions.
- Unresolved risk: Seed internal `NotRun` status is still not part of public CLI JSON.

### System Architecture Review

- Status: pass with conditions.
- Finding: This is the fourth importer using `Infrastructure.Seed.DataPipeline` and the first importer after extracting `AccountingSeedPipelineSupport`.
- Finding: The migrated importer must not keep the local executor as a constructor dependency.
- Decision: Use adapter mode for `balance-sheet import`, reuse `AccountingSeedPipelineSupport`, keep report-specific stages and prepare/commit/project wrappers local.
- Required contract change: Bind `balance-sheet import` to Seed adapter mode and reference the legacy removal gates.
- Required test or acceptance change: Add a red-first boundary test proving the migrated importer no longer accepts the local executor.
- Unresolved risk: Other importers still require the local executor until they migrate.

### QA Review

- Status: pass with conditions.
- Finding: Existing tests proved row mapping and percent behavior, but did not prove the importer had moved away from the local executor or that fail-stop projection is preserved under Seed.
- Finding: A missing required assets header is the lowest-risk fail-stop case because it should halt after source read and before write stages.
- Decision: Require one red-first boundary test and observable behavior tests before code changes.
- Required contract change: Add required Seed adapter test scenarios to the contract YAML.
- Required test or acceptance change: Capture the failing boundary test before adapter implementation.
- Unresolved risk: Real MSSQL acceptance depends on local docker/database readiness.

## Round 2 - Amendment Tightening

### PO Review

- Status: pass.
- Finding: The report remains W1 `財2-3`, source config `accounting-balance-sheet`, and target table `ACCOUNTING_BALANCE_SHEET`.
- Decision: No data-shape, percent parsing, or persistence contract changes are allowed in this adapter amendment.
- Required contract change: Keep the narrative explicit that header validation, one-row mapping, amount/percent parsing, and persistence remain unchanged.
- Required test or acceptance change: Existing balance-sheet value assertions must remain green.
- Unresolved risk: None for business semantics.

### System Architecture Review

- Status: pass with conditions.
- Finding: Package-based `Infrastructure.Seed` 3.2.0 dependency already exists and must remain the shared runtime foundation.
- Finding: The adapter should project legacy-compatible successful stage traces without exposing Seed implementation names.
- Decision: Do not add a second package or submodule. Reuse existing repo-local package source and `AccountingSeedPipelineSupport`.
- Required contract change: Keep the runtime reference pointed to `accounting.cli_runtime.environment`.
- Required test or acceptance change: Run targeted balance-sheet tests, migrated-importer boundary tests, and shared-helper boundary tests after wiring.
- Unresolved risk: Service registration duplication remains local by design until another importer confirms it should be abstracted.

### QA Review

- Status: pass with conditions.
- Finding: Tests that only inspect constructor dependencies are weak unless paired with observable behavior.
- Decision: Keep the constructor-boundary red test, but require row-value, trace-order, deterministic issue, and no-persistence assertions as the behavior proof.
- Required contract change: None after Round 1.
- Required test or acceptance change: The missing-assets-header test must assert `MissingRequiredHeader`, `ReadSource`-only trace, and no persistence result.
- Unresolved risk: Full solution tests may expose unrelated environment-sensitive failures.

## Round 3 - Sign-Off Before Implementation Closeout

### PO Review

- Status: pass.
- Finding: W1 `財2-3` row semantics stayed unchanged after adapter wiring: 102 source rows mapped to 102 `ACCOUNTING_BALANCE_SHEET` rows.
- Finding: Public CLI output stayed compatible: table name, source count, prepared count, persistence summary, issue array, and seven successful stage traces remained observable.
- Decision: Business-facing behavior is accepted for Seed adapter mode.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed real normalized W1 `財2-3` JSON and MSSQL acceptance.
- Unresolved risk: None for report semantics.

### System Architecture Review

- Status: pass.
- Finding: `BalanceSheetImporter` no longer accepts `TrackedPipelineExecutor`; orchestration is now delegated to a Seed DataPipeline definition.
- Finding: `BalanceSheetSeedPipeline` uses `AccountingSeedPipelineSupport`; report-specific prepare/commit/project wrappers remain local.
- Finding: `MigratedImporterBoundaryTests` includes `BalanceSheetImporter -> BalanceSheetSeedPipeline`; shared support boundary tests remain green.
- Decision: Keep the local executor for non-migrated importers. Do not remove legacy pipeline files in this batch.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed the constructor-boundary red-first test and green rerun.
- Unresolved risk: Service registration duplication remains visible and should be revisited after another importer.

### QA Review

- Status: pass.
- Finding: Red-first boundary evidence was captured before implementation and turned green after adapter wiring.
- Finding: Balance-sheet functional tests, stage analyzer tests, architecture tests, full CLI solution tests, JSON acceptance, MSSQL acceptance, and source-to-database verifier all passed.
- Finding: First verifier run against the original workbook path produced false `YEAR_TYPE` and `DATA_SOURCE` mismatches; rerun against the imported normalized workbook path passed.
- Decision: This contract amendment may close with `QA_PASS`.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed.
- Unresolved risk: Future verifier runs for file-name-inferred fields must use the same workbook path as the CLI import.
