# ACCOUNTING_FINANCIAL_SITUATION Acceptance Report

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-04-27
- Changelog:
  - 1.3.0 / 2026-04-27: Captured W4 `財2-9/114年全部畫面` formal production MSSQL integration acceptance without repeat-update mutation.
  - 1.2.0 / 2026-04-27: Captured W4 `財2-9/114年全部畫面` private CPA audit normalization, JSON acceptance, MSSQL insert acceptance, repeat-import update acceptance, LOG verification, verifier update, and cleanup evidence.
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

Latest full `src/cli` result after formal production verifier updates:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 45 passed.
- Integration tests: 4 passed.
- Unit tests: 107 passed.
- Total: 165 passed.

Python verifier compile:

```bash
python3 -m py_compile src/cli/tools/verify_financial_situation_mssql_acceptance.py
```

Result: passed.

Financial-situation scoped regression:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter FinancialSituation
```

Result after W4 private CPA verifier and query fixes:
- Unit tests: 9 passed.
- Functional tests: 7 passed.
- Total matched tests: 16 passed.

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

## W4 財2-9 Private CPA Audit Acceptance

Normalization source:
- Source workbook: `/home/cys/掛載/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/會計處/115.04.23第二階段/財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx`
- Normalized workbook: `/tmp/ipweb-financial-situation-w4-acceptance-1777273112/私立學校-會計處-委託會計師檢查私立各校財務之結果及追蹤辦理情形-114年全部畫面-accounting-private-cpa-audit-114-4365c8cfd8eb.normalized.xlsx`
- Normalized data rows: 36.
- Source SHA-256: `e58c77d50c5a4a99c33090f474aed11607fb6d0a0a37b21c703e96fd80129dd3`.
- Data checksum: `4365c8cfd8eb1ee715f24ce708d867d28f8008c2b1a82a87219ebd813c74c383`.

JSON target acceptance:
- success: true.
- sourceRowCount: 36.
- preparedRowCount: 100.
- provider: `json`.
- issues: none.

MSSQL insert acceptance:
- success: true.
- sourceRowCount: 36.
- preparedRowCount: 100.
- committedRowCount: 100.
- insertedRowCount: 100.
- updatedRowCount: 0.

MSSQL insert verifier:
- schema: `ipweb.accounting.financial-situation.mssql-acceptance.v2`.
- success: true.
- mode: `insert`.
- sourceRowCount: 36.
- databaseRowCount: 100.
- expandedRowCount: 100.
- logRowCount: 0.
- actualSeqRptNowValue: 100.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `4950`, database `4950`.
  - `YEAR`: source `11400`, database `11400`.
  - `COUNT`: source `191`, database `191`.

Repeat-import update acceptance:
- success: true.
- sourceRowCount: 36.
- preparedRowCount: 100.
- committedRowCount: 100.
- insertedRowCount: 0.
- updatedRowCount: 100.

MSSQL update verifier:
- schema: `ipweb.accounting.financial-situation.mssql-acceptance.v2`.
- success: true.
- mode: `update`.
- sourceRowCount: 36.
- databaseRowCount: 100.
- expandedRowCount: 100.
- logRowCount: 100.
- actualSeqRptNowValue: 100.
- mismatches: none.
- numeric sums matched:
  - `RPT_SEQ`: source `4950`, database `4950`.
  - `YEAR`: source `11400`, database `11400`.
  - `COUNT`: source `191`, database `191`.

Formal production MSSQL integration acceptance:
- Environment: `Production`.
- Database: `HEIP_114_PRODUCTION`; credentials are loaded from local override and intentionally omitted from documentation.
- Preflight:
  - Required objects existed: `ACCOUNTING_FINANCIAL_SITUATION`, `ACCOUNTING_FINANCIAL_SITUATION_LOG`, `SYS_SEQ`, `SYS_B_UNIVERSITY`.
  - `SYS_SEQ.SEQ_RPT.NOW_VALUE` before import: `321641169`.
  - Source school lookup missing count: `0`.
  - Existing `YEAR=114` rows for the source university set before import: `0`.
  - Formal `SYS_B_UNIVERSITY` contains duplicate historical rows for `UNIVERSITY_ID=1036`; verifier preserves first-row lookup semantics to match the CLI `QueryFirstOrDefault` resolver.
- Import command pattern:

```bash
IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT=Production \
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli/IPWeb.AccountingImport.Cli.csproj -- \
  financial-situation import \
  --file <W4 normalized 114年全部畫面> \
  --sheet '114年全部畫面' \
  --target mssql
```

- Import result:
  - success: true.
  - sourceRowCount: 36.
  - preparedRowCount: 100.
  - committedRowCount: 100.
  - insertedRowCount: 100.
  - updatedRowCount: 0.
- Verifier result:
  - schema: `ipweb.accounting.financial-situation.mssql-acceptance.v2`.
  - success: true.
  - mode: `insert`.
  - sourceRowCount: 36.
  - databaseRowCount: 100.
  - expandedRowCount: 100.
  - logRowCount: 0.
  - inserted key range: `0000132BDAD2` to `0000132BDB35`.
  - inserted `RPT_SEQ` range: `4111` to `4210`.
  - expectedEndNowValue: `321641269`.
  - actualSeqRptNowValue: `321641270`.
  - `allowSeqAdvance`: true, because formal DB uses a shared sequence and acceptance verifies the inserted key range rather than requiring no concurrent sequence advance.
  - mismatches: none.
  - numeric sums matched:
    - `RPT_SEQ`: source `416050`, database `416050`.
    - `YEAR`: source `11400`, database `11400`.
    - `COUNT`: source `191`, database `191`.
- No repeat-import update was executed against production, to avoid intentionally creating 100 LOG rows and mutating production rows beyond the requested insert integration acceptance.

Docker test DB cleanup:
- `ACCOUNTING_FINANCIAL_SITUATION` row count returned to 0.
- `ACCOUNTING_FINANCIAL_SITUATION_LOG` row count returned to 0.
- `SYS_SEQ.SEQ_RPT.NOW_VALUE` returned to 0.

## Implemented Surface

- CLI command: `financial-situation import`.
- Shared report-specific contracts and records for W2 `財1-6-113`, W2 `財1-6-114`, and W4 `財2-9/114年全部畫面`.
- Variable-row expansion preserving legacy `NONE`, `IMPROVE`, `REVISE`, `RECOVER`, `INQUIRY`, `OTHER`, and `TRACE` semantics.
- Private CPA audit source-profile expansion for `NONE`, labeled tracking counts, unlabeled total-count fallback, and `TRACE` detail rows.
- Trimmed sheet-name fallback for normalized workbook selection.
- Report-specific JSON and MSSQL persistence providers.
- Exact `ACCOUNTING_FINANCIAL_SITUATION` persistence data model and DataTable builder including `RPT_SEQ`.
- Exact `ACCOUNTING_FINANCIAL_SITUATION_LOG` persistence data model and DataTable builder.
- Python normalized-workbook-to-MSSQL acceptance verifier with public/private source profiles, dual-mode insert/update, row, numeric-sum, LOG-row, text escaping, and sequence checks.
