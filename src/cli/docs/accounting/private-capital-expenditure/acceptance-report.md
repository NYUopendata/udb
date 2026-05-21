# ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE Acceptance Report

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.1.0 / 2026-04-28: Captured W3 `財2-8` Seed adapter JSON, MSSQL, verifier, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Captured red-first, green tests, normalized-workbook MSSQL acceptance, source-to-database verification, and cleanup evidence for W3 `財2-8`.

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

Baseline result before W3 `財2-8` implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 35 passed.
- Integration tests: 4 passed.
- Unit tests: 87 passed.
- Total: 135 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `IPrivateCapitalExpenditurePersistence`, `PrivateCapitalExpenditureWritePlan`, `PrivateCapitalExpenditurePersistenceResult`, `PrivateCapitalExpenditureValueParser`, `PrivateCapitalExpenditureDataModel`, `PrivateCapitalExpenditureDataTable`, and `SqlPrivateCapitalExpenditurePersistence` did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 38 passed.
- Integration tests: 4 passed.
- Unit tests: 92 passed.
- Total: 143 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_private_capital_expenditure_mssql_acceptance.py
```

Result: passed.

## Real Workbook MSSQL Acceptance

Normalized workbook:

```text
/tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-8-accounting-private-capital-expenditure-5d28e9ffb9d2.normalized.xlsx
```

Normalization evidence:
- source sheet: `財2-8`.
- data rows: 102.
- output checksum: `837cdc1981d2fc93c6c6771fbda44ff528fec2088b4817c0835545eb062e4084`.
- data checksum: `5d28e9ffb9d25e7d199f0c18a6a19b717979794fda33ad736a9dd4cff335b4a1`.

MSSQL import command:

```bash
dotnet run --no-build --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  private-capital-expenditure import \
  --file /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-8-accounting-private-capital-expenditure-5d28e9ffb9d2.normalized.xlsx \
  --sheet 財2-8 \
  --target mssql
```

CLI result:
- success: true.
- tableName: `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE`.
- sourceRowCount: 102.
- preparedRowCount: 714.
- provider: `mssql`.
- committedRowCount: 714.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_private_capital_expenditure_mssql_acceptance.py \
  --xlsx /tmp/ipweb-web-address-w3-acceptance-1776957613/2階_會計私立_財2-4_財2-6至財2-10_-_備查後資料0419-財2-8-accounting-private-capital-expenditure-5d28e9ffb9d2.normalized.xlsx \
  --sheet 財2-8 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.private-capital-expenditure.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- databaseRowCount: 714.
- expandedRowCount: 714.
- actualSeqRptNowValue: 714.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `254541`, database `254541`.
  - `NT`: source `27053746`, database `27053746`.

Cleanup:
- `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `private-capital-expenditure import`.
- Report-specific contracts and records for W3 `財2-8`.
- Ordered seven-row capital-expenditure expansion preserving `EQUIPMENT`, `LIBEARY`, `INTANGIBLE`, `LAND`, `BUILDING`, `OTHER`, and `TOTAL`.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE` persistence data model and DataTable builder including `RPT_SEQ`.
- Python normalized-workbook-to-MSSQL acceptance verifier with row, expanded-row, numeric-sum, and sequence checks.

## Seed Adapter Acceptance - 2026-04-28

Scope:
- W3 `財2-8` `private-capital-expenditure import`.
- Runtime mode: `Infrastructure.Seed.DataPipeline` adapter mode.
- Shared support: `AccountingSeedPipelineSupport`.

Red-first evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter PrivateCapitalExpenditureImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj --filter Migrated_importers_do_not_depend_on_legacy_pipeline_executor
```

Expected failures before implementation:
- `PrivateCapitalExpenditureImporter` still accepted `TrackedPipelineExecutor`.
- `PrivateCapitalExpenditureSeedPipeline` did not exist.

Green evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter PrivateCapitalExpenditureImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Result:
- `PrivateCapitalExpenditureImporterFunctionalTests`: 3 passed.
- Architecture tests: 6 passed.
- Full `src/cli` solution: analyzer 7, functional 52, architecture 6, integration 4, unit 107 passed.

Normalized workbook:

```text
/tmp/ipweb-private-capital-expenditure-seed-acceptance-1777367406/私立學校-會計處-私立學校各項資本支出情形-財2-8-accounting-private-capital-expenditure-5d28e9ffb9d2.normalized.xlsx
```

Normalization evidence:
- source sheet: `財2-8`.
- data rows: 102.
- data checksum: `5d28e9ffb9d25e7d199f0c18a6a19b717979794fda33ad736a9dd4cff335b4a1`.

JSON acceptance:
- success: true.
- sourceRowCount: 102.
- preparedRowCount: 714.
- stage trace: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- database side effects: false.

MSSQL acceptance:
- success: true.
- committedRowCount: 714.
- database side effects: true.

Verifier result:
- schema: `ipweb.accounting.private-capital-expenditure.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 102.
- expandedRowCount: 714.
- databaseRowCount: 714.
- actualSeqRptNowValue: 714.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `254541`, database `254541`.
  - `NT`: source `27053746`, database `27053746`.

Cleanup:
- Re-ran `docker/accounting-import-mssql/run.sh`.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.
