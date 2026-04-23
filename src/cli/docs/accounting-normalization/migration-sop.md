# Accounting Report Migration SOP

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-23
- Changelog:
  - 1.0.0 / 2026-04-23: Captured the migration strategy, required workflow, cautions, and known mistakes from the cash-flow migration sessions.

## Purpose

This SOP is the lookup guide for migrating accounting Excel report imports from `ImportExcel` into the .NET CLI flow. It records the process constraints learned from the cash-flow migration and the four-workbook accounting normalization pass.

The active sheet inventory is maintained in:
- `src/cli/docs/accounting-normalization/migration-checklist.yaml`
- `src/cli/docs/accounting-normalization/migration-checklist.md`

## Core Strategy

- Legacy equivalence is the acceptance source. The migration must preserve ImportExcel behavior for fields, SQL predicates, default values, report keys, and table columns.
- Contract-driven order is mandatory: contract review and versioning happen before red tests and implementation.
- Contract YAML is machine-readable only. Human rationale, business wording, and explanations live in narrative Markdown files and are linked through bindings.
- Source Excel files are read-only. Normalization may produce artifacts, manifests, validation reports, and checksums, but must not mutate the source workbook.
- XLSX DTO, domain/business model, and persistence data model are separate structures. They must not be reused across boundaries.
- Database reads use Dapper through QueryService and must materialize readonly DTOs before business use.
- Dapper is only a tool substitution. Query predicates must remain legacy-equivalent unless a contract explicitly changes behavior.
- Database writes are isolated behind persistence ports/adapters. Pipeline stages before Commit must not directly depend on JSON, SQL Server, bulk copy, or sequence implementation details.
- JSON is a persistence provider. It writes artifacts and stdout reports only a summary.
- MSSQL writes require explicit target selection. Dry-run and JSON paths must not accidentally write database rows.
- Acceptance must include row counts, ordered row values, and numeric column sum comparison against source-derived values.

## Required Workflow

1. Read current handoff/worklog, `CHARTER.md`, `PRINCIPLES.md`, contracts, and the migration checklist.
2. Select the next `CLI_PENDING` sheet from `migration-checklist.yaml`.
3. Run a failure baseline for the relevant solution/tests before changing behavior.
4. Build a root cause matrix: every missing capability maps to one contract action and one test action.
5. Review or amend contracts before implementation.
6. Update contract versioning: YAML, narrative Markdown, schemas if needed, and `src/cli/docs/contracts/CHANGELOG.md`.
7. Create a test design packet. GWT scenarios describe business behavior; AAA cases describe observable cases; implementation details go under technical guards.
8. Pass QA planner review before implementation. Reject duplicate tests, multi-objective tests, implementation-coupled business wording, and file-existence-only tests.
9. Red first: add tests that fail because the approved capability does not exist yet.
10. Implement only the approved scope.
11. Green: run unit, functional, integration, analyzer, and architecture tests appropriate to the changed surface.
12. Acceptance: run real workbook normalization and source-to-target verification. MSSQL acceptance must compare numeric sums, not row counts only.
13. Record evidence in docs and commit the completed migration step before starting the next sheet.

## Standard Architecture

- Preprocessor: source workbook plus config produces normalized workbook, manifest, validation report, and batch result.
- Pipeline: `ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`.
- Shared domain: reusable value objects live in `IP.Report.Domain`; they cannot depend on QueryService, Dapper, or database adapters.
- QueryService: CLI-local read-only Dapper adapter with readonly DTOs and legacy-equivalent SQL.
- Persistence: each report owns its persistence adapter and data model. Shared infrastructure owns context, transaction, bulk insert, and key allocation only.
- Test database: Docker MSSQL seeds QueryService reference data and keeps report tables empty before integration tests.
- Governance: architecture tests guard dependency direction; analyzers guard contract/pipeline constraints.

## Migration Gates Per Sheet

Each report sheet must complete these gates before it can move from `CLI_PENDING` to `CLI_DONE`:

