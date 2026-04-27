# Accounting CLI Runtime Test Plan

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-27
- Changelog:
  - 1.2.0 / 2026-04-27: Bound Seed adapter tests to the three-round Existing/Exploratory/QA review gate.
  - 1.1.0 / 2026-04-27: Added Seed adapter-mode pipeline scenarios for stage order, fail-stop behavior, and analyzer guard scope.
  - 1.0.0 / 2026-04-24: Established GWT and AAA cases for shared CLI runtime environment selection, connection resolution, and write gating.

## GWT Scenarios

- Given no explicit environment override is supplied, when the accounting CLI starts, then it uses the non-writing local runtime profile.
- Given the active runtime profile binds `opendata` to a named connection, when a later local override replaces that named connection value, then the CLI uses the latest active data source.
- Given an existing local setup only defines `ConnectionStrings:Opendata`, when the accounting CLI starts, then the same logical data source remains available.
- Given the local runtime profile is non-writing, when a user asks for database write, then the request is rejected before any database lookup or persistence side effects occur.
- Given the docker-backed test runtime profile is selected, when readiness is checked, then the required accounting import objects are queryable.
- Given the production runtime profile is selected, when no reachable production database is available, then readiness fails before real import is attempted.
- Given a financial-situation import is executed through adapter mode, when all stages succeed, then the public CLI stage trace order remains the existing seven-stage order.
- Given a validation failure occurs inside adapter mode, when Seed halts the pipeline, then later business/write stages are not projected in the public CLI stage trace.
- Given a developer calls a legacy stage directly outside an executor/Seed adapter, when analyzer rules run, then `IPAC013` still reports the violation.

## AAA Test Cases

- Arrange runtime files with `EnvironmentName = Test`, alias `opendata -> HEIP_Conn_Test`, and a later local override for that named connection; Act load settings; Assert the resolved `Opendata` connection uses the later override and the test profile allows database write.
- Arrange runtime files with only a direct `ConnectionStrings:Opendata` value; Act load settings; Assert the direct connection remains usable and the debug profile still blocks database write.
- Arrange the default debug runtime profile; Act run `cash-flows import --target mssql`; Assert the request stops with the stable non-writing policy failure.
- Arrange the docker test database; Act execute readiness checks; Assert `SYS_SEQ`, `SYS_B_UNIVERSITY`, `ACCOUNTING_CASH_FLOWS_STATEMENT`, and `SEQ_RPT` are queryable and the legacy university lookup returns at least one match.
- Arrange the current production `opendata` route from ImportExcel settings; Act execute readiness check; Assert the result records either successful reachability facts or the exact transport failure preventing real import.
- Arrange a valid normalized financial-situation workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a private CPA audit row whose detail counts conflict with the declared total; Act import with the Seed adapter; Assert the outcome fails with `PrivateCpaAuditCountMismatch` and public traces stop after `Validate`.
- Arrange a missing required financial-situation header; Act import with the Seed adapter; Assert the outcome fails before `PrepareWrite` and public traces stop after `ReadSource`.
- Arrange analyzer sample code with a Seed DataPipeline adapter wrapping a legacy stage; Act run analyzer tests; Assert `IPAC013` is not reported for the adapter and remains reported for ordinary direct calls.

## Technical Guards

- `CliSettings` owns environment resolution, file precedence, alias resolution, and direct fallback behavior.
- `PersistenceTargetPolicy` owns the shared target gating behavior for all accounting commands.
- `Infrastructure.Seed.DataPipeline` owns adapter-mode stage ordering and fail-stop execution.
- `IPAC013` adapter exception is limited to Seed DataPipeline stage adapters.
- Tracked profile files must keep live connection-string values blank.
- Local override files for runtime secrets must remain gitignored.

## QA Review Gate Binding

Seed adapter test additions must satisfy `seed-adapter-qa-review-gate.md`:

- Existing reviewer: legacy public stage trace parity and failure halt projection.
- Exploratory reviewer: package restore through repo-local package source and missing-header halt behavior.
- QA reviewer: analyzer guard scope, deterministic issue codes, and rejection of weak implementation-only assertions.
