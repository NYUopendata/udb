# ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE Acceptance Report

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.1.0 / 2026-04-28: Captured W3 `財2-7` Seed adapter JSON, MSSQL, verifier, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Captured red-first, green tests, normalized-workbook MSSQL acceptance, source-to-database verification, and cleanup evidence for W3 `財2-7`.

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

Baseline result before W3 `財2-7` implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 32 passed.
- Integration tests: 4 passed.
- Unit tests: 81 passed.
- Total: 126 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `IPrivateCurrentExpenditurePersistence`, `PrivateCurrentExpenditureWritePlan`, `PrivateCurrentExpenditurePersistenceResult`, `PrivateCurrentExpenditureValueParser`, `PrivateCurrentExpenditureDataModel`, `PrivateCurrentExpenditureDataTable`, and `SqlPrivateCurrentExpenditurePersistence` did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 35 passed.
- Integration tests: 4 passed.
- Unit tests: 87 passed.
- Total: 135 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_private_current_expenditure_mssql_acceptance.py
```

Result: passed.

## Real Workbook MSSQL Acceptance

Normalized workbook:

```text
/tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-7-accounting-private-current-expenditure-4bd9e42b736c.normalized.xlsx
```

Normalization evidence:
- source sheet: `財2-7`.
- data rows: 102.
- output checksum: `7609885917ff314182066bb0d10e9c3ec3008099d8420ad97f6ede43453d1b79`.
- data checksum: `4bd9e42b736c6a636096e22999415ad8a7a72c5d5a85635c213d9610b37c3f17`.

MSSQL import command:

```bash
dotnet run --no-build --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  private-current-expenditure import \
  --file /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-7-accounting-private-current-expenditure-4bd9e42b736c.normalized.xlsx \
  --sheet 財2-7 \
  --target mssql
```

CLI result:
- success: true.
- tableName: `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`.
- sourceRowCount: 102.
- preparedRowCount: 1020.
- provider: `mssql`.
- committedRowCount: 1020.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_private_current_expenditure_mssql_acceptance.py \
  --xlsx /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-7-accounting-private-current-expenditure-4bd9e42b736c.normalized.xlsx \
  --sheet 財2-7 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.private-current-expenditure.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 1020.
- expandedRowCount: 1020.
- actualSeqRptNowValue: 1020.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `519690`, database `519690`.
  - `NT`: source `236421442`, database `236421442`.
  - `EXPENDITURE_PERCENT`: source `20399.98`, database `20399.98`.

Cleanup:
- `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `private-current-expenditure import`.
- Report-specific contracts and records for W3 `財2-7`.
- Ordered ten-row expenditure expansion preserving `PERSONNEL`, `AGENCY`, `DEPRECIATION`, `SCHOLARSHIP`, `SUBSIDIZE`, `MAINTENANCE`, `INTEREST_EXPENSE`, `INVESTMENT_LOSS`, `OTHER`, and `TOTAL`.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE` persistence data model and DataTable builder including `RPT_SEQ`.
- Python normalized-workbook-to-MSSQL acceptance verifier with row, expanded-row, numeric-sum, and sequence checks.

## Seed Adapter Acceptance - 2026-04-28

Scope:
- W3 `財2-7` `private-current-expenditure import`.
- Runtime mode: `Infrastructure.Seed.DataPipeline` adapter mode.
- Shared support: `AccountingSeedPipelineSupport`.

Red-first evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter PrivateCurrentExpenditureImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj --filter Migrated_importers_do_not_depend_on_legacy_pipeline_executor
```

Expected failures before implementation:
- `PrivateCurrentExpenditureImporter` still accepted `TrackedPipelineExecutor`.
- `PrivateCurrentExpenditureSeedPipeline` did not exist.

Green evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter PrivateCurrentExpenditureImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj
```

Result:
- `PrivateCurrentExpenditureImporterFunctionalTests`: 3 passed.
- Architecture tests: 6 passed.

Normalized workbook:

```text
/tmp/ipweb-private-current-expenditure-seed-acceptance-1777366497/私立學校-會計處-私立學校各項經常支出情形-財2-7-accounting-private-current-expenditure-4bd9e42b736c.normalized.xlsx
```

Normalization evidence:
- source sheet: `財2-7`.
- data rows: 102.
- data checksum: `4bd9e42b736c6a636096e22999415ad8a7a72c5d5a85635c213d9610b37c3f17`.

JSON acceptance:
- success: true.
- sourceRowCount: 102.
- preparedRowCount: 1020.
- stage trace: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- database side effects: false.

MSSQL acceptance:
- success: true.
- committedRowCount: 1020.
- database side effects: true.

Verifier result:
- schema: `ipweb.accounting.private-current-expenditure.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- expandedRowCount: 1020.
- databaseRowCount: 1020.
- actualSeqRptNowValue: 1020.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `519690`, database `519690`.
  - `NT`: source `236421442`, database `236421442`.
  - `EXPENDITURE_PERCENT`: source `20399.98`, database `20399.98`.

Cleanup:
- Re-ran `docker/accounting-import-mssql/run.sh`.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.
