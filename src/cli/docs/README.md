# CLI Docs Index

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-30
- Owner: CLI migration documentation
- Scope: `src/cli/docs`
- Changelog:
  - 1.0.0 / 2026-04-30: Established the folder-level entry point, routing rules, and reading order for CLI documentation.

## Purpose

This folder contains the contract, migration, acceptance, and review evidence for CLI import migration work.

Use this index before reading individual report folders. It defines where each type of document belongs and prevents new files from being placed in the wrong folder.

## Folder Map

| Folder | Role | Source-of-truth status |
| --- | --- | --- |
| `contracts/` | Machine-readable contracts, human narrative bindings, schemas, and contract changelog. | Contract source of truth. |
| `accounting-normalization/` | Excel split/transpose SOP, migration checklist, reverse analysis, QA plan, and handoff. | Normalization workflow source of truth. |
| `accounting-cli-runtime/` | Cross-report CLI runtime, Infrastructure.Seed migration, review gates, acceptance, worklog, and handoff. | Runtime and pipeline migration source of truth. |
| `accounting-*` report folders | Report-specific test plans, migration reviews, acceptance reports, and handoff notes. | Report-specific behavior evidence. |
| `student-report-migration/` | Student-series migration kickoff, inventory, worklog, and handoff. | Student migration planning and handoff record. |
| `qa-retrospectives/` | Post-incident findings and root-cause notes that apply across reports. | QA learning record. |
| `handoff-to-kernal/` | Historical primitive-model handoff material for the separate kernal project. | Transition archive; do not add new CLI work here. |

## Required Reading Order

1. `contracts/README.md`
   - Read when contract shape, YAML, narrative binding, schemas, or changelog authority is in scope.
2. `accounting-normalization/index.md`
   - Read when source workbook split/transpose, header flattening, report mapping, or workbook migration status is in scope.
3. `accounting-cli-runtime/README.md`
   - Read when CLI runtime, Infrastructure.Seed, direct stage convergence, review gates, or cross-report acceptance is in scope.
4. The relevant report folder.
   - Read its `test-plan.md`, `migration-contract-review.md`, and `acceptance-report.md` before changing report behavior.
5. `student-report-migration/`
   - Read when student-series report migration, inventory, first-slice selection, or handoff is in scope.
6. `qa-retrospectives/`
   - Read when a defect resembles a previous root-cause finding.

## Document Placement Rules

- Contract YAML belongs in `contracts/*.contract.yaml`.
- Human-readable contract semantics belong in `contracts/narratives/*.md`.
- JSON schemas belong in `contracts/schemas/*.json`.
- Contract version history belongs in `contracts/CHANGELOG.md`.
- Workbook normalization process, checklist, and transpose SOP belong in `accounting-normalization/`.
- Runtime, pipeline, Seed migration, and cross-report review gates belong in `accounting-cli-runtime/`.
- Report-specific test plans, reviews, acceptance evidence, and handoffs belong in that report's `accounting-*` folder.
- Student-series migration planning and first-slice handoff belong in `student-report-migration/` until report-specific student folders are established.
- Cross-report defect analysis belongs in `qa-retrospectives/`.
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

This cleanup intentionally keeps existing file paths stable. Several contracts and changelog entries reference current paths directly, especially files under `accounting-cli-runtime/` and `accounting-normalization/`.

If a later batch moves files into deeper archive folders, that batch must update all references in `contracts/`, report folders, changelogs, and handoff notes in the same commit.
