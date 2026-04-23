# ACCOUNTING_TUITIONS_FEES_INCOME Migration Contract Review

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.1.0 / 2026-04-23: Marked W1 `財2-2` contract gate implemented after green tests and MSSQL acceptance.
  - 1.0.0 / 2026-04-23: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for W1 `財2-2`.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W1 `財2-2` migration:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 7 passed.
- Integration tests: 3 passed.
- Unit tests: 47 passed.
- Total: 66 passed.

Observed migration gap:
- CLI only exposes the cash-flow report command and pipeline.
- No typed importer exists for `ACCOUNTING_TUITIONS_FEES_INCOME`.
- No persistence model or DataTable builder exists for `ACCOUNTING_TUITIONS_FEES_INCOME`.
- No JSON or MSSQL provider exists for the tuition-fees-income write plan.
- No source-to-MSSQL acceptance verifier exists for `財2-2`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| `財2-2` cannot be imported by CLI | Only `cash-flows import` is implemented | Add report import contract for `accounting.tuitions_fees_income.import` | Add functional importer test and command routing test |
| No DB write model exists | Existing persistence model is cash-flow specific | Add report-specific persistence contract | Add exact data model member and DataTable column tests |
| Legacy field names could drift | Table fields differ from cash-flow names | Bind public data model names to exact table columns | Assert constructor parameter names and ordered DataTable columns |
| Percent handling could drift | Legacy has different handling for headers with `%` | Bind percent parsing to legacy `Percent.Parse(value, false)` behavior for normalized `%` header | Add percent value tests for `0.25`, `25`, and invalid input |
| Key allocation could drift | `INCOME_KEY` uses the same `SEQ_RPT` legacy source | Bind `INCOME_KEY` to `ISysSequenceService.GetsysKey("SEQ_RPT", count)` | Add key allocation/persistence tests |
| University lookup could drift | Legacy calls `Public.GetUniversityKey` after padding school code | Reuse legacy university lookup semantics | Add resolver test for padded school code |
| Acceptance could be too weak | Row count alone cannot catch numeric shifts | Require source row, ordered value, numeric sum, and sequence checks | Add Python source-to-MSSQL verifier evidence |

## 3. Contract Review / Amendment

PO review:
- W1 `財2-2` is a report importer target, not a support sheet.
- JSON remains the default provider and requires `--output`.
- MSSQL remains explicit through `--target mssql`.

System architecture review:
- Use the existing pipeline shape and persistence port pattern.
- Keep DTO, domain/business row, write plan, and persistence data model separate.
- Keep QueryService read-only and preserve legacy university lookup semantics.
- Each report owns its adapter and data model; shared infrastructure remains limited to context, transaction, bulk insert, and key allocation.

QA review:
- Tests must isolate business behavior from implementation guards.
- DataTable column names and order must be asserted exactly.
- MSSQL acceptance must compare source values and numeric sums.

## 4. Contract Versioning

- `accounting.tuitions_fees_income.import`: `1.0.0`, initial CLI import contract.
- `accounting.tuitions_fees_income.persistence`: `1.0.0`, initial JSON/MSSQL persistence contract.
- CLI contract changelog: `1.8.0`, adds W1 `財2-2` migration contracts.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Normalized workbook import | `accounting.tuitions_fees_income.import` | Given accepted `財2-2` rows, when the user imports without database side effects, then reviewable tuition-fees-income rows are produced | row count, year, year type, source, university key, tuition income, total income, income percent |
| Required headers | `accounting.tuitions_fees_income.import` | Given a report missing a required business column, when import runs, then no writeable rows are produced | `MissingRequiredHeader`, no persistence result |
| Percent parsing | `accounting.tuitions_fees_income.import` | Given normalized percent headers, when values are imported, then the stored percent follows legacy `%` header behavior | `25` remains `25`, `0.25` remains `0.25`, invalid values fail |
| JSON provider | `accounting.tuitions_fees_income.persistence` | Given valid rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL provider | `accounting.tuitions_fees_income.persistence` | Given valid rows and MSSQL target, when import commits, then rows are inserted with legacy key and fixed values | `INCOME_KEY`, fixed values, committed row count |
| MSSQL acceptance | `accounting.tuitions_fees_income.persistence` | Given source `財2-2` and committed DB rows, when verifier runs, then ordered values and numeric sums match | row count, compared values, numeric sums, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- No test may assert only file existence without validating schema or business result.
- No test may combine header validation, value mapping, and DB side effect in one case.
- Final acceptance must compare numeric sums for `TUITION_INCOME`, `TOTAL_INCOME`, and `INCOME_PERCENT`.
