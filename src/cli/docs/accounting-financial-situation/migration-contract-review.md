# ACCOUNTING_FINANCIAL_SITUATION Migration Contract Review

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.1.0 / 2026-04-24: Marked W2 `財1-6-113` plus `財1-6-114` contract gate implemented after red-first, green tests, dual MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for W2 `財1-6-113` plus `財1-6-114`.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W2 `財1-6-113/114` migration:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 24 passed.
- Integration tests: 4 passed.
- Unit tests: 70 passed.
- Total: 107 passed.

Observed migration gap:
- CLI does not expose `financial-situation import`.
- No typed importer exists for `ACCOUNTING_FINANCIAL_SITUATION`.
- No persistence model or DataTable builder exists for `ACCOUNTING_FINANCIAL_SITUATION`.
- No JSON or MSSQL provider exists for the financial-situation write plan.
- No normalized-workbook-to-MSSQL acceptance verifier exists for W2 `財1-6-113/114`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| W2 `財1-6-113/114` cannot be imported by CLI | Existing commands target prior report tables only | Add report import contract for `accounting.financial_situation.import` | Add functional importer and command tests |
| Row expansion could drift | Legacy expands one source row into a variable number of situation rows | Bind ordered variable-row expansion and `TRACE` semantics | Add row-expansion tests |
| `ACTIVE` could drift to the newer default | Legacy `FrmAccountingFinancialSituation.cs` writes `ACTIVE = T` | Bind fixed value `ACTIVE = T` | Add write-plan and persistence tests |
| `RPT_SEQ` could be omitted | This table includes the legacy auto-increment `RPT_SEQ` column | Bind `RPT_SEQ` to ordered expanded row index | Add DataTable column-order and value tests |
| Key allocation could drift | `FINANCIAL_SITUATION_KEY` uses `SEQ_RPT` for expanded row count | Bind key to `ISysSequenceService.GetsysKey("SEQ_RPT", expanded_row_count)` | Add key allocation and persistence tests |
| Nullable text columns could collapse to empty strings inconsistently | `FACTOR`, `RESULT`, and `COMMENT` are nullable report columns | Bind nullable persistence mapping explicitly | Add DataTable/persistence tests |
| Acceptance could be too weak | Row count alone cannot catch expansion drift or count drift | Require row count, ordered value, numeric sum, and sequence checks | Add Python normalized-workbook-to-MSSQL verifier evidence |

## 3. Contract Review / Amendment

PO review:
- W2 `財1-6-113` and `財1-6-114` are report importer targets, not support sheets.
- One source row may produce zero, one, or many persistence rows depending on non-empty situation cells.
- `TRACE` is a persisted situation item, not only a note field.

System architecture review:
- Reuse the existing pipeline shape and persistence port pattern.
- Keep source DTO, business/domain expanded rows, write plan, and persistence data model separate.
- Keep QueryService read-only and preserve legacy university lookup semantics.
- Keep W4 private variants out of this implementation until `DOMAIN_DECISION` is resolved.

QA review:
- Tests must assert variable-row expansion and fixed expansion order.
- DataTable column names and order must include `RPT_SEQ` exactly.
- `ACTIVE = T` must be asserted because other accounting reports use a different value.
- MSSQL acceptance must compare ordered rows plus numeric sums for `RPT_SEQ`, `YEAR`, and `COUNT`.

## 4. Contract Versioning

- `accounting.financial_situation.import`: `1.0.0`, initial CLI import contract.
- `accounting.financial_situation.persistence`: `1.0.0`, initial JSON/MSSQL persistence contract.
- CLI contract changelog: `1.16.0`, marks shared public financial-situation migration implemented with dual-sheet MSSQL acceptance evidence.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Normalized workbook import | `accounting.financial_situation.import` | Given accepted W2 `財1-6` rows, when the user imports without database side effects, then only non-empty situation items become reviewable rows | source row count, expanded row count, year, data source, university key, situation order, `TRACE` factor, `COUNT` values |
| Optional result/comment | `accounting.financial_situation.import` | Given a report row with result or comment content, when the row expands, then each produced situation row carries the same business note values | propagated `RESULT`, propagated `COMMENT` |
| Required headers | `accounting.financial_situation.import` | Given a report missing a required business column, when import runs, then no writeable rows are produced | `MissingRequiredHeader`, no persistence result |
| JSON provider | `accounting.financial_situation.persistence` | Given valid expanded rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL provider | `accounting.financial_situation.persistence` | Given valid expanded rows and MSSQL target, when import commits, then rows are inserted with legacy key, `RPT_SEQ`, and fixed values | key shape, `RPT_SEQ`, `ACTIVE = T`, nullable fields, committed row count |
| MSSQL acceptance | `accounting.financial_situation.persistence` | Given normalized `財1-6` data and committed DB rows, when verifier runs, then ordered expanded values and numeric sums match | row count, ordered values, `RPT_SEQ` sum, `YEAR` sum, `COUNT` sum, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- Final acceptance must use the normalized workbook consumed by the CLI, not the raw workbook.
