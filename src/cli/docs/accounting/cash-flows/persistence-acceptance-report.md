# Cash-Flow Persistence Acceptance Report

Document metadata:
- Version: 1.4.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.4.0 / 2026-04-28: Captured Seed adapter-mode red-first, green tests, real workbook JSON/MSSQL acceptance, verifier evidence, and cleanup evidence.
  - 1.3.0 / 2026-04-24: Added full normalized-corpus MSSQL acceptance evidence for W1 `財2-1` and aligned verifier wording to the normalized workbook input contract.
  - 1.2.0 / 2026-04-23: Added Python source-to-MSSQL acceptance verifier evidence with numeric sum comparison.
  - 1.1.0 / 2026-04-23: Re-ran red-first, green, contract parse, and MSSQL acceptance after legacy equivalence corrections.
  - 1.0.1 / 2026-04-23: Re-ran green tests and MSSQL acceptance after enforcing exact ImportExcel/table field names on the persistence data model.
  - 1.0.0 / 2026-04-23: Captured red-first, green, MSSQL acceptance, metrics, and handoff evidence for cash-flow persistence expansion.

## Process Evidence

Required order followed after reset:
1. Failure baseline and root cause matrix recorded in `persistence-contract-review.md`.
2. Contract amendment and versioning applied to contract YAML, narratives, schemas, and changelog.
3. Test design packet and QA planner review gate recorded before implementation.
4. Red-first tests added and verified failing before implementation.
5. Implementation aligned to the approved contracts.
6. Green and MSSQL acceptance evidence captured.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red before implementation:
- `Json_target_without_output_returns_structured_failure` failed because CLI returned success instead of `MissingOutputPath`.
- `Json_target_writes_artifact_and_stdout_summary` failed because no JSON artifact was written.
- `PersistenceModelTests` failed compilation because Infrastructure persistence types and persistence port did not exist.

Expected red before legacy equivalence correction:
- `UniversityKeyDto` and `ISysSequenceService` did not exist.
- `IUniversityQueryService` still exposed non-equivalent list/current-state semantics.
- Existing YEAR_TYPE and DATA_SOURCE tests still expected prototype behavior instead of legacy fallback behavior.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 6 passed.
- Integration tests: 3 passed.
- Unit tests: 28 passed.

Post naming-drift correction:
- `CashFlowsStatementDataModel` constructor parameter names are asserted against exact table columns.
- `CashFlowsStatementDataTable` emits `TRX_DATE`, `TRX_USER_KEY`, and `TRX_USER_SERIAL_KEY` instead of application-style aliases.

Post legacy-equivalence correction:
- `CASH_FLOWS_KEY` uses legacy 12-character uppercase hex formatting through `ISysSequenceService`.
- Dry-run and MSSQL command paths use legacy read-only university lookup semantics.
- Dapper QueryService keeps the legacy `RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)` predicate and does not add active/current/old filters.
- `YEAR_TYPE` and `DATA_SOURCE` return `N/A` when legacy file-name tokens are absent.

Post source-to-database acceptance correction:
- Final MSSQL acceptance uses `verify_cash_flows_mssql_acceptance.py`.
- The verifier reads the normalized workbook consumed by the CLI, derives expected values, queries MSSQL, and compares ordered row values plus numeric sums.
- Row count alone is no longer sufficient acceptance evidence.

## Contract Artifact Evidence

Commands:

```bash
python3 -m json.tool src/cli/docs/contracts/schemas/accounting-cash-flows-import-summary.schema.json
python3 -m json.tool src/cli/docs/contracts/schemas/accounting-cash-flows-persistence-artifact.schema.json
python3 - <<'PY'
from pathlib import Path
import yaml
for path in Path('src/cli/docs/contracts').glob('*.yaml'):
    yaml.safe_load(path.read_text(encoding='utf-8'))
PY
```

Result:
- JSON schemas parse successfully.
- Contract YAML files parse successfully.

## MSSQL Acceptance Evidence

Docker bootstrap:

```bash
docker/accounting-import-mssql/run.sh
docker/accounting-import-mssql/write-cli-appsettings-local.sh
```

Bootstrap evidence:
- University seed selected rows: 163.
- Conflict count: 14.
- QueryService legacy lookup rows: 163.
- `SYS_SEQ` row `SEQ_RPT` verified by SQL init verification with `NOW_VALUE = 0`.

Initial MSSQL smoke command:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  cash-flows import \
  --file /tmp/ipweb-cash-flows-mssql-acceptance.xlsx \
  --sheet 財2-1 \
  --target mssql
