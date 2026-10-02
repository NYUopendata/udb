# ACCOUNTING_FINANCIAL_SITUATION Migration Contract Review

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.3.0 / 2026-04-24: Marked the upsert amendment implemented after red-first tests, green suite, docker schema update, 113 update acceptance, 114 insert acceptance, and cleanup evidence.
  - 1.2.0 / 2026-04-24: Added upsert amendment packet for existing-year update, LOG snapshot persistence, and inserted-versus-updated evidence gates.
  - 1.1.0 / 2026-04-24: Marked W2 `財1-6-113` plus `財1-6-114` contract gate implemented after red-first, green tests, dual MSSQL acceptance, and cleanup evidence.
  - 1.0.0 / 2026-04-24: Recorded failure baseline, root cause matrix, contract amendments, versioning, and test design gate for W2 `財1-6-113` plus `財1-6-114`.

## 1. Failure Baseline

Baseline command:

```bash
dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore
```

Baseline result before W2 `財1-6-113/114` upsert amendment:
- Analyzer tests: 5 passed.
- Architecture tests: 4 passed.
- Functional tests: 43 passed.
- Integration tests: 4 passed.
- Unit tests: 103 passed.
- Total: 159 passed.

Observed upsert gap:
- `SqlFinancialSituationPersistence` always allocates fresh keys and bulk-inserts every row.
- No matching query exists for `(YEAR, UNIVERSITY_KEY, AUDIT_RANGE, SITUATION)`.
- No LOG snapshot model or DataTable exists for `ACCOUNTING_FINANCIAL_SITUATION_LOG`.
- `FinancialSituationPersistenceResult` cannot distinguish inserted and updated rows.
- Current verifier assumes every row is a first-version insert with `FINANCIAL_SITUATION_SERIAL_KEY = 1`.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| Existing-year rows are duplicated instead of updated | Current MSSQL provider has insert-only behavior | Amend persistence contract with match key and update path | Add update-path persistence tests |
| Existing values are overwritten without audit trail | No LOG snapshot table mapping exists in CLI | Bind LOG snapshot before update | Add LOG data-model/data-table and persistence tests |
| `SEQ_RPT` advances on updates | Current provider allocates keys for every row | Bind key allocation to insert rows only | Add mixed insert/update sequence tests |
| Persistence result hides operation mix | Current result only exposes committed row count | Add inserted-versus-updated counts to persistence result | Assert `InsertedRowCount` / `UpdatedRowCount` |
| Update acceptance could falsely pass | Existing verifier assumes `SERIAL_KEY = 1` and new keys every run | Add update-aware verifier mode and LOG checks | Add 113 update acceptance and mixed-mode checks |
| Layering could drift | Query service cannot live in Contracts because Contracts may not depend on Cli infrastructure | Keep query-service port in `Cli/Queries` and keep importer pipeline unchanged | Add architecture-safe unit coverage around persistence composition |

## 3. Contract Review / Amendment

PO review:
- `財1-6-113` is no longer a pure insert path; it updates existing annual findings.
- `財1-6-114` remains a first-import insert path.
- Update semantics are limited to improved-result text and note text; finding identity does not change.

System architecture review:
- Reuse the existing pipeline shape and persistence port pattern.
- Keep source DTO, business/domain expanded rows, write plan, and persistence data model separate.
- Keep matching query behavior read-only in `Cli/Queries`; do not make Contracts depend on `Cli.Infrastructure.Database`.
- Keep importer/write-plan stages unchanged; isolate upsert branching in report persistence.
- Add a dedicated LOG data model and DataTable builder; do not overload the main-table builder.

QA review:
- Tests must assert insert-only, update-only, and mixed insert/update batches.
- LOG rows must preserve the previous `FINANCIAL_SITUATION_SERIAL_KEY`.
- `ACTIVE = T` must stay unchanged in both main and LOG tables.
- Acceptance must distinguish `113` update mode from `114` insert mode and compare numeric sums in both modes.

## 4. Contract Versioning

- `accounting.financial_situation.import`: `1.0.0`, unchanged by the upsert amendment.
- `accounting.financial_situation.persistence`: `1.1.0`, adds existing-row match key, LOG snapshot, update path, and inserted/updated result counts.
- CLI contract changelog: `1.26.0`, records the upsert amendment packet before red-first implementation.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Normalized workbook import | `accounting.financial_situation.import` | Given accepted W2 `財1-6` rows, when the user imports without database side effects, then only non-empty situation items become reviewable rows | source row count, expanded row count, year, data source, university key, situation order, `TRACE` factor, `COUNT` values |
| Existing-year update | `accounting.financial_situation.persistence` | Given a matching 113 row already exists, when import commits, then the old row is logged and the main row is updated in place | no new key allocation, LOG row count, incremented serial, updated `RESULT`, updated `COMMENT`, unchanged `RPT_SEQ` |
| New-year insert | `accounting.financial_situation.persistence` | Given no matching row exists, when import commits, then rows are inserted with fresh keys and first-version serials | key shape, `FINANCIAL_SITUATION_SERIAL_KEY = 1`, `InsertedRowCount`, `UpdatedRowCount` |
| Mixed batch | `accounting.financial_situation.persistence` | Given one matched row and one unmatched row, when import commits, then update and insert both succeed inside one transaction | inserted row count, updated row count, sequence delta only for inserted rows |
| JSON provider | `accounting.financial_situation.persistence` | Given valid expanded rows and JSON target, when import commits, then a JSON artifact is written without DB side effects | artifact schema, table name, row count, no DB side effect |
| MSSQL acceptance update mode | `accounting.financial_situation.persistence` | Given normalized `財1-6-113` data and preloaded DB rows, when verifier runs after import, then updated main rows and LOG snapshots match the source-derived business data | row count, ordered values, `RPT_SEQ` sum, `YEAR` sum, `COUNT` sum, unchanged `SEQ_RPT.NOW_VALUE`, LOG snapshot count |
| MSSQL acceptance insert mode | `accounting.financial_situation.persistence` | Given normalized `財1-6-114` data and empty target rows, when verifier runs after import, then inserted rows match the source-derived business data | row count, ordered values, `RPT_SEQ` sum, `YEAR` sum, `COUNT` sum, advanced `SEQ_RPT.NOW_VALUE`, zero LOG rows |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before implementation:
- Contract YAML, narratives, changelog, and this review must exist before red tests.
- Red-first tests must map to the test design packet.
- Final acceptance must use the normalized workbook consumed by the CLI, not the raw workbook.
- Test DB schema must include `ACCOUNTING_FINANCIAL_SITUATION_LOG` before MSSQL acceptance runs.

Gate closeout:
- Red-first compile break confirmed on missing `IFinancialSituationQueryService` and `FinancialSituationExistingRecord`.
- Green suite reached 163 passing tests.
- Docker test DB schema now includes `ACCOUNTING_FINANCIAL_SITUATION_LOG`.
- Acceptance completed for both `113 update` and `114 insert` modes.