- Contract entry exists and remains machine-readable.
- Legacy form/table equivalence is reviewed.
- Source headers and normalized headers are locked.
- Read-from-xlsx DTO is readonly and does not double as a data model.
- Domain/business model is separate from DTO and persistence data model.
- Persistence data model mirrors database columns exactly.
- JSON writer and database writer implement the shared persistence interface.
- Transaction and bulk insert behavior are covered.
- Dry-run may read `UNIVERSITY_KEY` but must not write.
- Acceptance compares source rows, target rows, numeric sums, and key sequence position where applicable.

## Cash-Flow Baseline Pattern

The completed `ACCOUNTING_CASH_FLOWS_STATEMENT` migration is the baseline pattern:

- `CASH_FLOWS_KEY` is allocated through `ISysSequenceService`.
- Key formatting is legacy-equivalent: uppercase hexadecimal padded to 12 characters.
- `UNIVERSITY_KEY` resolution follows legacy `Public.GetUniversityKey` semantics even during dry-run.
- `YEAR_TYPE` and `DATA_SOURCE` are file-name based; unmatched names resolve to `N/A`.
- JSON target requires `--output`; stdout is a provider summary.
- `--dry-run --target mssql` fails with `DryRunTargetConflict` before reading source data.
- MSSQL persistence wraps key allocation and bulk insert in one transaction boundary.
- Final acceptance uses a Python verifier that reads the source XLSX directly and compares database values and numeric sums.

## Cautions

- Do not rename database fields into application-style names in persistence data models.
- Do not add database query filters that are not present in legacy SQL.
- Do not treat support sheets as report import targets unless PO creates a separate requirement.
- Do not commit generated normalized workbooks, manifests, database `.local` artifacts, or unrelated local cache files.
- Do not build/test net4.8 legacy projects on this machine unless explicitly re-approved.
- Do not widen mutation-test scope to physical IO, command composition, or DB wiring until those surfaces have proper seams.
- Do not accept row-count-only MSSQL evidence.
- Do not start the next sheet migration before the current sheet has evidence and a commit.

## Known Mistakes To Prevent

| Mistake | Corrective rule |
| --- | --- |
| Contract was placed after implementation. | Contract review, amendment, and versioning must precede red tests. |
| Failure baseline and root cause matrix were skipped. | Record both before contract amendment. |
| Persistence model fields were renamed with application-style names. | Public names must match ImportExcel/table columns exactly. |
| `CASH_FLOWS_KEY` allocation drifted from legacy sequence behavior. | Use `ISysSequenceService` and legacy `SEQ_RPT` behavior. |
| Keys were emitted as decimal or non-padded values. | Use 12-character uppercase hexadecimal values. |
| Dry-run used passthrough school code. | Dry-run may read DB and must use legacy university lookup semantics. |
| Dapper QueryService added active/current/old filters. | Dapper SQL predicate must be legacy-equivalent. |
| `YEAR_TYPE` inferred values beyond legacy. | Unknown file names resolve to `N/A`. |
| `DATA_SOURCE` defaulted to `ACCOUNTING`. | Unknown source tokens resolve to `N/A`. |
| MSSQL acceptance checked only row count. | Compare ordered values and numeric sums from source XLSX. |
| JSON output was owned by command layer. | JSON is a persistence provider artifact. |
| Transaction, bulk insert, and key allocation were not behind a port. | Use persistence port and context abstractions. |
| `--dry-run --target mssql` reached DB path. | Reject before source read and adapter construction. |
| Write plan `DryRun` was hard-coded. | It must reflect selected persistence target. |
| GWT/AAA cases described implementation details. | Business behavior belongs in GWT/AAA; implementation checks belong in technical guards. |
| Rollback/no-partial-row behavior lacked tests. | Add adapter/integration coverage for failure before commit. |
| Mutation baseline included unisolated glue and IO. | Keep the 80% baseline on business-rule and persistence-mapping core until seams are added. |

## Commit Discipline

- Commit after each completed migration step.
- Stage only files belonging to the completed step.
- Exclude `.codex`, local cache files, generated workbooks, Docker `.local` artifacts, and unrelated user changes.
- Commit messages use zh-TW subject and include a body for feature, refactor, SQL, or broad changes.