```

CLI result:
- success: true.
- provider: `mssql`.
- prepared row count: 1.
- committed row count: 1.
- database side effects: true.

Smoke database query before cleanup:
- `cash_flow_rows = 1`.
- Fallback-file run: `min_key = 000000000001`, `university_key = UT-0001`, `year_type = N/A`, `data_source = N/A`, `trx_user_key = Robot`, `seq_rpt_now_value = 1`.
- Legacy-name run: `min_key = 000000000001`, `university_key = UT-0001`, `year_type = SY`, `data_source = ACCOUNTING`, `trx_user_key = Robot`, `seq_rpt_now_value = 1`.

Initial Python smoke verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_cash_flows_mssql_acceptance.py \
  --xlsx /tmp/會計處私校財2-1.xlsx \
  --sheet 財2-1 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT
```

Verifier result:
- schema: `ipweb.accounting.cash-flows.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 1.
- databaseRowCount: 1.
- actualSeqRptNowValue: 1.
- mismatches: none.
- numeric sums matched:
  - `AVAILABLE_FUNDS`: source 1000, database 1000.
  - `BUSINESS`: source 200, database 200.
  - `INVESTMENT`: source 50, database 50.
  - `FINANCING`: source 30, database 30.
- `REMITTANCE_SPREAD`: source 5, database 5.
- `TOTAL`: source 285, database 285.

Smoke cleanup:
- Executed `docker/accounting-import-mssql/sql/04-clear-report-tables.sql`.
- Verified `ACCOUNTING_CASH_FLOWS_STATEMENT` row count returned to 0.
- Verified `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Supplemental Full-Corpus MSSQL Acceptance

Normalization command:

```bash
python3 src/cli/tools/normalize_accounting_excel.py \
  --source "/home/cys/計畫工作/115/會計處/(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx" \
  --config src/cli/config/accounting-normalization.headers.json \
  --out /tmp/ipweb-cash-flows-full-acceptance-1776992823
```

Normalization result:
- batch success: true.
- `財2-1`: 102 rows, checksum `c8deac2bfed266969b8bec6597caad1c9c0849f4c65c20708022602ffef9959e`.

CLI command:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  cash-flows import \
  --file /tmp/ipweb-cash-flows-full-acceptance-1776992823/1階_會計私立-嘉芸_財2-1至財2-3-財2-1-accounting-cash-flows-statement-c8deac2bfed2.normalized.xlsx \
  --sheet 財2-1 \
  --target mssql
```

CLI result:
- success: true.
- provider: `mssql`.
- sourceRowCount: 102.
- preparedRowCount: 102.
- committedRowCount: 102.
- database side effects: true.

Python source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_cash_flows_mssql_acceptance.py \
  --xlsx /tmp/ipweb-cash-flows-full-acceptance-1776992823/1階_會計私立-嘉芸_財2-1至財2-3-財2-1-accounting-cash-flows-statement-c8deac2bfed2.normalized.xlsx \
  --sheet 財2-1 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.cash-flows.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 102.
- actualSeqRptNowValue: 102.
- mismatches: none.
- numeric sums matched:
  - `AVAILABLE_FUNDS`: source `125279753`, database `125279753`.
  - `BUSINESS`: source `3630613`, database `3630613`.
  - `INVESTMENT`: source `-9268768`, database `-9268768`.
  - `FINANCING`: source `-1376470`, database `-1376470`.
  - `REMITTANCE_SPREAD`: source `-10013`, database `-10013`.
  - `TOTAL`: source `-7024638`, database `-7024638`.

Cleanup:
- `ACCOUNTING_CASH_FLOWS_STATEMENT` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Handoff

Implemented surface:
- CLI target selection: `--target json|mssql`.
- JSON default target requiring `--output`.
- JSON artifact provider and stdout summary.
- MSSQL provider with transaction, key allocation, and bulk insert.
- MSSQL key allocation through `ISysSequenceService` and legacy `SYS_SEQ` table semantics.
- Legacy university lookup through Dapper QueryService with equivalent SQL predicate.
- Cash-flow-specific persistence data model and DataTable mapping.
- Python source-to-MSSQL acceptance verifier for row values and numeric sums.
- Architecture guard preventing Accounting pipeline from depending on Infrastructure adapters.

Known limits:
- Real MSSQL acceptance uses generated normalized workbooks under `/tmp`.
- Docker DB remains running after acceptance; report tables were cleaned back to empty state.
- Production key allocation is represented by `ISysSequenceService`; Docker acceptance uses `SYS_SEQ` with `SEQ_RPT`.

## Seed Adapter Acceptance - 2026-04-28

Scope:
- Migrated `cash-flows import` to `Infrastructure.Seed.DataPipeline` adapter mode.
- Existing cash-flow stages remain the behavior source.
- `AccountingSeedPipelineSupport` owns shared context, stage trace recording, legacy exception mapping, and Seed error mapping.
- Renamed the shared exception type from `CashFlowsImportException` to `AccountingImportException` so the shared Seed helper does not appear to depend on the cash-flow report.

Red-first evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter CashFlowsImporterFunctionalTests
```

