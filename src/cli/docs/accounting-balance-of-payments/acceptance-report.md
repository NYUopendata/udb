# ACCOUNTING_BALANCE_OF_PAYMENTS Acceptance Report

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.1.0 / 2026-04-28: Captured W3 `財2-10` Seed adapter rerun with red-first boundary test, green suite, JSON acceptance, MSSQL acceptance, verifier evidence, and cleanup.
  - 1.0.0 / 2026-04-24: Captured red-first, green tests, normalized-workbook MSSQL acceptance, source-to-database verification, and cleanup evidence for W3 `財2-10`.

## Process Evidence

Required order target:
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

Baseline result before W3 `財2-10` implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 38 passed.
- Integration tests: 4 passed.
- Unit tests: 92 passed.
- Total: 143 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `IBalanceOfPaymentsPersistence`, `BalanceOfPaymentsWritePlan`, `BalanceOfPaymentsPersistenceResult`, `BalanceOfPaymentsValueParser`, `BalanceOfPaymentsDataModel`, `BalanceOfPaymentsDataTable`, and `SqlBalanceOfPaymentsPersistence` did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 41 passed.
- Integration tests: 4 passed.
- Unit tests: 97 passed.
- Total: 151 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_balance_of_payments_mssql_acceptance.py
```

Result: passed.

## Real Workbook MSSQL Acceptance

Normalized workbook:

```text
/tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-10-accounting-balance-of-payments-1a7c112ee947.normalized.xlsx
```

Normalization evidence:
- source sheet: `財2-10`.
- data rows: 102.
- output checksum: `8aed212dbb88063db567e09a4d7ef9607d2a69df2df9bc9ae958c67f91d444be`.
- data checksum: `1a7c112ee9478f88476bd4134b6f9b504d660a8ef6ca3a8d30bc9d6190829408`.

MSSQL import command:

```bash
dotnet run --no-build --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  balance-of-payments import \
  --file /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-10-accounting-balance-of-payments-1a7c112ee947.normalized.xlsx \
  --sheet 財2-10 \
  --target mssql
```

CLI result:
- success: true.
- tableName: `ACCOUNTING_BALANCE_OF_PAYMENTS`.
- sourceRowCount: 102.
- preparedRowCount: 102.
- provider: `mssql`.
- committedRowCount: 102.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_balance_of_payments_mssql_acceptance.py \
  --xlsx /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-10-accounting-balance-of-payments-1a7c112ee947.normalized.xlsx \
  --sheet 財2-10 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.balance-of-payments.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 102.
- expandedRowCount: 102.
- actualSeqRptNowValue: 102.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `5151`, database `5151`.
  - `INCOME`: source `125200529`, database `125200529`.
  - `EXPENDITURE`: source `118210721`, database `118210721`.
  - `SURPLUS_OR_DEFICIT`: source `6989808`, database `6989808`.
  - `ACCUMULATED_PROFIT_AND_LOSS`: source `139427648`, database `139427648`.

Cleanup:
- `ACCOUNTING_BALANCE_OF_PAYMENTS` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Seed Adapter Acceptance - 2026-04-28

Scope:

- Runtime change only: `balance-of-payments import` now executes through `Infrastructure.Seed.DataPipeline` adapter mode.
- Behavior preserved: existing header validation, one-source-row mapping, amount parsing, persistence, and public CLI outcome projection.

Red-first evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceOfPaymentsImporterFunctionalTests
```

Result before adapter implementation:

- Expected failure: `Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption`.
- Cause: `BalanceOfPaymentsImporter` still accepted `TrackedPipelineExecutor`.

Green verification:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter BalanceOfPaymentsImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Results:

- Balance-of-payments functional tests: 3 passed.
- Stage analyzer tests: 5 passed.
- Full CLI solution: analyzer 7 passed, functional 47 passed, integration 4 passed, architecture 4 passed, unit 107 passed.

Real normalized workbook:

```text
/tmp/accounting-normalization-policy-all-final/(2階)(會計私立)財2-4、財2-6至財2-10_-_備查/私立學校-會計處-私立學校收支餘絀情形表-財2-10-accounting-balance-of-payments-1a7c112ee947.normalized.xlsx
```

JSON acceptance:

- success: true.
- tableName: `ACCOUNTING_BALANCE_OF_PAYMENTS`.
- sourceRowCount: 102.
- preparedRowCount: 102.
- stageTraces: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- provider: `json`.
- database side effects: false.
- artifact: `/tmp/ipweb-balance-of-payments-seed-adapter-20260428.json`.

MSSQL acceptance:

- Test DB reset before import: `SYS_SEQ.SEQ_RPT.NOW_VALUE = 0`.
- success: true.
- tableName: `ACCOUNTING_BALANCE_OF_PAYMENTS`.
- sourceRowCount: 102.
- preparedRowCount: 102.
- provider: `mssql`.
- committedRowCount: 102.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
python3 src/cli/tools/verify_balance_of_payments_mssql_acceptance.py \
  --xlsx "/tmp/accounting-normalization-policy-all-final/(2階)(會計私立)財2-4、財2-6至財2-10_-_備查/私立學校-會計處-私立學校收支餘絀情形表-財2-10-accounting-balance-of-payments-1a7c112ee947.normalized.xlsx" \
  --sheet 財2-10 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:

- schema: `ipweb.accounting.balance-of-payments.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 102.
- expandedRowCount: 102.
- actualSeqRptNowValue: 102.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `5151`, database `5151`.
  - `INCOME`: source `125200529`, database `125200529`.
  - `EXPENDITURE`: source `118210721`, database `118210721`.
  - `SURPLUS_OR_DEFICIT`: source `6989808`, database `6989808`.
  - `ACCUMULATED_PROFIT_AND_LOSS`: source `139427648`, database `139427648`.

Cleanup:

- Re-ran `docker/accounting-import-mssql/run.sh` after acceptance.
- `ACCOUNTING_BALANCE_OF_PAYMENTS` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `balance-of-payments import`.
- Report-specific contracts and records for W3 `財2-10`.
- Seed adapter-mode orchestration through `Infrastructure.Seed.DataPipeline`.
- One-source-row to one-target-row mapping preserving `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, and `ACCUMULATED_PROFIT_AND_LOSS`.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_BALANCE_OF_PAYMENTS` persistence data model and DataTable builder including `RPT_SEQ` and excluding `YEAR_TYPE`.
- Python normalized-workbook-to-MSSQL acceptance verifier with row, numeric-sum, and sequence checks.
