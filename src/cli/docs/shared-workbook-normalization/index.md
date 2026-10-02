# Shared Workbook Migration SOP Index

Document metadata:
- Version: 1.2.0
- Status: active
- Last updated: 2026-05-21
- Changelog:
  - 1.2.0 / 2026-05-21: Renamed the folder to `shared-workbook-normalization/` as the shared normalization and migration SOP root.
  - 1.1.0 / 2026-05-20: Clarified that this folder hosts the shared workbook-migration SOP; accounting remains the first reference rollout and keeps the stable path.
  - 1.0.0 / 2026-04-24: Established the agent entry index, reading order, and document routing for accounting normalization work.

## Purpose

This index is the entry point for the shared workbook normalization and downstream CLI migration SOP in this repo.

The folder path is `shared-workbook-normalization/` because the SOP, gates, and reading order are not limited to accounting. The accounting-specific checklist and evidence in this folder are the first reference rollout.

## Required Reading Order

1. `migration-sop.md`
   - Read first.
   - Defines the mandatory workflow, contract-driven order, acceptance gates, and known mistakes.
2. `migration-checklist.md`
   - Human-readable progress board.
   - Use it to locate the next sheet and current migration state.
3. `migration-checklist.yaml`
   - Machine-readable progress board.
   - Use it as the status source of truth for tooling and structured review.
4. `reverse-analysis.md`
   - Workbook inventory, sheet shapes, legacy mappings, and normalization constraints.
   - Read before reviewing a new report family.
5. `contract-revision-proposal.md`
   - Normalization-level contract changes and unresolved contract deltas.
   - Read when a new sheet requires contract amendment.
6. `qa-plan.md`
   - Normalization QA scope and business-behavior test intent.
   - Read before adding or changing normalization checks.
7. `review-rounds.md`
   - Recorded review passes and resolved review findings.
   - Read when resuming a partially reviewed normalization change.
8. `acceptance-report.md`
   - Normalization acceptance evidence and observed output facts.
   - Read before sign-off or before re-running acceptance.
9. `worklog.md`
   - Session-by-session operating notes.
   - Read after the core documents when resuming in-progress work.
10. `handoff.md`
    - Latest closeout snapshot for the next session.
    - Read last to sync with the most recent transfer point.

## File Routing

| Question | Source of truth |
| --- | --- |
| What process order is mandatory? | `migration-sop.md` |
| What slice is next in the current rollout board? | In this folder: `migration-checklist.yaml`, then `migration-checklist.md` |
| What workbook/header shape does this sheet have? | `reverse-analysis.md` |
| Does normalization contract need to change? | `contract-revision-proposal.md` |
| What QA behaviors are required? | `qa-plan.md` |
| What review findings already exist? | `review-rounds.md` |
| What acceptance evidence already exists? | `acceptance-report.md` |
| What happened in recent sessions? | `worklog.md`, then `handoff.md` |

## Standard Entry Sequences

### Start A New Sheet Migration

1. Read `migration-sop.md`.
2. Read `migration-checklist.yaml`.
3. Read the relevant section in `migration-checklist.md`.
4. Read `reverse-analysis.md`.
5. Read the latest report-specific contract/docs outside this folder.

### Resume An Interrupted Sheet

1. Read `migration-sop.md`.
2. Read `migration-checklist.md`.
3. Read `review-rounds.md`.
4. Read `worklog.md`.
5. Read `handoff.md`.

### Review Governance Or Evidence Drift

1. Read `migration-sop.md`.
2. Read `migration-checklist.yaml`.
3. Read `contract-revision-proposal.md`.
4. Read `qa-plan.md`.
5. Read `acceptance-report.md`.

## Operating Rules

- `migration-checklist.yaml` is the structured status source of truth for the accounting-first rollout board in this folder.
- `migration-checklist.md` is the human-readable projection of the same accounting rollout board.
- `migration-sop.md` defines the required order; do not infer a new order from session convenience.
- Report-specific implementation details belong in the report folder under `src/cli/docs/`, not in this SOP index.
