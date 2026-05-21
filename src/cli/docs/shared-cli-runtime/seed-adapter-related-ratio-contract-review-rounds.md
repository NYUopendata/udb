# Related-Ratio Seed Adapter Contract Review Rounds

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-28
- Scope: `accounting.related_ratio.import` 1.1.0 Seed adapter amendment.
- Changelog:
  - 1.0.0 / 2026-04-28: Recorded PO, system architecture, and QA contract review across three rounds for W2 `財1-5` Seed adapter adoption.

## Review Rule

Every contract amendment in this batch must pass three review roles across three rounds before implementation closeout:

- PO review: business semantics, source meaning, operator-visible compatibility, and acceptance expectation.
- System Architecture review: runtime authority, dependency direction, adapter boundary, package strategy, and legacy removal rule.
- QA review: testability, red-first evidence, failure scenarios, acceptance data, and weak-test rejection.

## Round 1 - Scope And Risk Discovery

### PO Review

- Status: pass with conditions.
- Finding: W2 `財1-5` is already implemented and accepted; Seed adoption must not change the four-row ratio expansion or percentage values.
- Finding: Public CLI outcome compatibility matters because operators and acceptance scripts consume row counts, table name, issues, persistence summary, and `StageTrace`.
- Decision: Seed may own orchestration only. Existing ratio semantics remain the behavior authority in this batch.
- Required contract change: Add adapter-mode scope, stage order, fail-stop policy, and public trace projection to `accounting.related_ratio.import`.
- Required test or acceptance change: Add success trace order and missing-header halt assertions.
- Unresolved risk: Seed internal `NotRun` status is still not part of public CLI JSON.

### System Architecture Review

- Status: pass with conditions.
- Finding: This is the second importer using `Infrastructure.Seed.DataPipeline`, so repeated adapter code can now be measured but should not be abstracted before the implementation exposes actual duplication.
- Finding: The migrated importer must not keep the local executor as a constructor dependency.
- Decision: Use adapter mode for `related-ratio import`, keep report-specific legacy stages, and defer shared adapter extraction until post-implementation evaluation.
- Required contract change: Bind `related-ratio import` to Seed adapter mode and reference the legacy removal gates.
- Required test or acceptance change: Add a red-first boundary test proving the migrated importer no longer accepts the local executor.
- Unresolved risk: Other importers still require the local executor until they migrate.

### QA Review

- Status: pass with conditions.
- Finding: Existing tests proved row expansion and legacy percent behavior but did not prove the importer had moved away from the local executor.
- Finding: A missing required ratio header is the lowest-risk fail-stop case because it should halt after source read and before write stages.
- Decision: Require one red-first boundary test and two observable behavior tests before code changes.
- Required contract change: Add the required test scenarios to the contract YAML.
- Required test or acceptance change: Capture the failing boundary test before adapter implementation.
- Unresolved risk: Real MSSQL acceptance may depend on local docker/database readiness.

## Round 2 - Amendment Tightening

### PO Review

- Status: pass.
- Finding: The report remains W2 `財1-5`, source config `accounting-public-related-ratio`, and target table `ACCOUNTING_RELATED_RATIO`.
- Decision: No data-shape or persistence contract changes are allowed in this adapter amendment.
- Required contract change: Keep the narrative explicit that header validation, four-row expansion, percent parsing, and persistence remain unchanged.
- Required test or acceptance change: Existing row value assertions must remain green.
- Unresolved risk: None for business semantics.

### System Architecture Review

- Status: pass with conditions.
- Finding: Package-based `Infrastructure.Seed` 3.2.0 dependency already exists from the first pilot and must remain the shared runtime foundation.
- Finding: The adapter should project legacy-compatible successful stage traces without exposing Seed implementation names.
- Decision: Do not add a second package or submodule. Reuse existing repo-local package source.
- Required contract change: Keep the runtime reference pointed to `accounting.cli_runtime.environment`.
- Required test or acceptance change: Run targeted related-ratio tests and analyzer tests after wiring.
- Unresolved risk: Common adapter extraction should be evaluated after this importer finishes.

### QA Review

- Status: pass with conditions.
- Finding: Tests that only inspect implementation class names are weak unless paired with observable behavior.
- Decision: Keep the constructor-boundary red test, but require row-value, trace-order, deterministic issue, and no-persistence assertions as the behavior proof.
- Required contract change: None after Round 1.
- Required test or acceptance change: The missing-header test must assert `MissingRequiredHeader`, `ReadSource`-only trace, and no persistence result.
- Unresolved risk: Full solution tests may still expose unrelated environment-sensitive failures.

## Round 3 - Sign-Off Before Implementation Closeout

### PO Review

- Status: pass.
- Finding: W2 `財1-5` row semantics stayed unchanged after adapter wiring: 46 source rows expanded to 184 `ACCOUNTING_RELATED_RATIO` rows.
- Finding: Public CLI output stayed compatible: table name, source count, prepared count, persistence summary, issue array, and seven successful stage traces remained observable.
- Decision: Business-facing behavior is accepted for Seed adapter mode.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed real normalized W2 `財1-5` JSON and MSSQL acceptance.
- Unresolved risk: None for report semantics.

### System Architecture Review

- Status: pass with follow-up.
- Finding: `RelatedRatioImporter` no longer accepts `TrackedPipelineExecutor`; orchestration is now delegated to a Seed DataPipeline definition.
- Finding: Other active importers still need the local executor until their own migration gates pass.
- Decision: Keep the local executor for non-migrated importers. Do not remove legacy pipeline files in this batch.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed the constructor-boundary red-first test and green rerun.
- Unresolved risk: The second adapter repeats the first adapter pattern. Evaluate a shared helper before the third importer, but do not extract it in the same batch without a separate design pass.

### QA Review

- Status: pass.
- Finding: Red-first boundary evidence was captured before implementation and turned green after adapter wiring.
- Finding: Related-ratio functional tests, stage analyzer tests, full CLI solution tests, JSON acceptance, MSSQL acceptance, and source-to-database verifier all passed.
- Finding: Verifier source path must match the normalized import file for `DATA_SOURCE` checks because both sides infer the value from file name.
- Decision: This contract amendment may close with `QA_PASS`.
- Required contract change: None after implementation.
- Required test or acceptance change: Completed.
- Unresolved risk: None blocking. Carry the `DATA_SOURCE` verifier-path finding into the next importer checklist.
