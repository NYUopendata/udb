# Accounting Normalization Handoff

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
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
- Tests:
  - `src/cli/tests/python/test_normalize_accounting_excel.py`
  - 9 tests cover grouped headers, trailing blank padding, overflow failure, missing sheet/header, no matching config, partial batch, and literal formula-like values.
- Docs/contracts:
  - `src/cli/docs/contracts/accounting-preprocessor.contract.yaml`
  - `src/cli/docs/contracts/schemas/accounting-normalization-config.schema.json`
  - `src/cli/docs/contracts/schemas/accounting-normalization-batch-result.schema.json`
  - `src/cli/docs/contracts/schemas/accounting-normalized-sheet-manifest.schema.json`
  - `src/cli/docs/accounting-normalization/*.md`

## Verification Already Run
- Python compile and unit tests: passed.
- JSON config/schema format checks: passed.
- .NET 10 targeted build: passed.
- .NET 10 targeted tests: 21 passed.
- Real Excel acceptance: 14 succeeded mappings, 0 failed.

## Important Constraints
- Do not build/test legacy net4.8 locally; the user stated this machine cannot establish net4.8.
- Do not touch or stage `IP_Web.Domain.UnitTests/IP_Web.Domain.UnitTests.csproj.lscache`; it is unrelated and pre-existing.
- Do not commit generated normalized workbooks or manifests from real source Excel; they are temporary artifacts.
- Future contract changes must follow the same governance flow before implementation.

## Suggested Next Steps
1. Review `src/cli/config/accounting-normalization.headers.json`, especially `財2-9` preserved columns (`保留欄1/2/3`) and target semantics.
2. If acceptable, prepare a commit scoped to `src/cli` docs/config/tests/tool changes only, excluding `.lscache`.
3. Run commit flow with `coding commit` convention or manual commit message. The root pre-commit hook may still fail on legacy WebApplication targets, so document any `--no-verify` exception if used.
4. Continue .NET CLI importer migration beyond `ACCOUNTING_CASH_FLOWS_STATEMENT` using the normalized workbooks as acceptance fixtures.

## Residual Risks
- The preprocessor verifies shape and data preservation, not DB import semantics for every target table.
- `target` metadata is traceability only; downstream importers still need their own contracts/tests.
- `財2-9/114年全部畫面` contains unlabelled source columns; the current config preserves them explicitly but business naming should be confirmed by PO/domain owner before importer implementation.
