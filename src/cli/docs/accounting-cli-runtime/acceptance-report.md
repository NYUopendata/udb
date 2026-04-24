# Accounting CLI Runtime Acceptance Report

Document metadata:
- Version: 1.0.0
- Status: implemented_with_production_readiness_blocker
- Last updated: 2026-04-24
- Changelog:
  - 1.0.0 / 2026-04-24: Captured red-first evidence, green validation, test DB readiness facts, and current production reachability blocker for shared CLI runtime governance.

## Process Evidence

Required order applied for this corrective batch:
1. Failure baseline and root cause matrix recorded in `migration-contract-review.md`.
2. Contract YAML, narrative, and changelog versioning recorded under `src/cli/docs/contracts/`.
3. Test design packet recorded in `test-plan.md`.
4. Red-first evidence captured against a temporary `HEAD` worktree with tests only.
5. Implementation aligned to the approved contract packet.
6. Green validation and readiness evidence captured.

## Red Evidence

Temporary worktree command:

```bash
git worktree add --detach /tmp/ipweb-cli-runtime-red <HEAD>
dotnet test /tmp/ipweb-cli-runtime-red/src/cli/IPWeb.AccountingImport.slnx --filter "FullyQualifiedName~CliSettingsTests|FullyQualifiedName~Debug_environment_rejects_mssql_target_before_database_lookup"
```

Observed red result on `HEAD` without this batch:
- `CliSettingsTests` failed compilation because `CliSettings` did not expose `EnvironmentName` or `IsTargetAllowed`.
- `CashFlowsCommandTests.Debug_environment_rejects_mssql_target_before_database_lookup` failed because the command returned `UniversityLookupUnavailable` instead of the new shared policy failure `PersistenceTargetNotAllowed`.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result:
- Unit tests: 99 passed.
- Functional tests: 42 passed.
- Integration tests: 4 passed.
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Total: 154 passed.

Additional validation:

```bash
git diff --check
python3 -m json.tool src/cli/src/IPWeb.AccountingImport.Cli/appsettings.json
python3 -m json.tool src/cli/src/IPWeb.AccountingImport.Cli/appsettings.debug.json
python3 -m json.tool src/cli/src/IPWeb.AccountingImport.Cli/appsettings.test.json
python3 -m json.tool src/cli/src/IPWeb.AccountingImport.Cli/appsettings.production.json
```

Result:
- whitespace check passed
- tracked runtime profile JSON parse passed

## Test DB Readiness Evidence

Observed facts for docker test database:
- database: `IPWEB_ACCOUNTING_IT`
- `dbo.SYS_SEQ`: exists
- `dbo.SYS_B_UNIVERSITY`: exists
- `dbo.ACCOUNTING_CASH_FLOWS_STATEMENT`: exists
- `SYS_SEQ.SEQ_RPT.NOW_VALUE = 0`
- legacy university lookup query returns a match for padded university id `0001`
- `ACCOUNTING_CASH_FLOWS_STATEMENT` columns match the current cash-flow persistence write model:
  - `CASH_FLOWS_KEY`
  - `CASH_FLOWS_SERIAL_KEY`
  - `YEAR`
  - `YEAR_TYPE`
  - `DATA_SOURCE`
  - `UNIVERSITY_KEY`
  - `AVAILABLE_FUNDS`
  - `BUSINESS`
  - `INVESTMENT`
  - `FINANCING`
  - `REMITTANCE_SPREAD`
  - `TOTAL`
  - `HAVE_DATA`
  - `ACTIVE`
  - `TRX_DATE`
  - `TRX_USER_KEY`
  - `TRX_USER_SERIAL_KEY`

Verdict:
- `Test` runtime profile is ready for MSSQL-backed import validation.

## Production Readiness Evidence

Observed facts for the current ImportExcel `opendata` route:
- connection source: `ImportExcel/App.config` -> `appSettings["opendata"]` -> `HEIP_Conn`
- result: SQL Server transport failure during connection establishment
- provider error family: TCP provider / SQL Server provider 40

Verdict:
- `Production` runtime profile is implemented at the CLI level.
- Real import is **blocked** until an operator supplies a reachable production local override and the same readiness objects can be queried successfully.