Result before adapter wiring:
- Failed as expected.
- Failing test: `Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption`.
- Cause: `CashFlowsImporter` still accepted `TrackedPipelineExecutor`.

Targeted green evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter CashFlowsImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj
dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests
```

Results:
- `CashFlowsImporterFunctionalTests`: 5 passed.
- Architecture tests: 6 passed.
- Stage analyzer tests: 5 passed.

Full suite evidence:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Result:
- Analyzer tests: 7 passed.
- Functional tests: 50 passed.
- Architecture tests: 6 passed.
- Integration tests: 4 passed.
- Unit tests: 107 passed.

Real workbook normalization:

```bash
python3 src/cli/tools/normalize_accounting_excel.py \
  --source "/home/cys/計畫工作/115/會計處/(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx" \
  --config src/cli/config/accounting-normalization.headers.json \
  --out /tmp/ipweb-cash-flows-seed-acceptance-20260428
```

Result:
- Batch success: true.
- `財2-1`: 102 rows.
- Data checksum: `c8deac2bfed266969b8bec6597caad1c9c0849f4c65c20708022602ffef9959e`.
- Normalized workbook: `/tmp/ipweb-cash-flows-seed-acceptance-20260428/私立學校-會計處-私立學校可用資金_本學年現金增減情形-財2-1-accounting-cash-flows-statement-c8deac2bfed2.normalized.xlsx`.

JSON acceptance:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  cash-flows import \
  --file "/tmp/ipweb-cash-flows-seed-acceptance-20260428/私立學校-會計處-私立學校可用資金_本學年現金增減情形-財2-1-accounting-cash-flows-statement-c8deac2bfed2.normalized.xlsx" \
  --sheet 財2-1 \
  --target json \
  --output /tmp/ipweb-cash-flows-seed-acceptance-20260428/cash-flows.json
```

Result:
- success: true.
- sourceRowCount: 102.
- preparedRowCount: 102.
- provider: `json`.
- database side effects: false.
- public stage trace completed all seven stages.

MSSQL acceptance:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  cash-flows import \
  --file "/tmp/ipweb-cash-flows-seed-acceptance-20260428/私立學校-會計處-私立學校可用資金_本學年現金增減情形-財2-1-accounting-cash-flows-statement-c8deac2bfed2.normalized.xlsx" \
  --sheet 財2-1 \
  --target mssql
```

Result:
- success: true.
- sourceRowCount: 102.
- preparedRowCount: 102.
- provider: `mssql`.
- committedRowCount: 102.
- database side effects: true.
- public stage trace completed all seven stages.

Verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_cash_flows_mssql_acceptance.py \
  --xlsx "/tmp/ipweb-cash-flows-seed-acceptance-20260428/私立學校-會計處-私立學校可用資金_本學年現金增減情形-財2-1-accounting-cash-flows-statement-c8deac2bfed2.normalized.xlsx" \
  --sheet 財2-1 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 102.
- actualSeqRptNowValue: 102.
- mismatches: none.
- numeric sums matched:
  - `AVAILABLE_FUNDS`: source `125279753`, database `125279753`.
  - `BUSINESS`: source `3630613`, database `3630613`.
  - `INVESTMENT`: source `-9268768`, database `-9268768`.
  - `FINANCING`: source `-1376470`, database `-1376470`.
  - `REMITTANCE_SPREAD`: source `-10013`, database `-10013`.
  - `TOTAL`: source `-7024638`, database `-7024638`.

Verifier path note:
- The accepted verification path is the normalized workbook path used by the CLI import.
- Keep this convention for file-name-inferred fields such as `YEAR_TYPE` and `DATA_SOURCE`.

Cleanup:
- Re-ran `docker/accounting-import-mssql/run.sh`.
- `ACCOUNTING_CASH_FLOWS_STATEMENT` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.
