# ACCOUNTING_BALANCE_OF_PAYMENTS Migration Contract Review

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.1.0 / 2026-04-24: Marked W3 `財2-10` contract gate implemented after red-first, green tests, normalized-workbook MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for W3 `財2-10`.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W3 `財2-10` migration:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 38 passed.
- Integration tests: 4 passed.
- Unit tests: 92 passed.
- Total: 143 passed.

Observed migration gap:
- CLI does not expose `balance-of-payments import`.
- No typed importer exists for `ACCOUNTING_BALANCE_OF_PAYMENTS`.
- No persistence model or DataTable builder exists for `ACCOUNTING_BALANCE_OF_PAYMENTS`.
- No JSON or MSSQL provider exists for the balance-of-payments write plan.
- No normalized-workbook-to-MSSQL acceptance verifier exists for W3 `財2-10`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| W3 `財2-10` cannot be imported by CLI | Existing commands target prior report tables only | Add report import contract for `accounting.balance_of_payments.import` | Add functional importer and command tests |
| Field mapping could drift | Legacy maps one source row directly to one target row with four numeric columns | Bind direct row mapping for `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, and `ACCUMULATED_PROFIT_AND_LOSS` | Add row-mapping tests |
| `YEAR_TYPE` could be incorrectly persisted | Legacy DTO contains `YearType`, but the handler ignores it and the target table has no `YEAR_TYPE` column | Bind `YEAR_TYPE` as non-persisted legacy context only | Add persistence shape tests |
| Data source could drift | Legacy derives `DATA_SOURCE` from the file name | Bind file-name-based `DATA_SOURCE` with `N/A` fallback | Add data-source tests |
| `RPT_SEQ` could be omitted | This table includes the legacy auto-increment `RPT_SEQ` column | Bind `RPT_SEQ` to ordered source row index | Add DataTable column-order and value tests |
| Key allocation could drift | `BALANCE_PAYMENTS_KEY` uses `SEQ_RPT` for source row count | Bind key to `ISysSequenceService.GetsysKey("SEQ_RPT", source_row_count)` | Add key allocation and persistence tests |
| Acceptance could be too weak | Row count alone cannot catch numeric drift across four balance columns | Require source row, ordered value, numeric sum, and sequence checks | Add Python normalized-workbook-to-MSSQL verifier evidence |

## 3. Contract Review / Amendment

PO review:
- W3 `財2-10` is a report importer target, not a support sheet.
- One source row produces one persistence row.
- JSON remains the default provider and requires `--output`; MSSQL remains explicit through `--target mssql`.

System architecture review:
- Reuse the existing pipeline shape and persistence port pattern.
- Keep source DTO, business/domain row, write plan, and persistence data model separate.
- Keep QueryService read-only and preserve legacy university lookup semantics.
- This report owns its adapter and data model.

QA review:
- Tests must assert one-source-row to one-target-row mapping.
- DataTable column names and order must include `RPT_SEQ` exactly.
- `YEAR_TYPE` must not appear in the persistence data model or DataTable.
- MSSQL acceptance must compare all four balance numeric sums plus `RPT_SEQ`.

## 4. Contract Versioning

- `accounting.balance_of_payments.import`: `1.0.0`, initial CLI import contract.
- `accounting.balance_of_payments.persistence`: `1.0.0`, initial JSON/MSSQL persistence contract.
- CLI contract changelog: `1.24.0`, marks W3 `財2-10` migration implemented with normalized-workbook MSSQL acceptance evidence.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Normalized workbook import | `accounting.balance_of_payments.import` | Given accepted W3 `財2-10` rows, when the user imports without database side effects, then reviewable balance-of-payments rows are produced | source row count, prepared row count, year, data source, university key, four balance values |
| Required headers | `accounting.balance_of_payments.import` | Given a report missing a required business column, when import runs, then no writeable rows are produced | `MissingRequiredHeader`, no persistence result |
| Amount parsing | `accounting.balance_of_payments.import` | Given valid normalized amount values, when the report is imported, then stored numeric values preserve the worksheet business values | parsed amount, minus-value support, invalid-value rejection |
| JSON provider | `accounting.balance_of_payments.persistence` | Given valid rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL provider | `accounting.balance_of_payments.persistence` | Given valid rows and MSSQL target, when import commits, then rows are inserted with legacy key and fixed values | `RPT_SEQ`, `BALANCE_PAYMENTS_KEY`, fixed values, committed row count |
| MSSQL acceptance | `accounting.balance_of_payments.persistence` | Given normalized `財2-10` data and committed DB rows, when verifier runs, then ordered values and numeric sums match | row count, row values, `INCOME`, `EXPENDITURE`, `SURPLUS_OR_DEFICIT`, `ACCUMULATED_PROFIT_AND_LOSS`, `RPT_SEQ`, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- Final acceptance must use the normalized workbook consumed by the CLI, not the raw workbook.
