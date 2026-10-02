# Shared CLI Runtime Docs Index

Document metadata:
- Version: 1.2.0
- Status: active
- Last updated: 2026-10-01
- Owner: CLI migration
- Scope: `src/cli/docs/shared-cli-runtime`
- Changelog:
  - 1.2.0 / 2026-10-01: Added Roslyn architecture review evidence for the student branch and current accounting mainline.
  - 1.1.0 / 2026-05-21: Renamed the folder to `shared-cli-runtime/` because the runtime decisions apply across report families.
  - 1.0.0 / 2026-04-30: Established the runtime folder entry point and separated current direct Seed evidence from historical adapter evidence.

## Purpose

This folder records cross-report CLI runtime decisions and evidence. It covers environment handling, `Infrastructure.Seed.DataPipeline` adoption, adapter-mode history, direct Seed-stage convergence, review gates, acceptance, worklog, and handoff.

Report-specific behavior remains in each report folder. Contract source of truth remains under `../contracts/`.

## Reading Order

1. `migration-contract-review.md`
   - Baseline contract review for the shared runtime environment.
2. `test-plan.md`
   - Shared runtime and orchestration test expectations.
3. `infrastructure-seed-adoption-plan.md`
   - Adoption policy, dependency boundary, and legacy removal gates.
4. `infrastructure-seed-pipeline-migration-sop.md`
   - Step-by-step SOP for adapter-mode migration and direct Seed-stage convergence.
5. `infrastructure-seed-agent-effectiveness-evaluation.md`
   - Evaluation of Seed plus contract-driven typed pipeline effect on agent-limited implementation work.
6. Direct Seed review gate files for the current importer family.
7. Adapter review gate files only when reconstructing historical transition evidence.
8. `acceptance-report.md`, then `worklog.md`, then `handoff.md`.

## File Groups

### Runtime Baseline

| File | Purpose |
| --- | --- |
| `migration-contract-review.md` | Shared runtime contract review evidence. |
| `test-plan.md` | Runtime test scenarios. |
| `acceptance-report.md` | Runtime acceptance evidence. |
| `worklog.md` | Session-by-session runtime migration notes. |
| `handoff.md` | Latest runtime closeout snapshot. |

### Infrastructure.Seed Adoption

| File | Purpose |
| --- | --- |
| `infrastructure-seed-adoption-plan.md` | Dependency strategy, adapter start point, and removal gate authority. |
| `infrastructure-seed-pipeline-migration-sop.md` | Required migration procedure. |
| `infrastructure-seed-agent-effectiveness-evaluation.md` | Evaluation record for typed Seed pipeline and contract-driven work. |

### Direct Seed Convergence

Use these files for current review evidence when the report no longer needs adapter mode:

| File pattern | Purpose |
| --- | --- |
| `direct-seed-*-contract-review-rounds.md` | PO, system architecture, and QA contract review rounds for direct Seed-stage convergence. |
| `direct-seed-*-qa-review-gate.md` | Existing, exploratory, and QA review gate evidence for direct Seed-stage convergence. |

### Adapter Transition Archive

Use these files only when reconstructing the adapter-mode transition history:

| File pattern | Purpose |
| --- | --- |
| `seed-adapter-*-contract-review-rounds.md` | Historical adapter-mode contract review rounds. |
| `seed-adapter-*-qa-review-gate.md` | Historical adapter-mode QA review gate evidence. |

## Current State

Direct Seed-stage convergence is the current path. Adapter-mode files remain as historical evidence and should not be used as the default implementation target for new accounting import work.

Do not add new adapter-mode docs unless a deliberate rollback or compatibility investigation is approved and recorded in the relevant contract changelog.

## Architecture Review Evidence

- [2026-10-01 Roslyn architecture audit](roslyn-architecture-audit-2026-10-01/README.md): Student and accounting snapshot nodes, semantic dependencies, build/test evidence, reproduced failures, and prioritized boundary findings. This is review evidence; it does not change migration or acceptance status.

- [Foreign student Seed orchestration fix](roslyn-architecture-audit-2026-10-01/execution-comparison/post-fix/README.md): Multi-sheet generic batches, connected seven-role execution, regression tests, and updated Roslyn visualization.
