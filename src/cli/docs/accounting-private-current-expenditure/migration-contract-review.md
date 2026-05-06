# ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE Migration Contract Review

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.1.0 / 2026-04-24: Marked W3 `財2-7` contract gate implemented after red-first, green tests, normalized-workbook MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for W3 `財2-7`.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W3 `財2-7` migration:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 32 passed.
- Integration tests: 4 passed.
- Unit tests: 81 passed.
- Total: 126 passed.

Observed migration gap:
- CLI does not expose `private-current-expenditure import`.
- No typed importer exists for `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`.
- No persistence model or DataTable builder exists for `ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE`.
- No JSON or MSSQL provider exists for the private-current-expenditure write plan.
- No normalized-workbook-to-MSSQL acceptance verifier exists for W3 `財2-7`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| W3 `財2-7` cannot be imported by CLI | Existing commands target prior report tables only | Add report import contract for `accounting.private_current_expenditure.import` | Add functional importer and command tests |
| Row expansion could drift | Legacy expands each source row into 10 fixed expenditure-type rows | Bind ordered expenditure expansion to `PERSONNEL`, `AGENCY`, `DEPRECIATION`, `SCHOLARSHIP`, `SUBSIDIZE`, `MAINTENANCE`, `INTEREST_EXPENSE`, `INVESTMENT_LOSS`, `OTHER`, `TOTAL` | Add row-expansion tests |
| Year type could drift | Legacy derives `YEAR_TYPE` from file name | Bind file-name-based `YEAR_TYPE` and `N/A` fallback | Add year-type tests |
| `RPT_SEQ` could be omitted | This table includes the legacy auto-increment `RPT_SEQ` column | Bind `RPT_SEQ` to ordered expanded row index | Add DataTable column-order and value tests |
| Key allocation could drift | `CURRENT_EXPENDITURE_KEY` uses `SEQ_RPT` for expanded row count | Bind key to `ISysSequenceService.GetsysKey("SEQ_RPT", source_row_count * 10)` | Add key allocation and persistence tests |
| Acceptance could be too weak | Row count alone cannot catch amount/percent drift | Require source row, expanded row, ordered value, numeric sum, and sequence checks | Add Python normalized-workbook-to-MSSQL verifier evidence |

## 3. Contract Review / Amendment

PO review:
- W3 `財2-7` is a report importer target, not a support sheet.
- One source row produces ten persistence rows because each expenditure type is a report item.
- JSON remains the default provider and requires `--output`; MSSQL remains explicit through `--target mssql`.

System architecture review:
- Reuse the existing pipeline shape and persistence port pattern.
- Keep source DTO, business/domain expanded rows, write plan, and persistence data model separate.
- Keep QueryService read-only and preserve legacy university lookup semantics.
- This report owns its adapter and data model.

QA review:
- Tests must assert the ten-row expansion per source row.
- DataTable column names and order must include `RPT_SEQ` exactly.
- MSSQL acceptance must compare `NT` and `EXPENDITURE_PERCENT` numeric sums and `RPT_SEQ`.

## 4. Contract Versioning

- `accounting.private_current_expenditure.import`: `1.0.0`, initial CLI import contract.
- `accounting.private_current_expenditure.persistence`: `1.0.0`, initial JSON/MSSQL persistence contract.
- CLI contract changelog: `1.20.0`, marks W3 `財2-7` migration implemented with normalized-workbook MSSQL acceptance evidence.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Normalized workbook import | `accounting.private_current_expenditure.import` | Given accepted W3 `財2-7` rows, when the user imports without database side effects, then reviewable expanded expenditure rows are produced | source row count, expanded row count, year, year type, data source, university key, expenditure types, amount values, percent values |
| Required headers | `accounting.private_current_expenditure.import` | Given a report missing a required business column, when import runs, then no writeable rows are produced | `MissingRequiredHeader`, no persistence result |
| Amount/percent parsing | `accounting.private_current_expenditure.import` | Given valid normalized amount and percent values, when the report is imported, then stored numeric values preserve the worksheet business values | parsed amount, parsed percent, parentheses-negative support |
| JSON provider | `accounting.private_current_expenditure.persistence` | Given valid expanded rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL provider | `accounting.private_current_expenditure.persistence` | Given valid expanded rows and MSSQL target, when import commits, then rows are inserted with legacy key and fixed values | `RPT_SEQ`, `CURRENT_EXPENDITURE_KEY`, fixed values, committed row count |
| MSSQL acceptance | `accounting.private_current_expenditure.persistence` | Given normalized `財2-7` data and committed DB rows, when verifier runs, then ordered expanded values and numeric sums match | row count, expanded values, `NT` sums, `EXPENDITURE_PERCENT` sums, `RPT_SEQ`, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- Final acceptance must use the normalized workbook consumed by the CLI, not the raw workbook.
