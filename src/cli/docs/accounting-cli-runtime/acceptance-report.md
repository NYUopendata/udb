# Accounting CLI Runtime Acceptance Report

Document metadata:
- Version: 1.2.0
- Status: implemented_with_production_readiness_blocker
- Last updated: 2026-04-27
- Changelog:
  - 1.2.0 / 2026-04-27: Captured real W4 `財2-9/114年全部畫面` JSON, MSSQL insert, and source-to-database verifier acceptance evidence after Seed adapter wiring.
  - 1.1.0 / 2026-04-27: Captured Seed adapter-mode scoped green evidence for financial-situation import and analyzer guard scope.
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
dotnet test src/cli/IPWeb.AccountingImport.slnx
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

## Seed Adapter Evidence

Commands:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter FinancialSituationImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result:
- Financial-situation functional tests: 6 passed.
- Analyzer stage tests: 5 passed.
- Full `src/cli` suite with restore: 167 passed, 0 failed.
- Restore resolved `Infrastructure.Seed` 3.2.0 from the repository-local `src/cli/packages` source.
- After adding the three-round review artifacts, the same full `src/cli` suite with restore passed again: 167 passed, 0 failed.

Covered assertions:
- Successful financial-situation import projects the seven public stage traces in order.
- Private CPA audit count mismatch halts after `Validate` and does not reach write stages.
- Missing required header halts after `ReadSource` and does not reach `PrepareWrite`.
- Seed DataPipeline adapter bridge is allowed by analyzer policy, while ordinary concrete and interface-typed direct legacy stage execution remains rejected by `IPAC013`.
- Review artifacts now bind the batch to three PO/System Architecture/QA contract review rounds and three Existing/Exploratory/QA gate rounds.

## Real Workbook Acceptance Evidence

Workbook:

```text
/tmp/accounting-normalization-2-9-current/私立學校-會計處-委託會計師檢查私立各校財務之結果及追蹤辦理情形-114年全部畫面-accounting-private-cpa-audit-114-4365c8cfd8eb.normalized.xlsx
```

JSON target command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  financial-situation import \
  --file "<財2-9 normalized workbook>" \
  --sheet "114年全部畫面" \
  --target json \
  --output /tmp/ipweb-seed-adapter-w4-financial-situation.json
```

Result:
- `success = true`
- `sourceRowCount = 36`
- `preparedRowCount = 100`
- `stageTrace = ReadSource, Validate, ApplyBusinessRules, ShapeTarget, PrepareWrite, Commit, ProjectResult`
- `persistence.provider = json`
- no database side effects

MSSQL insert command:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  financial-situation import \
  --file "<財2-9 normalized workbook>" \
  --sheet "114年全部畫面" \
  --target mssql
```

Result:
- `success = true`
- `sourceRowCount = 36`
- `preparedRowCount = 100`
- `persistence.provider = mssql`
- `committedRowCount = 100`
- `insertedRowCount = 100`
- `updatedRowCount = 0`
- `stageTrace = ReadSource, Validate, ApplyBusinessRules, ShapeTarget, PrepareWrite, Commit, ProjectResult`

Verifier command:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
python3 src/cli/tools/verify_financial_situation_mssql_acceptance.py \
  --xlsx "<財2-9 normalized workbook>" \
  --sheet "114年全部畫面" \
  --container accounting-import-mssql \
  --mode insert \
  --expected-start-now-value 0
```

Verifier result:
- `success = true`
- `sourceRowCount = 36`
- `expandedRowCount = 100`
- `databaseRowCount = 100`
- `logRowCount = 0`
- `actualSeqRptNowValue = 100`
- `numericSums.COUNT.source = 191`, `numericSums.COUNT.database = 191`
- `numericSums.RPT_SEQ.source = 4950`, `numericSums.RPT_SEQ.database = 4950`
- `numericSums.YEAR.source = 11400`, `numericSums.YEAR.database = 11400`
- `mismatches = []`

Verdict:
- The Seed adapter path preserves 財2-9 source-to-target expansion and MSSQL persistence behavior on a real normalized workbook.
- This satisfies the QA gate condition that required a real financial-situation workbook acceptance run after adapter wiring.

## Final Suite Evidence

Commands:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter Debug_environment_rejects_mssql_target_before_database_lookup
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Result:
- The targeted Debug-profile write-gating test passed after pinning `IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT=Debug` inside the test, so ignored local acceptance settings cannot change the scenario under test.
- Final full `src/cli` suite passed: 167 passed, 0 failed.
- Breakdown: unit 107, functional 45, integration 4, architecture 4, analyzer 7.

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
