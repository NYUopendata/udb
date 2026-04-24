# ACCOUNTING_RELATED_RATIO Migration Contract Review

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
- 1.1.0 / 2026-04-24: Marked W2 `財1-5` contract gate implemented after red-first, green tests, real workbook MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-23: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for W2 `財1-5`.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W2 `財1-5` migration:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 20 passed.
- Integration tests: 3 passed.
- Unit tests: 64 passed.
- Total: 96 passed.

Observed migration gap:
- CLI does not expose `related-ratio import`.
- No typed importer exists for `ACCOUNTING_RELATED_RATIO`.
- No persistence model or DataTable builder exists for `ACCOUNTING_RELATED_RATIO`.
- No JSON or MSSQL provider exists for the related-ratio write plan.
- No source-to-MSSQL acceptance verifier exists for W2 `財1-5`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| W2 `財1-5` cannot be imported by CLI | Existing commands target prior report tables only | Add report import contract for `accounting.related_ratio.import` | Add functional importer and command tests |
| Row expansion could drift | Legacy expands each source row into 4 ratio rows | Bind ordered ratio expansion to `TotalIncome`, `Debts`, `Quick`, `CashFlow` | Add row-expansion tests |
| Ratio header handling could drift | Legacy supports normal percent headers and special `100` variants | Bind percent parsing mode per header token | Add percent parsing tests |
| `RPT_SEQ` could be omitted | This table includes the legacy auto-increment `RPT_SEQ` column | Bind `RPT_SEQ` to ordered generated row index after expansion | Add DataTable column-order and value tests |
| Key allocation could drift | `RELATED_RATIO_KEY` uses `SEQ_RPT` for expanded row count | Bind key to `ISysSequenceService.GetsysKey("SEQ_RPT", source_row_count * ratio_count)` | Add key allocation/persistence tests |
| Acceptance could be too weak | Row count alone cannot catch ratio value shifts | Require source row, expanded row, ordered value, numeric sum, and sequence checks | Add Python source-to-MSSQL verifier evidence |

## 3. Contract Review / Amendment

PO review:
- W2 `財1-5` is a report importer target, not a support sheet.
- One source row produces multiple persistence rows because each ratio type is a report item.
- JSON remains the default provider and requires `--output`; MSSQL remains explicit through `--target mssql`.

System architecture review:
- Reuse the existing pipeline shape and persistence port pattern.
- Keep source DTO, business/domain expanded rows, write plan, and persistence data model separate.
- Keep QueryService read-only and preserve legacy university lookup semantics.
- This report owns its adapter and data model.

QA review:
- Tests must assert the 4-row expansion per source row.
- DataTable column names and order must include `RPT_SEQ` exactly.
- MSSQL acceptance must compare `ACCOUNTING_PERCENT` numeric sums and `RPT_SEQ`.

## 4. Contract Versioning

- `accounting.related_ratio.import`: `1.0.0`, initial CLI import contract.
- `accounting.related_ratio.persistence`: `1.0.0`, initial JSON/MSSQL persistence contract.
- CLI contract changelog: `1.14.0`, marks W2 `財1-5` migration implemented with acceptance evidence.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Normalized workbook import | `accounting.related_ratio.import` | Given accepted W2 `財1-5` rows, when the user imports without database side effects, then reviewable expanded ratio rows are produced | source row count, expanded row count, year, data source, university key, ratio types, percent values |
| Required headers | `accounting.related_ratio.import` | Given a report missing a required business column, when import runs, then no writeable rows are produced | `MissingRequiredHeader`, no persistence result |
| Percent parsing | `accounting.related_ratio.import` | Given normal and `100` legacy ratio headers, when values are imported, then stored percent follows the header mode | normal header stores value, `100` header multiplies by 100 |
| JSON provider | `accounting.related_ratio.persistence` | Given valid expanded rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL provider | `accounting.related_ratio.persistence` | Given valid expanded rows and MSSQL target, when import commits, then rows are inserted with legacy key and fixed values | `RPT_SEQ`, `RELATED_RATIO_KEY`, fixed values, committed row count |
| MSSQL acceptance | `accounting.related_ratio.persistence` | Given source `財1-5` and committed DB rows, when verifier runs, then ordered expanded values and numeric sums match | row count, expanded values, `ACCOUNTING_PERCENT` sums, `RPT_SEQ`, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- Final acceptance must compare numeric sums for `ACCOUNTING_PERCENT` and generated `RPT_SEQ`.
