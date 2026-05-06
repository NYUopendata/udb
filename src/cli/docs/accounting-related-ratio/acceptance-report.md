# ACCOUNTING_RELATED_RATIO Acceptance Report

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-28
- Changelog:
  - 1.1.0 / 2026-04-28: Captured W2 `財1-5` Seed adapter rerun with red-first boundary test, green suite, JSON acceptance, MSSQL acceptance, verifier evidence, and cleanup.
  - 1.0.0 / 2026-04-24: Captured red-first, green tests, real workbook MSSQL acceptance, source-to-database verification, and cleanup evidence for W2 `財1-5`.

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

Baseline result before W2 `財1-5` implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 20 passed.
- Integration tests: 3 passed.
- Unit tests: 64 passed.
- Total: 96 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because `IRelatedRatioPersistence`, `RelatedRatioWritePlan`, `RelatedRatioPersistenceResult`, `RelatedRatioValueParser`, `RelatedRatioDataModel`, `RelatedRatioDataTable`, and `SqlRelatedRatioPersistence` did not exist.

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 24 passed.
- Integration tests: 3 passed.
- Unit tests: 70 passed.
- Total: 106 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_related_ratio_mssql_acceptance.py
```

Result: passed.

## Real Workbook MSSQL Acceptance

Source workbook:

```text
/home/cys/計畫工作/115/會計處/(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx
```

Normalization result:
- W2 batch success: true.
- `財1-5`: 46 rows, checksum `7dffe95f23d26734fafc5173a49152a51a014a1ddf4413d0bee7abc95ad6f796`.

MSSQL import command:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  related-ratio import \
  --file /tmp/ipweb-related-ratio-acceptance-1776991544/2階_會計國立-昱宏_財1-4至財1-6-給二科_115.04.20_-財1-5-accounting-public-related-ratio-7dffe95f23d2.normalized.xlsx \
  --sheet 財1-5 \
  --target mssql
```

CLI result:
- success: true.
- tableName: `ACCOUNTING_RELATED_RATIO`.
- sourceRowCount: 46.
- preparedRowCount: 184.
- provider: `mssql`.
- committedRowCount: 184.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
MSSQL_SA_PASSWORD=<local-test-db-credential> \
  python3 src/cli/tools/verify_related_ratio_mssql_acceptance.py \
  --xlsx "/home/cys/計畫工作/115/會計處/(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx" \
  --sheet 財1-5 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:
- schema: `ipweb.accounting.related-ratio.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 46.
- databaseRowCount: 184.
- expandedRowCount: 184.
- actualSeqRptNowValue: 184.
- expected values derived directly from the original source workbook.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `16836`, database `16836`.
  - `ACCOUNTING_PERCENT`: source `22844.56`, database `22844.56`.

Cleanup:
- `ACCOUNTING_RELATED_RATIO` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Seed Adapter Acceptance - 2026-04-28

Scope:

- Runtime change only: `related-ratio import` now executes through `Infrastructure.Seed.DataPipeline` adapter mode.
- Behavior preserved: existing header validation, four-row expansion, percent parsing, persistence, and public CLI outcome projection.

Red-first evidence:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter RelatedRatioImporterFunctionalTests
```

Result before adapter implementation:

- Expected failure: `Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption`.
- Cause: `RelatedRatioImporter` still accepted `TrackedPipelineExecutor`.

Green verification:

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter RelatedRatioImporterFunctionalTests
dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --filter StageAnalyzerTests
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Results:

- Related-ratio functional tests: 4 passed.
- Stage analyzer tests: 5 passed.
- Full CLI solution: analyzer 7 passed, functional 46 passed, integration 4 passed, architecture 4 passed, unit 107 passed.

Real normalized workbook:

```text
/tmp/accounting-normalization-policy-all-final/(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115/公立學校-會計處-國立學校財務相關比率-財1-5-accounting-public-related-ratio-7dffe95f23d2.normalized.xlsx
```

JSON acceptance:

- success: true.
- tableName: `ACCOUNTING_RELATED_RATIO`.
- sourceRowCount: 46.
- preparedRowCount: 184.
- stageTraces: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, `ProjectResult`.
- provider: `json`.
- database side effects: false.
- artifact: `/tmp/ipweb-related-ratio-seed-adapter-20260428.json`.

MSSQL acceptance:

- Test DB reset before import: `SYS_SEQ.SEQ_RPT.NOW_VALUE = 0`.
- success: true.
- tableName: `ACCOUNTING_RELATED_RATIO`.
- sourceRowCount: 46.
- preparedRowCount: 184.
- provider: `mssql`.
- committedRowCount: 184.
- database side effects: true.

Source-to-MSSQL verifier:

```bash
python3 src/cli/tools/verify_related_ratio_mssql_acceptance.py \
  --xlsx "/tmp/accounting-normalization-policy-all-final/(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115/公立學校-會計處-國立學校財務相關比率-財1-5-accounting-public-related-ratio-7dffe95f23d2.normalized.xlsx" \
  --sheet 財1-5 \
  --container accounting-import-mssql \
  --database IPWEB_ACCOUNTING_IT \
  --expected-start-now-value 0
```

Verifier result:

- schema: `ipweb.accounting.related-ratio.mssql-acceptance.v1`.
- success: true.
- sourceRowCount: 46.
- databaseRowCount: 184.
- expandedRowCount: 184.
- actualSeqRptNowValue: 184.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `16836`, database `16836`.
  - `ACCOUNTING_PERCENT`: source `22844.56`, database `22844.56`.

Acceptance finding:

- The verifier must use the same normalized workbook path that the CLI imported when checking `DATA_SOURCE`, because both CLI and verifier infer `DATA_SOURCE` from the file name.
- A verifier run against the original source workbook matched row count and numeric sums, but reported `DATA_SOURCE` mismatches because the original file name inferred `N/A` while the normalized import file inferred `ACCOUNTING`.

Cleanup:

- Re-ran `docker/accounting-import-mssql/run.sh` after acceptance.
- `ACCOUNTING_RELATED_RATIO` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `related-ratio import`.
- Report-specific contracts and records for W2 `財1-5`.
- Seed adapter-mode orchestration through `Infrastructure.Seed.DataPipeline`.
- Ordered four-row ratio expansion preserving `TotalIncome`, `Debts`, `Quick`, and `CashFlow`.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_RELATED_RATIO` persistence data model and DataTable builder including `RPT_SEQ`.
- Python source-to-MSSQL acceptance verifier with row, expanded-row, numeric-sum, and sequence checks.
