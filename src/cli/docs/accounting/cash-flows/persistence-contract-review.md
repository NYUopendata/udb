# Cash-Flow Persistence Contract Review

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.2.0 / 2026-04-23: Added source-to-database value and numeric-sum acceptance gate after row-count-only verification risk review.
  - 1.1.0 / 2026-04-23: Added legacy equivalence review findings for SysSequence key generation, university lookup, QueryService SQL, YEAR_TYPE fallback, and DATA_SOURCE fallback.
  - 1.0.1 / 2026-04-23: Added explicit naming-drift root cause coverage and exact field-name test action for persistence data models.
  - 1.0.0 / 2026-04-23: Established the failure baseline, root cause matrix, contract amendment, versioning, test design packet, and QA planner review gate for cash-flow persistence expansion.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before persistence expansion: 35 tests passed.
Baseline result before legacy equivalence correction: 42 tests passed.

Observed failure baseline:
- `accounting.cash_flows_statement.import` v2 declares `dry_run_only`.
- `CommitStage` returns a dry-run result and has no persistence adapter.
- CLI serializes the full `ImportOutcome` JSON in command layer.
- There is no transaction context, bulk insert context, key allocator, or report-specific persistence adapter.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| No DB side effect is possible | Import contract explicitly excludes formal DB commit | Bump cash-flow import to v3 and add provider-selected persistence | Add MSSQL integration and rollback cases |
| JSON output is owned by command layer | JSON is not a persistence provider | Add persistence port and JSON artifact provider contract | Add artifact output and stdout summary cases |
| Write plan is overloaded | Dry-run payload doubles as output and write preparation model | Add report-specific persistence data model contract | Add data-table column shape test |
| Persistence model naming drift | DB data model used application-style property names instead of ImportExcel table field names | Require persistence data model public names to match table fields exactly | Add exact ordered field-name assertions |
| Key allocation is implicit legacy behavior | `SEQ_RPT` is not represented in CLI contracts | Add replaceable key allocator binding | Add allocator and DB sequence verification |
| Key allocation value shape drift | CLI wrote decimal sequence values instead of legacy 12-character uppercase hex keys | Bind key allocation to legacy SysSequenceService algorithm | Add SysSequence key formatting and persistence key tests |
| Dry-run university lookup drift | Dry-run used passthrough school code instead of legacy `Public.GetUniversityKey` lookup | Require read-only legacy university lookup for dry-run and MSSQL | Add dry-run resolver and command default tests |
| QueryService SQL drift | Dapper query added `ACTIVE`, `IS_OLD`, and current-state filters not present in legacy SQL | Bind Dapper QueryService to the legacy SQL predicate only | Add query SQL shape test |
| YEAR_TYPE fallback drift | CLI inferred from row/header and defaulted FY when legacy only used file name | Bind YEAR_TYPE to file-name-only resolver with `N/A` fallback | Add file-name and unknown-source tests |
| DATA_SOURCE fallback drift | CLI defaulted unknown file names to ACCOUNTING | Bind DATA_SOURCE to legacy patterns with `N/A` fallback | Add unknown-source tests |
| Acceptance too weak | MSSQL acceptance checked row count and selected fields only | Require source XLSX to database ordered value comparison and numeric sum comparison | Add Python verifier and acceptance evidence |
| Transaction boundary is missing | No context owns commit/rollback | Add persistence context capability | Add rollback / no partial rows test |

## 3. Contract Review / Amendment

PO review:
- JSON remains the default target so users do not accidentally write the database.
- JSON target now requires `--output`; stdout becomes a summary and no longer carries full row payload.
- MSSQL target is explicit through `--target mssql`.

System architecture review:
- `CommitStage` depends on a persistence port, not JSON or SQL concrete classes.
- XLSX/raw DTO, domain/business model, and persistence data model remain separate.
- Every report gets a report-specific persistence adapter; shared infrastructure only owns context, transaction, bulk insert, and key allocation.
- `CASH_FLOWS_KEY` allocation must call a SysSequenceService interface through the composition root; concrete Dapper/SQL details stay outside the accounting pipeline.
- QueryService may replace the database tool with Dapper, but its SQL predicate must remain equivalent to legacy `Public.GetUniversityKey`.

QA review:
- Tests must split data contract, orchestration, CLI behavior, and DB side effects.
- JSON artifact and MSSQL insert must be independently observable.
- Transaction rollback is a blocking acceptance case.

