# ACCOUNTING_BALANCE_SHEET Acceptance Report

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.2.0 / 2026-04-28: Captured Seed adapter-mode red-first, green tests, real workbook JSON/MSSQL acceptance, verifier rerun against the normalized import path, and cleanup evidence.
  - 1.0.0 / 2026-04-23: Captured red-first, green tests, real workbook MSSQL acceptance, source-to-database verification, numeric percent token alignment, and cleanup evidence for W1 `財2-3`.

## Process Evidence

Required order followed:
1. Failure baseline and root cause matrix recorded in `migration-contract-review.md`.
2. Contract YAML, narratives, changelog, and test plan created before implementation.
3. Red-first tests added and verified failing before implementation.
4. Implementation aligned to approved contracts.
5. Acceptance exposed a normalized numeric percent token gap; contract, test, and parser were amended before final acceptance.
6. Green test run and real MSSQL acceptance captured.

## Baseline Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W1 `財2-3` implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 11 passed.
- Integration tests: 3 passed.
- Unit tests: 53 passed.
- Total: 76 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `IBalanceSheetPersistence`, `BalanceSheetWritePlan`, `BalanceSheetPersistenceResult`, `BalanceSheetValueParser`, `BalanceSheetDataModel`, `BalanceSheetDataTable`, and report-specific balance-sheet pipeline types did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 15 passed.
- Integration tests: 3 passed.
- Unit tests: 58 passed.
- Total: 85 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_balance_sheet_mssql_acceptance.py
```

Result: passed.

## Real Workbook MSSQL Acceptance

Source workbook:

```text
/home/cys/計畫工作/115/會計處/(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx
```

Normalization command:

```bash
python3 src/cli/tools/normalize_accounting_excel.py \
  --source "/home/cys/計畫工作/115/會計處/(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx" \
  --config src/cli/config/accounting-normalization.headers.json \
  --out /tmp/ipweb-balance-sheet-acceptance-1776956656
```

Normalization result:
- W1 batch success: true.
- `財2-3`: 102 rows, checksum `ddd10a21d62e85db5eb47b7fae4170a1acdb63d54859e0d016d7b17fad08a149`.

MSSQL import command:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  balance-sheet import \
  --file /tmp/ipweb-balance-sheet-acceptance-1776956656/1階_會計私立-嘉芸_財2-1至財2-3-財2-3-accounting-balance-sheet-ddd10a21d62e.normalized.xlsx \
  --sheet 財2-3 \
  --target mssql
```

CLI result:
- success: true.
- tableName: `ACCOUNTING_BALANCE_SHEET`.
- sourceRowCount: 102.
- preparedRowCount: 102.
- provider: `mssql`.
- committedRowCount: 102.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_balance_sheet_mssql_acceptance.py \
  --xlsx "/home/cys/計畫工作/115/會計處/(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx" \
  --sheet 財2-3 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.balance-sheet.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 102.
- actualSeqRptNowValue: 102.
- mismatches: none.
- numeric sums matched:
  - `LIABILITIES`: source `48226906`, database `48226906`.
  - `ASSETS`: source `642967491`, database `642967491`.
  - `BALANCE_PERCENT`: source `662.75`, database `662.75`.

Cleanup:
- `ACCOUNTING_BALANCE_SHEET` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `balance-sheet import`.
- Report-specific contracts and records for W1 `財2-3`.
- Report-specific pipeline stages and importer.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_BALANCE_SHEET` persistence data model and DataTable builder.
- Percent parsing parity for normalized `%` headers and legacy non-`%` headers.
- Python source-to-MSSQL acceptance verifier with row, value, numeric-sum, and sequence checks.

## Seed Adapter Acceptance - 2026-04-28

Scope:
- Migrated `balance-sheet import` to `Infrastructure.Seed.DataPipeline` adapter mode.
- Existing balance-sheet stages remain the behavior source.
- `AccountingSeedPipelineSupport` owns shared context, stage trace recording, legacy exception mapping, and Seed error mapping.

Red-first evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceSheetImporterFunctionalTests
```

Result before adapter wiring:
- Failed as expected.
- Failing test: `Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption`.
- Cause: `BalanceSheetImporter` still accepted `TrackedPipelineExecutor`.

Targeted green evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceSheetImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj
dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests
```

Results:
- `BalanceSheetImporterFunctionalTests`: 4 passed.
- Architecture tests: 6 passed.
- Stage analyzer tests: 5 passed.

Full suite evidence:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Result:
- Analyzer tests: 7 passed.
- Functional tests: 48 passed.
- Architecture tests: 6 passed.
- Integration tests: 4 passed.
- Unit tests: 107 passed.

Real workbook normalization:

```bash
python3 src/cli/tools/normalize_accounting_excel.py \
  --source "/home/cys/計畫工作/115/會計處/(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx" \
  --config src/cli/config/accounting-normalization.headers.json \
  --out /tmp/ipweb-balance-sheet-seed-acceptance
```

Result:
- Batch success: true.
- `財2-3`: 102 rows.
- Data checksum: `ddd10a21d62e85db5eb47b7fae4170a1acdb63d54859e0d016d7b17fad08a149`.
- Normalized workbook: `/tmp/ipweb-balance-sheet-seed-acceptance/私立學校-會計處-私立學校負債占總資產比率-財2-3-accounting-balance-sheet-ddd10a21d62e.normalized.xlsx`.

JSON acceptance:

```bash
dotnet src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll \
  balance-sheet import \
  --file "/tmp/ipweb-balance-sheet-seed-acceptance/私立學校-會計處-私立學校負債占總資產比率-財2-3-accounting-balance-sheet-ddd10a21d62e.normalized.xlsx" \
  --sheet 財2-3 \
  --target json \
  --output /tmp/ipweb-balance-sheet-seed-acceptance/balance-sheet.json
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
  balance-sheet import \
  --file "/tmp/ipweb-balance-sheet-seed-acceptance/私立學校-會計處-私立學校負債占總資產比率-財2-3-accounting-balance-sheet-ddd10a21d62e.normalized.xlsx" \
  --sheet 財2-3 \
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
  python3 src/cli/tools/verify_balance_sheet_mssql_acceptance.py \
  --xlsx "/tmp/ipweb-balance-sheet-seed-acceptance/私立學校-會計處-私立學校負債占總資產比率-財2-3-accounting-balance-sheet-ddd10a21d62e.normalized.xlsx" \
  --sheet 財2-3 \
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
  - `LIABILITIES`: source `48226906`, database `48226906`.
  - `ASSETS`: source `642967491`, database `642967491`.
  - `BALANCE_PERCENT`: source `662.75`, database `662.75`.

Verifier path note:
- Running the verifier against the original workbook path produced false `YEAR_TYPE` and `DATA_SOURCE` mismatches because those fields are inferred from file name.
- The accepted verification path is the normalized workbook path used by the CLI import.

Cleanup:
- Re-ran `docker/accounting-import-mssql/run.sh`.
- `ACCOUNTING_BALANCE_SHEET` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.
