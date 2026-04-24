# ACCOUNTING_FINANCIAL_SITUATION Acceptance Report

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.1.0 / 2026-04-24: Captured financial-situation upsert red-first, green tests, docker schema update, 113 update acceptance, 114 insert acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Captured red-first, green tests, dual-sheet MSSQL acceptance, source-to-database verification, and cleanup evidence for W2 `財1-6-113` plus `財1-6-114`.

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

Baseline result before the upsert amendment:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 43 passed.
- Integration tests: 4 passed.
- Unit tests: 103 passed.
- Total: 159 passed.

## Red Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Expected red result before implementation:
- Compile failed because the upsert amendment surface was missing:
  - `IFinancialSituationQueryService`
  - `FinancialSituationExistingRecord`
  - `FinancialSituationLogDataModel`
  - `FinancialSituationLogDataTable`
  - updated `SqlFinancialSituationPersistence` constructor and result counts

## Green Evidence

Command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Result after implementation:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 43 passed.
- Integration tests: 4 passed.
- Unit tests: 107 passed.
- Total: 163 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_financial_situation_mssql_acceptance.py
```

Result: passed.

## Real Workbook MSSQL Acceptance

Normalization source artifacts:
- `財1-6-113` normalized workbook: `/tmp/ipweb-related-ratio-acceptance-1776991544/2階_會計國立-昱宏_財1-4至財1-6-給二科_115.04.20_-財1-6-113年度查核_已更新至115年3月_-accounting-public-financial-situation-113-25ce6a4c6368.normalized.xlsx`
- `財1-6-114` normalized workbook: `/tmp/ipweb-related-ratio-acceptance-1776991544/2階_會計國立-昱宏_財1-4至財1-6-給二科_115.04.20_-財1-6-114年度查核_已更新至115年3月_-accounting-public-financial-situation-114-744545033712.normalized.xlsx`

MSSQL import command pattern:

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  financial-situation import \
  --file <normalized.xlsx> \
  --sheet <trimmed-sheet-name> \
  --target mssql
```

Pre-acceptance schema refresh:
- `docker/accounting-import-mssql/run.sh` reran successfully.
- `ACCOUNTING_FINANCIAL_SITUATION_LOG` was created in the docker test database.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` reset to `0`.

`財1-6-113` bootstrap insert result:
- success: true.
- tableName: `ACCOUNTING_FINANCIAL_SITUATION`.
- sourceRowCount: 8.
- preparedRowCount: 22.
- provider: `mssql`.
- committedRowCount: 22.
- insertedRowCount: 22.
- updatedRowCount: 0.

`財1-6-113` update result:
- success: true.
- tableName: `ACCOUNTING_FINANCIAL_SITUATION`.
- sourceRowCount: 8.
- preparedRowCount: 22.
- provider: `mssql`.
- committedRowCount: 22.
- insertedRowCount: 0.
- updatedRowCount: 22.
- database side effects: true.

`財1-6-113` verifier result:
- schema: `ipweb.accounting.financial-situation.mssql-acceptance.v2`.
- success: true.
- sourceRowCount: 8.
- databaseRowCount: 22.
- expandedRowCount: 22.
- logRowCount: 22.
- actualSeqRptNowValue: 22.
- mode: `update`.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `231`, database `231`.
  - `YEAR`: source `2486`, database `2486`.
  - `COUNT`: source `65`, database `65`.

`財1-6-114` CLI result:
- success: true.
- tableName: `ACCOUNTING_FINANCIAL_SITUATION`.
- sourceRowCount: 8.
- preparedRowCount: 21.
- provider: `mssql`.
- committedRowCount: 21.
- database side effects: true.

`財1-6-114` verifier result:
- schema: `ipweb.accounting.financial-situation.mssql-acceptance.v2`.
- success: true.
- sourceRowCount: 8.
- databaseRowCount: 21.
- expandedRowCount: 21.
- logRowCount: 0.
- actualSeqRptNowValue: 21.
- mode: `insert`.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `210`, database `210`.
  - `YEAR`: source `2394`, database `2394`.
  - `COUNT`: source `61`, database `61`.

Cleanup:
- `ACCOUNTING_FINANCIAL_SITUATION` row count returned to 0.
- `ACCOUNTING_FINANCIAL_SITUATION_LOG` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `financial-situation import`.
- Shared report-specific contracts and records for W2 `財1-6-113` plus `財1-6-114`.
- Variable-row expansion preserving legacy `NONE`, `IMPROVE`, `REVISE`, `RECOVER`, `INQUIRY`, `OTHER`, and `TRACE` semantics.
- Trimmed sheet-name fallback for normalized workbook selection.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_FINANCIAL_SITUATION` persistence data model and DataTable builder including `RPT_SEQ`.
- Exact `ACCOUNTING_FINANCIAL_SITUATION_LOG` persistence data model and DataTable builder.
- Python normalized-workbook-to-MSSQL acceptance verifier with dual-mode insert/update, row, numeric-sum, LOG-row, and sequence checks.
