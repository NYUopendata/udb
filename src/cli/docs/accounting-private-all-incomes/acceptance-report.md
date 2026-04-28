# ACCOUNTING_PRIVATE_ALL_INCOMES Acceptance Report

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.1.0 / 2026-04-28: Captured W3 `財2-6` Seed adapter JSON, MSSQL, verifier, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Captured red-first, green tests, normalized-workbook MSSQL acceptance, source-to-database verification, and cleanup evidence for W3 `財2-6`.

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

Baseline result before W3 `財2-6` implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 29 passed.
- Integration tests: 4 passed.
- Unit tests: 75 passed.
- Total: 117 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `IPrivateAllIncomesPersistence`, `PrivateAllIncomesWritePlan`, `PrivateAllIncomesPersistenceResult`, `PrivateAllIncomesValueParser`, `PrivateAllIncomesDataModel`, `PrivateAllIncomesDataTable`, and `SqlPrivateAllIncomesPersistence` did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 32 passed.
- Integration tests: 4 passed.
- Unit tests: 81 passed.
- Total: 126 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_private_all_incomes_mssql_acceptance.py
```

Result: passed.

## Real Workbook MSSQL Acceptance

Normalized workbook:

```text
/tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-6-accounting-private-all-incomes-4ae04a6ec116.normalized.xlsx
```

Normalization evidence:
- source sheet: `財2-6`.
- data rows: 102.
- output checksum: `2b8b3c0fda53fc5b437eec9858e4f2933d34a680c9dc5a0c8c193a0508864088`.
- data checksum: `4ae04a6ec1165045a6ed3ea1ae9d27e9f8f9fcd68e08370f9a81b92094019338`.

MSSQL import command:

```bash
dotnet run --no-build --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  private-all-incomes import \
  --file /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-6-accounting-private-all-incomes-4ae04a6ec116.normalized.xlsx \
  --sheet 財2-6 \
  --target mssql
```

CLI result:
- success: true.
- tableName: `ACCOUNTING_PRIVATE_ALL_INCOMES`.
- sourceRowCount: 102.
- preparedRowCount: 816.
- provider: `mssql`.
- committedRowCount: 816.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_private_all_incomes_mssql_acceptance.py \
  --xlsx /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-6-accounting-private-all-incomes-4ae04a6ec116.normalized.xlsx \
  --sheet 財2-6 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.private-all-incomes.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 816.
- expandedRowCount: 816.
- actualSeqRptNowValue: 816.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `332520`, database `332520`.
  - `NT`: source `250401058`, database `250401058`.
  - `INCOMES_PERCENT`: source `20400`, database `20400`.

Cleanup:
- `ACCOUNTING_PRIVATE_ALL_INCOMES` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `private-all-incomes import`.
- Report-specific contracts and records for W3 `財2-6`.
- Ordered eight-row income expansion preserving `TUITION`, `INDUSTRY`, `GRANTS`, `RECEIVED`, `INTEREST`, `INVEST`, `OTHER`, and `TOTAL`.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_PRIVATE_ALL_INCOMES` persistence data model and DataTable builder including `RPT_SEQ`.
- Python normalized-workbook-to-MSSQL acceptance verifier with row, expanded-row, numeric-sum, and sequence checks.

## Seed Adapter Acceptance - 2026-04-28

Scope:
- W3 `財2-6` `private-all-incomes import`.
- Runtime mode: `Infrastructure.Seed.DataPipeline` adapter mode.
- Shared support: `AccountingSeedPipelineSupport`.

Red-first evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter PrivateAllIncomesImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj --filter Migrated_importers_do_not_depend_on_legacy_pipeline_executor
```

Expected failures before implementation:
- `PrivateAllIncomesImporter` still accepted `TrackedPipelineExecutor`.
- `PrivateAllIncomesSeedPipeline` did not exist.

Green evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter PrivateAllIncomesImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Result:
- `PrivateAllIncomesImporterFunctionalTests`: 3 passed.
- Architecture tests: 6 passed.
- Full `src/cli` suite: analyzer 7 passed, functional 53 passed, architecture 6 passed, integration 4 passed, unit 107 passed.

Normalized workbook:

```text
/tmp/ipweb-private-all-incomes-seed-acceptance-YOMyqo/私立學校-會計處-私立學校各項收入情形-財2-6-accounting-private-all-incomes-4ae04a6ec116.normalized.xlsx
```

Normalization evidence:
- source sheet: `財2-6`.
- data rows: 102.
- data checksum: `4ae04a6ec1165045a6ed3ea1ae9d27e9f8f9fcd68e08370f9a81b92094019338`.

JSON acceptance:
- success: true.
- sourceRowCount: 102.
- preparedRowCount: 816.
- stage trace: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- database side effects: false.

MSSQL acceptance:
- success: true.
- committedRowCount: 816.
- database side effects: true.

Verifier result:
- schema: `ipweb.accounting.private-all-incomes.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- expandedRowCount: 816.
- databaseRowCount: 816.
- actualSeqRptNowValue: 816.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `332520`, database `332520`.
  - `NT`: source `250401058`, database `250401058`.
  - `INCOMES_PERCENT`: source `20400`, database `20400`.

Cleanup:
- Re-ran `docker/accounting-import-mssql/run.sh`.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.
