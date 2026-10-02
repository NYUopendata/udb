# CLI Docs Index

Document metadata:
- Version: 1.7.0
- Status: active
- Last updated: 2026-10-01
- Owner: CLI migration documentation
- Scope: `src/cli/docs`
- Changelog:
  - 1.7.0 / 2026-10-01: Added the business inventory to migration and CLI integration delivery area; candidate mappings retain existing family board authority.
  - 1.6.0 / 2026-05-21: Split the school17 pilot packet out of `student/` into the dedicated `school/` report-family root.
  - 1.5.0 / 2026-05-21: Reorganized report-family documentation under semantic folders (`accounting/`, `student/`) and renamed shared normalization/runtime folders.
  - 1.4.0 / 2026-05-21: Added the implemented shared MSSQL acceptance DB bootstrap renderer to documentation routing.
  - 1.3.0 / 2026-05-20: Added shared acceptance DB bootstrap contract routing after school17 pilot findings.
  - 1.2.0 / 2026-05-20: Clarified that `student/report-migration/` now also carries the active school pilot checklist and 校17 SOP packet until a dedicated school report folder exists.
  - 1.1.0 / 2026-05-20: Clarified that `shared-workbook-normalization/` is the shared workbook-migration SOP location; accounting is the first rollout, not the scope boundary.
  - 1.0.0 / 2026-04-30: Established the folder-level entry point, routing rules, and reading order for CLI documentation.

## Purpose

This folder contains the contract, migration, acceptance, and review evidence for CLI import migration work.

Use this index before reading individual report folders. It defines where each type of document belongs and prevents new files from being placed in the wrong folder.

## Folder Map

| Folder | Role | Source-of-truth status |
| --- | --- | --- |
| `contracts/` | Machine-readable contracts, human narrative bindings, schemas, and contract changelog. | Contract source of truth. |
| [`report-migration/`](report-migration/README.md) | Cross-unit historic business inventory, candidate mappings to migration and CLI, and generated checklist / Excel. | Business inventory integration entry; family boards retain migration and acceptance authority. |
| `shared-workbook-normalization/` | Shared workbook split/transpose, normalization, migration SOP, and first accounting rollout checklist/evidence. | Shared normalization/migration SOP source of truth. |
| `shared-cli-runtime/` | Cross-report CLI runtime, Infrastructure.Seed migration, review gates, acceptance, worklog, and handoff. | Runtime and pipeline migration source of truth. |
| `accounting/` | Accounting report-family migration evidence, grouped by report folder. | Accounting report-family evidence root. |
| `student/` | Student report-family migration inventory and planning. | Student report-family evidence root. |
| `school/` | School / course-network report-family migration evidence; currently includes the 校17 pilot packet. | School report-family evidence root. |
| `qa-retrospectives/` | Post-incident findings and root-cause notes that apply across reports. | QA learning record. |
| `handoff-to-kernal/` | Historical primitive-model handoff material for the separate kernal project. | Transition archive; do not add new CLI work here. |

## Required Reading Order

For cross-unit business inventory and command lookup, start with [`report-migration/README.md`](report-migration/README.md) and its generated checklist. Candidate mappings do not establish source-version acceptance.

1. `contracts/README.md`
   - Read when contract shape, YAML, narrative binding, schemas, or changelog authority is in scope.
2. `shared-workbook-normalization/index.md`
   - Read when source workbook split/transpose, header flattening, shared migration SOP, or the accounting-first rollout board is in scope.
3. `shared-cli-runtime/README.md`
   - Read when CLI runtime, Infrastructure.Seed, direct stage convergence, review gates, or cross-report acceptance is in scope.
4. The relevant report folder.
   - Read its `test-plan.md`, `migration-contract-review.md`, and `acceptance-report.md` before changing report behavior.
5. The relevant family root, such as `accounting/`, `student/`, or `school/`.
   - Read when report-family inventory, first-slice selection, handoff, or adoption of the shared migration SOP is in scope.
6. `qa-retrospectives/`
   - Read when a defect resembles a previous root-cause finding.

## Document Placement Rules

- Contract YAML belongs in `contracts/*.contract.yaml`.
- Cross-unit business inventory and source-profile relationships belong in `report-migration/`; generated views reference existing family boards rather than copying their authoritative status.
- Human-readable contract semantics belong in `contracts/narratives/*.md`.
- JSON schemas belong in `contracts/schemas/*.json`.
- Contract version history belongs in `contracts/CHANGELOG.md`.
- Shared acceptance DB bootstrap governance belongs in `contracts/shared-acceptance-db-bootstrap.contract.yaml` and its narrative binding; the implemented renderer is `src/cli/tools/acceptance/bootstrap_acceptance_db.py`; report folders record slice-specific dependency inventories and evidence tiers.
- Shared workbook normalization process and transpose SOP belong in `shared-workbook-normalization/`. Accounting is the first rollout board there, not the folder boundary.
- Runtime, pipeline, Seed migration, and cross-report review gates belong in `shared-cli-runtime/`.
- Accounting report-specific test plans, reviews, acceptance evidence, and handoffs belong under `accounting/<report>/`.
- Student-series migration planning and first-slice handoff belong under `student/`.
- School / course-network report migration planning and 校17 evidence belong under `school/`.
- Cross-report defect analysis belongs in `qa-retrospectives/`. These files are post-incident / root-cause retrospectives, not active report migration packets.
- New primitive-model governance material belongs in the kernal project, not under `handoff-to-kernal/`.

## Report Folder Baseline

Each active report folder should keep these files when applicable:

| File | Purpose |
| --- | --- |
| `test-plan.md` | Test scenarios and acceptance expectations for the report. |
| `migration-contract-review.md` | PO, system architecture, and QA review evidence for contract-driven migration. |
| `acceptance-report.md` | Observed verification evidence after implementation. |

Optional files may exist when the report has special handling, such as persistence review, reviewer handoff, upsert handoff, or domain review notes.

## Current Cleanup Boundary

Report-family folders are now grouped by top-level family to support future expansion across 5 report families and 100+ reports. If a later batch introduces a new family, create a new family root at `src/cli/docs/<family>/` and keep shared process/runtime material outside family roots unless it is truly family-specific.
