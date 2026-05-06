# ACCOUNTING_WEB_ADDRESS Acceptance Report

Document metadata:
- Version: 1.1.1
- Status: implemented
- Last updated: 2026-04-29
- Changelog:
  - 1.1.1 / 2026-04-29: Clarified that transition-only constructor tests were later replaced by Seed pipeline boundary architecture coverage.
  - 1.1.0 / 2026-04-28: Captured Seed adapter migration, local executor sunset cleanup, W2/W3 JSON acceptance, renewed MSSQL verifier evidence, and cleanup.
  - 1.0.0 / 2026-04-23: Captured red-first, green tests, W2/W3 real workbook MSSQL acceptance, source-to-database verification, and cleanup evidence for shared `ACCOUNTING_WEB_ADDRESS` migration.

## Process Evidence

Required order followed:
1. Failure baseline and root cause matrix recorded in `migration-contract-review.md`.
2. Contract YAML, narratives, changelog, and test plan created before implementation.
3. Red-first tests added and verified failing before implementation.
4. Implementation aligned to approved contracts.
5. Green test run and real MSSQL acceptance captured for both source variants.

## Baseline Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before `ACCOUNTING_WEB_ADDRESS` implementation:
- Total: 85 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `IWebAddressPersistence`, `WebAddressWritePlan`, `WebAddressPersistenceResult`, `WebAddressValueParser`, `WebAddressDataModel`, `WebAddressDataTable`, and `SqlWebAddressPersistence` did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 20 passed.
- Integration tests: 3 passed.
- Unit tests: 64 passed.
- Total: 96 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_web_address_mssql_acceptance.py
```

Result: passed.

## W2 Real Workbook MSSQL Acceptance

Source workbook:

```text
/home/cys/計畫工作/115/會計處/(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx
```

Normalization result:
- W2 batch success: true.
- `財1-4`: 46 rows, checksum `e0875f1c4f3da159db682a409230d95aafb56cbd811124a47da340c829f6f774`.

CLI result:
- success: true.
- tableName: `ACCOUNTING_WEB_ADDRESS`.
- sourceRowCount: 46.
- preparedRowCount: 46.
- provider: `mssql`.
- committedRowCount: 46.

Verifier result:
- schema: `ipweb.accounting.web-address.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 46.
- databaseRowCount: 46.
- actualSeqRptNowValue: 46.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `1035`, database `1035`.

## W3 Real Workbook MSSQL Acceptance

Source workbook:

```text
/home/cys/計畫工作/115/會計處/(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx
```

Normalization result:
- W3 batch success: true.
- `財2-4(0130已提供)`: 104 rows, checksum `3085d7eae339957ae2cc2e6c24ded66dfb6e00c91846365f90183c9ed20a9ad4`.

CLI result:
- success: true.
- tableName: `ACCOUNTING_WEB_ADDRESS`.
- sourceRowCount: 104.
- preparedRowCount: 104.
- provider: `mssql`.
- committedRowCount: 104.

Verifier result:
- schema: `ipweb.accounting.web-address.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 104.
- databaseRowCount: 104.
- actualSeqRptNowValue: 104.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `5356`, database `5356`.

Cleanup:
- `ACCOUNTING_WEB_ADDRESS` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `web-address import`.
- Shared report-specific contracts and records for W2 `財1-4` and W3 `財2-4(0130已提供)`.
- Shared pipeline stages and importer.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_WEB_ADDRESS` persistence data model and DataTable builder including `RPT_SEQ`.
- Python source-to-MSSQL acceptance verifier with row, value, numeric-sum, and sequence checks.

## Seed Adapter Acceptance - 2026-04-28

Scope:

- Moved `web-address import` orchestration to `Infrastructure.Seed.DataPipeline` adapter mode.
- Preserved the existing shared W2/W3 web-address stages as the behavior source.
- Removed the local `TrackedPipelineExecutor` after the transition boundary test reached its sunset condition.
- Removed `MigratedImporterBoundaryTests` in the same batch. The later cleanup replaced transition-only constructor assertions with shared architecture coverage that verifies public importers delegate to report Seed pipelines.

Red-first evidence:

- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter WebAddressImporterFunctionalTests` failed before implementation because `WebAddressImporter` still accepted `TrackedPipelineExecutor`.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj --filter Migrated_importers_do_not_depend_on_legacy_pipeline_executor` failed before implementation because `WebAddressSeedPipeline` did not exist.

Green evidence:

- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter WebAddressImporterFunctionalTests`: 5 passed.
- `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj`: 5 passed after sunset cleanup.
- `dotnet test src/cli/IPWeb.AccountingImport.slnx`: analyzer 7 passed, functional 54 passed, architecture 5 passed, integration 4 passed, unit 107 passed.

Normalization evidence:

- W2 normalized workbook: `/tmp/ipweb-web-address-seed-acceptance-0Fw6Jb/w2/公立學校-會計處-國立學校財務報表公告網址-財1-4-accounting-public-web-address-da54f1e5c7e2.normalized.xlsx`
- W2 rows: 46.
- W2 checksum: `da54f1e5c7e26cb158cf0b7dfa109be9c84b07739c21f47eef263d59294abbc5`.
- W3 normalized workbook: `/tmp/ipweb-web-address-seed-acceptance-0Fw6Jb/w3/私立學校-會計處-私立學校財務報表公告網址-財2-4_0130已提供_-accounting-private-web-address-c1cb2d7b10e6.normalized.xlsx`
- W3 rows: 104.
- W3 checksum: `c1cb2d7b10e6feb8272e66b5d2aead291994a0852e30eb87db4648600e93f4eb`.

JSON acceptance:

- W2 result: success true, tableName `ACCOUNTING_WEB_ADDRESS`, sourceRowCount 46, preparedRowCount 46, provider `json`, committedRowCount 46, `hasDatabaseSideEffects = false`.
- W3 result: success true, tableName `ACCOUNTING_WEB_ADDRESS`, sourceRowCount 104, preparedRowCount 104, provider `json`, committedRowCount 104, `hasDatabaseSideEffects = false`.
- Both JSON runs projected `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` in order.

MSSQL acceptance:

- W2 import result: success true, sourceRowCount 46, preparedRowCount 46, committedRowCount 46, `hasDatabaseSideEffects = true`.
- W2 verifier: success true, sourceRowCount 46, databaseRowCount 46, expectedStartNowValue 0, actualSeqRptNowValue 46, `RPT_SEQ` source/database sum `1035`, mismatch count 0.
- W3 import result: success true, sourceRowCount 104, preparedRowCount 104, committedRowCount 104, `hasDatabaseSideEffects = true`.
- W3 verifier: success true, sourceRowCount 104, databaseRowCount 104, expectedStartNowValue 0, actualSeqRptNowValue 104, `RPT_SEQ` source/database sum `5356`, mismatch count 0.

Cleanup:

- Re-ran `docker/accounting-import-mssql/run.sh` after acceptance.
- Test DB verification returned `active_university_count = 163`, `query_service_row_count = 163`, and `seq_rpt_now_value = 0`.
