# Web-Address Seed Adapter Contract Review Rounds

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Scope: `accounting.web_address.import` 1.1.0 Seed adapter amendment.
- Changelog:
  - 1.0.0 / 2026-04-28: Recorded PO, system architecture, and QA contract review across three rounds for shared W2 `財1-4` and W3 `財2-4(0130已提供)` Seed adapter adoption.

## Review Rule

Every contract amendment in this batch must pass three review roles across three rounds before implementation closeout:

- PO review: business semantics, shared W2/W3 destination, operator-visible compatibility, and acceptance expectation.
- System Architecture review: runtime authority, dependency direction, adapter boundary, package strategy, sunset cleanup, and remaining legacy contracts.
- QA review: testability, red-first evidence, failure scenarios, acceptance data, and weak-test rejection.

## Round 1 - Scope And Risk Discovery

### PO Review

- Status: pass with conditions.
- Finding: W2 `財1-4` and W3 `財2-4(0130已提供)` are the same business destination, `ACCOUNTING_WEB_ADDRESS`; Seed adoption must not split them into separate persistence behavior.
- Finding: Public CLI outcome compatibility matters because acceptance scripts consume row counts, table name, issues, persistence summary, and `StageTrace`.
- Decision: Seed may own orchestration only. Existing web-address semantics remain the behavior authority in this batch.
- Required contract change: Add adapter-mode scope, stage order, fail-stop policy, shared helper binding, and public trace projection to `accounting.web_address.import`.
- Required test or acceptance change: Add constructor-boundary and public stage trace assertions for the shared importer.
- Unresolved risk: Seed internal `NotRun` status is still not part of public CLI JSON.

### System Architecture Review

- Status: pass with conditions.
- Finding: This is the tenth accounting importer using `Infrastructure.Seed.DataPipeline` and the final active importer still using the local executor boundary.
- Finding: The migrated importer must not keep the local executor as a constructor dependency.
- Decision: Use adapter mode for `web-address import`, reuse `AccountingSeedPipelineSupport`, keep report-specific stages and prepare/commit/project wrappers local.
- Required contract change: Bind `web-address import` to Seed adapter mode and document that local executor sunset cleanup occurs in this batch.
- Required test or acceptance change: Add red-first boundary evidence and rerun architecture tests after deleting the transition test.
- Unresolved risk: Local `IStage` remains because report stages still serve as adapter behavior sources.

### QA Review

- Status: pass with conditions.
- Finding: Existing tests proved shared W2/W3 mapping and persistence behavior, but did not prove the importer had moved away from the local executor.
- Finding: Missing school-code header is the lowest-risk fail-stop case because it should halt after source read and before write stages.
- Decision: Require red-first boundary and observable behavior tests before code closeout.
- Required contract change: Add required Seed adapter test scenarios to the contract YAML.
- Required test or acceptance change: Capture failing boundary tests before adapter implementation.
- Unresolved risk: Real MSSQL acceptance depends on local docker/database readiness.

## Round 2 - Amendment Tightening

### PO Review

- Status: pass.
- Finding: The report remains shared across W2 `財1-4` and W3 `財2-4(0130已提供)` with target table `ACCOUNTING_WEB_ADDRESS`.
- Decision: No data-shape, web-address normalization, university lookup, key allocation, or persistence contract changes are allowed in this adapter amendment.
- Required contract change: Keep the narrative explicit that header validation, mapping, write-plan shape, and persistence remain unchanged.
- Required test or acceptance change: Existing W2/W3 value and persistence assertions must remain green.
- Unresolved risk: None for business semantics.

### System Architecture Review

- Status: pass with conditions.
- Finding: Package-based `Infrastructure.Seed` 3.2.0 dependency already exists and must remain the shared runtime foundation.
- Finding: The adapter should project legacy-compatible successful stage traces without exposing Seed implementation names.
- Decision: Do not add a second package or submodule. Reuse existing repo-local package source and `AccountingSeedPipelineSupport`.
- Required contract change: Keep the runtime reference pointed to `accounting.cli_runtime.environment`.
- Required test or acceptance change: Run targeted web-address tests and shared-helper boundary tests after wiring.
- Unresolved risk: Service registration duplication remains local by design until direct Seed-stage convergence is planned.

### QA Review

- Status: pass with conditions.
- Finding: Tests that only inspect constructor dependencies are weak unless paired with observable behavior.
- Decision: Keep the constructor-boundary red test, but require W2/W3 behavior, trace-order, deterministic issue, and no-persistence assertions as behavior proof.
- Required contract change: None after Round 1.
- Required test or acceptance change: The missing-header case must assert `MissingRequiredHeader`, no persistence result, and no write-stage trace.
- Unresolved risk: The transition boundary test must be deleted if it reaches sunset after this importer.

## Round 3 - Sign-Off Before Implementation Closeout

### PO Review

- Status: pass.
- Finding: Shared W2/W3 row semantics stayed unchanged after adapter wiring: W2 46 rows and W3 104 rows mapped one-to-one into `ACCOUNTING_WEB_ADDRESS`.
- Finding: Public CLI output stayed compatible: table name, source count, prepared count, persistence summary, issue array, and seven successful stage traces remained observable.
- Decision: Business-facing behavior is accepted for Seed adapter mode.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed real normalized W2 and W3 JSON plus MSSQL acceptance.
- Unresolved risk: None for report semantics.

### System Architecture Review

- Status: pass.
- Finding: `WebAddressImporter` no longer accepts `TrackedPipelineExecutor`; orchestration is now delegated to a Seed DataPipeline definition.
- Finding: `WebAddressSeedPipeline` uses `AccountingSeedPipelineSupport`; report-specific prepare/commit/project wrappers remain local.
- Finding: The local `TrackedPipelineExecutor` and `MigratedImporterBoundaryTests` were removed after the sunset condition was reached.
- Decision: Keep local `IStage` until report stages are no longer adapter-mode behavior sources.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed the constructor-boundary red-first test, green rerun, architecture rerun, and sunset cleanup.
- Unresolved risk: Direct Seed-stage convergence still needs a separate plan before deleting `IStage` and adapter exceptions.

### QA Review

- Status: pass.
- Finding: Red-first boundary evidence was captured before implementation and turned green after adapter wiring.
- Finding: Web-address functional tests, architecture tests, JSON acceptance, MSSQL acceptance, and source-to-database verifier all passed.
- Finding: The verifier initially failed only because Python did not receive the MSSQL password; rerun with the test DB credential passed for both variants.
- Decision: This contract amendment may close with `QA_PASS`.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed.
- Unresolved risk: Future verifier runs must pass MSSQL credentials explicitly or set `MSSQL_SA_PASSWORD`.