## 4. Contract Versioning

- `accounting.cash_flows_statement.import`: `2.0.0 -> 3.0.0`, breaking behavior.
- `accounting.test_db.bootstrap`: `1.0.0 -> 1.1.0`, minor integration support.
- `accounting.cash_flows_statement.import`: `3.0.0 -> 3.1.0`, legacy equivalence correction.
- `accounting.report_persistence.port`: `1.0.0 -> 1.1.0`, SysSequenceService binding.
- `accounting.cash_flows_statement.persistence`: `1.0.1 -> 1.1.0`, legacy field value equivalence binding.
- `accounting.cash_flows_statement.persistence`: `1.1.0 -> 1.2.0`, source-to-database acceptance verification.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| JSON output path required | `accounting.cash_flows_statement.import`, `accounting.report_persistence.port` | Given JSON target without output, when CLI runs, then it fails before import side effects | exit code 2, `MissingOutputPath`, no artifact |
| JSON artifact provider | `accounting.cash_flows_statement.persistence` | Given valid workbook and JSON output path, when CLI runs, then artifact contains write plan and stdout contains summary | artifact exists, schema id, row count, no `writePlan` on stdout |
| Commit port delegation | `accounting.report_persistence.port` | Given a write plan, when Commit stage runs, then it calls the configured port | captured request, captured write plan, persistence result projected |
| Persistence data model shape | `accounting.cash_flows_statement.persistence` | Given mapped cash-flow data model, when DataTable is built, then columns match DB table contract | ordered columns, table name, fixed values |
| MSSQL commit | `accounting.test_db.bootstrap`, `accounting.cash_flows_statement.persistence` | Given Docker MSSQL and valid workbook, when `--target mssql` runs, then cash-flow rows are inserted | row count, key allocated, fixed values |
| MSSQL rollback | `accounting.report_persistence.port` | Given a DB failure during commit, when adapter errors, then no partial rows remain | transaction rollback, table row count unchanged |
| Architecture direction | `accounting.report_persistence.port` | Given pipeline code, when architecture test scans dependencies, then Accounting does not depend on Infrastructure | no dependency from `Cli.Accounting` to `Cli.Infrastructure` |
| SysSequence key equivalence | `accounting.report_persistence.port`, `accounting.cash_flows_statement.persistence` | Given `SEQ_RPT` current value, when keys are allocated, then keys match legacy 12-char uppercase hex output | `000000000001`, ordered batch keys, no decimal key strings |
| Legacy university lookup equivalence | `accounting.cash_flows_statement.import` | Given dry-run or MSSQL target, when a university id is read, then the resolver executes the legacy `RIGHT('00'+CAST(...),4)` lookup | no passthrough default, no active/current/old filters, missing record returns empty key |
| Legacy YEAR_TYPE / DATA_SOURCE equivalence | `accounting.cash_flows_statement.import` | Given file names with and without legacy tokens, when business rules run, then file-name-only inference is used | public FY, private SY, unknown N/A, accounting-source N/A fallback |
| MSSQL source value acceptance | `accounting.cash_flows_statement.persistence` | Given source XLSX and committed MSSQL rows, when Python verifier runs, then ordered DB rows match source-derived values | row count, per-cell values, numeric sums, `SEQ_RPT.NOW_VALUE` |

## 6. QA Planner Review Gate

Known Contract Guardian verdict: `QA_PASS_WITH_CONDITIONS`.

Required conditions before implementation:
- Contract YAML and changelog must be updated before red tests.
- JSON summary and JSON artifact must be tested separately.
- MSSQL rollback must be represented by at least one integration or adapter-level test.
- Architecture dependency direction must be enforced.
- Final MSSQL acceptance must compare source XLSX values and numeric column sums, not row count only.

Unknown Risk Explorer findings:
- `SEQ_RPT` behavior in production may differ by database implementation. Keep `ISysSequenceService` replaceable.
- `SEQ_RPT` must now be modeled as legacy `SYS_SEQ` table behavior, not SQL Server sequence behavior.
- SQL Server bulk insert failure can happen after key allocation. Transaction boundary must include allocation and bulk insert.
- Large JSON artifact should not go to stdout.

Review Integrator verdict: `QA_PASS_WITH_CONDITIONS`.

Routing:
- Proceed to red-first only after the contract YAML, narratives, changelog, and this packet exist in the repo.
- If a test cannot map to a contract ref above, send it back to test design packet rather than adding it ad hoc.
