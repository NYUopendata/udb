# ACCOUNTING_TUITIONS_FEES_INCOME Acceptance Report

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.0.0 / 2026-04-23: Captured red-first, green tests, real workbook MSSQL acceptance, source-to-database verification, and cleanup evidence for W1 `財2-2`.

## Process Evidence

Required order followed:
1. Failure baseline and root cause matrix recorded in `migration-contract-review.md`.
2. Contract YAML, narratives, changelog, and test plan created before implementation.
3. Red-first tests added and verified failing before implementation.
4. Implementation aligned to approved contracts.
5. Green test run and real MSSQL acceptance captured.

## Baseline Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W1 `財2-2` implementation:
- Total: 66 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `ITuitionsFeesIncomePersistence`, `TuitionsFeesIncomeWritePlan`, `TuitionsFeesIncomePersistenceResult`, `TuitionsFeesIncomeValueParser`, `TuitionsFeesIncomeDataModel`, `TuitionsFeesIncomeDataTable`, and `SqlTuitionsFeesIncomePersistence` did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 11 passed.
- Integration tests: 3 passed.
- Unit tests: 53 passed.
- Total: 76 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_tuitions_fees_income_mssql_acceptance.py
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
  --out /tmp/ipweb-tuitions-fees-income-acceptance-1776956027
```

Normalization result:
- W1 batch success: true.
- `財2-2`: 102 rows, checksum `063854bd5033f235c5594db98fc0c0f10d54874f89a77751fba556a1bf76570d`.

MSSQL import command:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  tuitions-fees-income import \
  --file /tmp/ipweb-tuitions-fees-income-acceptance-1776956027/1階_會計私立-嘉芸_財2-1至財2-3-財2-2-accounting-tuitions-fees-income-063854bd5033.normalized.xlsx \
  --sheet 財2-2 \
  --target mssql
```

CLI result:
- success: true.
- tableName: `ACCOUNTING_TUITIONS_FEES_INCOME`.
- sourceRowCount: 102.
- preparedRowCount: 102.
- provider: `mssql`.
- committedRowCount: 102.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_tuitions_fees_income_mssql_acceptance.py \
  --xlsx "/home/cys/計畫工作/115/會計處/(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx" \
  --sheet 財2-2 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.tuitions-fees-income.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 102.
- actualSeqRptNowValue: 102.
- mismatches: none.
- numeric sums matched:
  - `TUITION_INCOME`: source `52780099`, database `52780099`.
  - `TOTAL_INCOME`: source `125190432`, database `125190432`.
  - `INCOME_PERCENT`: source `4463.65`, database `4463.65`.

Cleanup:
- `ACCOUNTING_TUITIONS_FEES_INCOME` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `tuitions-fees-income import`.
- Report-specific contracts and records for W1 `財2-2`.
- Report-specific pipeline stages and importer.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_TUITIONS_FEES_INCOME` persistence data model and DataTable builder.
- Percent parsing parity for normalized `%` headers and legacy non-`%` headers.
- Python source-to-MSSQL acceptance verifier with row, value, numeric-sum, and sequence checks.
