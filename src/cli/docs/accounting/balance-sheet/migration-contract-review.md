# ACCOUNTING_BALANCE_SHEET Migration Contract Review

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.1.0 / 2026-04-23: Marked W1 `財2-3` contract gate implemented after green tests and MSSQL acceptance; recorded the normalized numeric percent token amendment.
  - 1.0.0 / 2026-04-23: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for W1 `財2-3`.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W1 `財2-3` migration:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 11 passed.
- Integration tests: 3 passed.
- Unit tests: 53 passed.
- Total: 76 passed.

Observed migration gap:
- CLI does not expose `balance-sheet import`.
- No typed importer exists for `ACCOUNTING_BALANCE_SHEET`.
- No persistence model or DataTable builder exists for `ACCOUNTING_BALANCE_SHEET`.
- No JSON or MSSQL provider exists for the balance-sheet write plan.
- No source-to-MSSQL acceptance verifier exists for `財2-3`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| `財2-3` cannot be imported by CLI | Only cash-flow and tuition-fees-income report commands are implemented | Add report import contract for `accounting.balance_sheet.import` | Add functional importer test and command surface test |
| No DB write model exists | Existing persistence models are report-specific | Add report-specific persistence contract | Add exact data model member and DataTable column tests |
| Legacy field names could drift | Balance sheet table has distinct key and amount columns | Bind public data model names to exact table columns | Assert constructor parameter names and ordered DataTable columns |
| Percent handling could drift | Legacy has different handling for headers with `%` | Bind percent parsing to legacy `Percent.Parse(value, false)` behavior for normalized `%` header | Add percent value tests |
| Spreadsheet numeric percent token could drift | Normalized workbook can preserve numeric cells as exponent notation | Add `exponent` to the percent token contract without changing the stored business value | Add percent parser test and source-to-MSSQL verifier coverage |
| Key allocation could drift | `BALANCE_SHEET_KEY` uses the same `SEQ_RPT` legacy source | Bind key to `ISysSequenceService.GetsysKey("SEQ_RPT", count)` | Add key allocation/persistence tests |
| Acceptance could be too weak | Row count alone cannot catch numeric shifts | Require source row, ordered value, numeric sum, and sequence checks | Add Python source-to-MSSQL verifier evidence |

## 3. Contract Review / Amendment

PO review:
- W1 `財2-3` is a report importer target, not a support sheet.
- JSON remains the default provider and requires `--output`.
- MSSQL remains explicit through `--target mssql`.

System architecture review:
- Reuse the existing pipeline shape and persistence port pattern.
- Keep DTO, domain/business row, write plan, and persistence data model separate.
- Keep QueryService read-only and preserve legacy university lookup semantics.
- Each report owns its adapter and data model.

QA review:
- Tests must isolate business behavior from implementation guards.
- DataTable column names and order must be asserted exactly.
- MSSQL acceptance must compare source values and numeric sums.

## 4. Contract Versioning

- `accounting.balance_sheet.import`: `1.1.0`, implemented CLI import contract with normalized numeric percent token support.
- `accounting.balance_sheet.persistence`: `1.0.0`, initial JSON/MSSQL persistence contract.
- CLI contract changelog: `1.10.0`, marks W1 `財2-3` migration implemented with acceptance evidence.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Normalized workbook import | `accounting.balance_sheet.import` | Given accepted `財2-3` rows, when the user imports without database side effects, then reviewable balance-sheet rows are produced | row count, year, year type, source, university key, liabilities, assets, balance percent |
| Required headers | `accounting.balance_sheet.import` | Given a report missing a required business column, when import runs, then no writeable rows are produced | `MissingRequiredHeader`, no persistence result |
| Percent parsing | `accounting.balance_sheet.import` | Given normalized percent headers, when values are imported, then the stored percent follows legacy `%` header behavior | `25` remains `25`, `0.25` remains `0.25`, invalid values fail |
| JSON provider | `accounting.balance_sheet.persistence` | Given valid rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL provider | `accounting.balance_sheet.persistence` | Given valid rows and MSSQL target, when import commits, then rows are inserted with legacy key and fixed values | `BALANCE_SHEET_KEY`, fixed values, committed row count |
| MSSQL acceptance | `accounting.balance_sheet.persistence` | Given source `財2-3` and committed DB rows, when verifier runs, then ordered values and numeric sums match | row count, compared values, numeric sums, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- Final acceptance must compare numeric sums for `LIABILITIES`, `ASSETS`, and `BALANCE_PERCENT`.
