# Cash-Flow CLI Quality Assurance Report

目前補充（2026-10-02）：會計10command的虛構lookup selector已按runtime2.0移除，help與舊option拒絕矩陣由AccountingLookupOptionTests保護；shared lookup2.1為SQL語意權威。最新證據見`plan/reviews/migration-batch-closeout/2026-10-02-accounting-maintenance-review.md`。以下為2026-04-23歷史品質報告，原66tests與mutation分數不是目前重跑結果，lookup選項待辦已由本補充取代。

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23
- Review scope: cash-flow CLI tests, contracts, CLI application code, persistence adapters, and mutation testing baseline.

## QA Review Gate

Sub agent: QA review.

Findings resolved in this pass:
- Rollback/no-partial-row guard was missing from the persistence adapter tests.
- JSON persistence positive artifact behavior was not directly asserted.
- Functional tests still protected passthrough school-key behavior instead of legacy school-key resolution.
- GWT and AAA descriptions mixed business behavior with implementation details.
- Dry-run/database-write conflict was not represented as a business scenario.

Actions:
- Added persistence failure test proving the fake database context is disposed and not committed when bulk insert fails.
- Added JSON persistence artifact test proving artifact schema, write plan projection, and no database side effect.
- Replaced passthrough functional/integration resolvers with explicit school-key resolution fakes.
- Rewrote `test-plan.md` GWT/AAA entries into business-behavior language and moved implementation checks to `Technical Guards`.

Remaining QA risks:
- SQL shape guard still exists for the legacy lookup predicate; it should be paired with a Docker-backed scenario when lookup seed permutations expand.
- Full command positive JSON artifact verification still depends on the real lookup connection because command composition currently creates the resolver internally.

## Architecture Review Gate

Sub agent: system architecture review.

Findings resolved in this pass:
- `--dry-run --target mssql` could previously reach the MSSQL path.
- Write plan `DryRun` was always true even when the selected persistence target was MSSQL.

Actions:
- `--dry-run --target mssql` now returns structured failure `DryRunTargetConflict` before reading source data.
- `PrepareWriteStage` now receives the selected commit mode and projects `DryRun` from the request target.

Deferred architecture decisions:
- MSSQL idempotency/import-scope policy is not yet defined; current implementation appends rows with generated report keys.
- Missing school key remains legacy-compatible for JSON/dry-run, but MSSQL fail/reject policy still needs a contract decision.
- Contracts assembly still contains internal pipeline DTOs; moving those DTOs back to CLI application layer is a larger contract-breaking cleanup.
- `--manifest`, `OutputFormat`, and `--university-lookup dapper` remain public surface items that need either implementation or contract removal.
- File-name inference for year type/data source still lives in `IP.Report.Domain`; moving it to CLI policy requires a separate dependency-direction amendment.

## Mutation Testing Baseline

Tool:
- Local dotnet tool: `dotnet-stryker` version `4.14.1`.
- Manifest: `src/cli/dotnet-tools.json`.

Baseline policy:
- Baseline threshold: 80% break, low, and high.
- Baseline scope includes business-rule and persistence-mapping core only.
- Excluded from the 80% baseline: contracts-only records, command composition, physical DB wiring, file-system JSON writing, OpenXML IO, analyzer projects, and legacy root solution.

Commands:

```bash
cd src/cli
dotnet tool restore
dotnet stryker --config-file stryker-config.json
dotnet stryker --config-file stryker-config.cli-core.json
```

Results:
- `stryker-config.json`: `IP.Report.Domain` domain core score `82.86%`.
- `stryker-config.cli-core.json`: `IPWeb.AccountingImport.Cli` parser/header/persistence mapping score `85.19%`.

Notes:
- A broad CLI mutation trial that included command composition, JSON file IO, Dapper/SQL wiring, and glue code scored `56.09%`. That trial is intentionally not the baseline because it measures unisolated infrastructure and composition paths rather than the current business-rule core.
- Future expansion should raise the baseline by adding scenario seams for command composition and Docker-backed DB behavior, then widening the mutate scope.

## Verification Evidence

- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore`: passed, 66 tests.
- `dotnet stryker --config-file stryker-config.json`: passed, 82.86%.
- `dotnet stryker --config-file stryker-config.cli-core.json`: passed, 85.19%.
