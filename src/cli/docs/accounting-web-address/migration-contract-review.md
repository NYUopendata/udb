# ACCOUNTING_WEB_ADDRESS Migration Contract Review

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-30
- Changelog:
  - 1.2.0 / 2026-04-30: Updated year contract after HEIP ERD confirmed `ACCOUNTING_WEB_ADDRESS.YEAR` is `INT NOT NULL`.
  - 1.1.0 / 2026-04-23: Marked shared W2/W3 `ACCOUNTING_WEB_ADDRESS` contract gate implemented after green tests and MSSQL acceptance.
  - 1.0.0 / 2026-04-23: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for shared W2 `財1-4` plus W3 `財2-4(0130已提供)` migration.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before `ACCOUNTING_WEB_ADDRESS` migration:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 15 passed.
- Integration tests: 3 passed.
- Unit tests: 58 passed.
- Total: 85 passed.

Observed migration gap:
- CLI does not expose `web-address import`.
- No typed importer exists for `ACCOUNTING_WEB_ADDRESS`.
- No persistence model or DataTable builder exists for `ACCOUNTING_WEB_ADDRESS`.
- No JSON or MSSQL provider exists for the web-address write plan.
- No source-to-MSSQL acceptance verifier exists for W2 `財1-4` or W3 `財2-4(0130已提供)`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| W2 `財1-4` and W3 `財2-4(0130已提供)` could split into divergent paths | Both sheets use `FrmAccountingWebAddress.cs` and target `ACCOUNTING_WEB_ADDRESS` | Add one shared import contract with two source variants | Add functional tests for both variants |
| No DB write model exists | Existing persistence models are report-specific | Add report-specific persistence contract | Add exact data model member and DataTable column tests |
| `RPT_SEQ` could be omitted | This table includes the legacy auto-increment `RPT_SEQ` column | Bind `RPT_SEQ` to ordered generated row index | Add DataTable column-order and value tests |
| Missing year could be mishandled | HEIP ERD defines `ACCOUNTING_WEB_ADDRESS.YEAR` as `INT NOT NULL` | Bind normalized year as a required output | Add import test for missing year rejection |
| Data source fallback could drift | Legacy form only maps selected file-name tokens | Bind unmatched file-name source to the established `N/A` fallback | Add parser test for unmatched file name |
| Acceptance could be too weak | This report has no source numeric business columns | Require row count, ordered value, generated numeric fields, and sequence checks | Add Python source-to-MSSQL verifier evidence |

## 3. Contract Review / Amendment

PO review:
- W2 `財1-4` and W3 `財2-4(0130已提供)` represent the same business report category for different institution sets.
- The migration unit is the shared `ACCOUNTING_WEB_ADDRESS` importer.
- JSON remains the default provider and requires `--output`; MSSQL remains explicit through `--target mssql`.

System architecture review:
- Reuse the existing pipeline shape and persistence port pattern.
- Keep read-from-xlsx DTO, business/domain row, write plan, and persistence data model separate.
- Keep QueryService read-only and preserve legacy university lookup semantics.
- One report-specific adapter owns both source variants.

QA review:
- Tests must cover both public and private source variants.
- DataTable column names and order must include `RPT_SEQ` exactly.
- MSSQL acceptance must compare source values, generated numeric fields, and `SEQ_RPT`.

## 4. Contract Versioning

- `accounting.web_address.import`: `1.0.0`, implemented shared CLI import contract.
- `accounting.web_address.persistence`: `1.0.0`, implemented JSON/MSSQL persistence contract.
- CLI contract changelog: `1.12.0`, marks shared W2/W3 `ACCOUNTING_WEB_ADDRESS` migration implemented with acceptance evidence.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Public workbook import | `accounting.web_address.import` | Given accepted W2 `財1-4` rows, when the user imports without database side effects, then reviewable web-address rows are produced | row count, required year, data source, university key, web address |
| Private workbook import | `accounting.web_address.import` | Given accepted W3 `財2-4(0130已提供)` rows, when the user imports without database side effects, then reviewable web-address rows are produced | row count, required year, data source, university key, web address |
| Required headers | `accounting.web_address.import` | Given a report missing a required business column, when import runs, then no writeable rows are produced | `MissingRequiredHeader`, no persistence result |
| JSON provider | `accounting.web_address.persistence` | Given valid rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL provider | `accounting.web_address.persistence` | Given valid rows and MSSQL target, when import commits, then rows are inserted with legacy key and fixed values | `RPT_SEQ`, `WEB_ADDRESS_KEY`, fixed values, committed row count |
| MSSQL acceptance | `accounting.web_address.persistence` | Given source sheets and committed DB rows, when verifier runs, then ordered values and generated numeric fields match | row count, compared values, `RPT_SEQ`, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- Final acceptance must run for both W2 `財1-4` and W3 `財2-4(0130已提供)`.
