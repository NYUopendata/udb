# Accounting Normalization Handoff

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-04-27
- Changelog:
  - 1.3.0 / 2026-04-27: Added W4 `財2-9/114年全部畫面` formal production MSSQL insert acceptance evidence.
  - 1.2.0 / 2026-04-27: Recorded W4 `財2-9/114年全部畫面` JSON, MSSQL insert, repeat-import update, LOG, and cleanup acceptance.
  - 1.1.0 / 2026-04-27: Updated W4 `財2-9` handoff after paired-row normalization and shared financial-situation source-profile implementation.
  - 1.0.0 / 2026-04-23: Captured the implemented and verified handoff for generic accounting normalization.

## Current State
- Branch: `feature/accounting-cash-flows-cli-prototype`
- Work is implemented and verified, but not committed.
- The active migration focus is Python source Excel normalization for accounting import acceptance.
- The contract is now generic across configured accounting sheets through `sourceHeaders + headers`.

## What Changed
- Runtime:
  - `src/cli/tools/normalize_accounting_excel.py`
  - `sourceHeaders` locates the ordered source header block.
  - `headers` is the only output header row.
  - Trailing blank source cells are padded to configured width.
  - Non-empty overflow fails with `ColumnCountMismatch`.
- Config:
  - `src/cli/config/accounting-normalization.headers.json`
  - 14 configured mappings across four source Excel files.
  - W4 `114年全部畫面` now normalizes to one flat 11-column header and 36 logical school rows. `保留欄1/2/3`, bottom `合計`, and statistical explanation rows are excluded.
  - W4 `114年全部畫面` is the only current mapping that declares both `materializeMergedCells` and `mergePairedResultExplanationRows`; those transforms repair presentation shape before the C# importer sees rows.
- Tests:
  - `src/cli/tests/python/test_normalize_accounting_excel.py`
  - 9 tests cover grouped headers, trailing blank padding, overflow failure, missing sheet/header, no matching config, partial batch, and literal formula-like values.
- Docs/contracts:
  - `src/cli/docs/contracts/accounting-preprocessor.contract.yaml`
  - `src/cli/docs/contracts/schemas/accounting-normalization-config.schema.json`
  - `src/cli/docs/contracts/schemas/accounting-normalization-batch-result.schema.json`
  - `src/cli/docs/contracts/schemas/accounting-normalized-sheet-manifest.schema.json`
  - `src/cli/docs/shared-workbook-normalization/*.md`

## Verification Already Run
- Python compile and unit tests: passed.
- JSON config/schema format checks: passed.
- .NET 10 targeted build: passed.
- .NET 10 targeted tests: 21 passed.
- Real Excel acceptance: 14 succeeded mappings, 0 failed.
- Financial-situation scoped tests: `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter FinancialSituation` passed 16 matched tests.
- Real W4 normalized workbook JSON acceptance passed: 36 source rows expanded to 100 prepared rows.
- Real W4 normalized workbook MSSQL insert acceptance passed: 100 inserted rows, `SEQ_RPT = 100`, numeric sums matched.
- Real W4 repeat-import update acceptance passed: 100 updated rows, 100 LOG rows, `SEQ_RPT` remained 100, numeric sums matched.
- Formal production MSSQL insert acceptance passed for W4 `114年全部畫面`: 36 source rows expanded to 100 inserted rows, key range `0000132BDAD2` to `0000132BDB35`, logRowCount 0, numeric sums matched. Production repeat-update was intentionally not run.

## Important Constraints
- Do not build/test legacy net4.8 locally; the user stated this machine cannot establish net4.8.
- Do not touch or stage `IP_Web.Domain.UnitTests/IP_Web.Domain.UnitTests.csproj.lscache`; it is unrelated and pre-existing.
- Do not commit generated normalized workbooks or manifests from real source Excel; they are temporary artifacts.
- Future contract changes must follow the same governance flow before implementation.

## Suggested Next Steps
1. Keep W4 `尚需追蹤名單1` separate until PO/domain confirms whether and how it merges into `ACCOUNTING_FINANCIAL_SITUATION`.
2. If acceptable, prepare a commit scoped to `src/cli` docs/config/tests/tool/importer changes only.
3. Run commit flow with `coding commit` convention or manual commit message. The root pre-commit hook may still fail on legacy WebApplication targets, so document any `--no-verify` exception if used.

## Residual Risks
- The preprocessor verifies shape and data preservation, not DB import semantics for every target table.
- `target` metadata is traceability only; downstream importers still need their own contracts/tests.
- W4 `114年全部畫面` source-profile behavior is implemented and MSSQL-accepted for insert and repeat-import update.
- W4 `114年全部畫面` formal production insert acceptance is complete; update-mode LOG behavior remains verified only in the isolated MSSQL test container.
- W4 `尚需追蹤名單1` remains a domain-decision item and should not be silently merged into the private CPA audit source profile.
