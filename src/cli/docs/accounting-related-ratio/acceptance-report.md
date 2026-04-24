# ACCOUNTING_RELATED_RATIO Acceptance Report

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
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

## Implemented Surface

- CLI command: `related-ratio import`.
- Report-specific contracts and records for W2 `財1-5`.
- Ordered four-row ratio expansion preserving `TotalIncome`, `Debts`, `Quick`, and `CashFlow`.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_RELATED_RATIO` persistence data model and DataTable builder including `RPT_SEQ`.
- Python source-to-MSSQL acceptance verifier with row, expanded-row, numeric-sum, and sequence checks.
