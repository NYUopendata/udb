# Direct Seed-Stage Convergence Contract Review Rounds

Document metadata:
- Version: 1.0.0
- Status: active
- Last updated: 2026-04-29
- Scope: Remove local `IStage` contract while preserving Seed adapter-mode behavior.
- Changelog:
  - 1.0.0 / 2026-04-29: Recorded PO, system architecture, and QA review for the first direct Seed-stage convergence slice.

## Review Rule

This convergence slice must pass three review roles before closeout:

- PO review: confirms no import semantics, row expansion, or persistence behavior changes.
- System Architecture review: confirms dependency direction moves away from repository-local pipeline contracts and toward `Infrastructure.Seed`.
- QA review: confirms replacement analyzer tests and full importer behavior tests protect the removed local contract.

## Round 1 - Scope And Risk

### PO Review

- Status: pass.
- Finding: Removing local `IStage` must not change any source workbook, normalized header, row expansion, target table, or CLI output.
- Decision: This slice is runtime-governance only. It must not implement `尚需追蹤名單1`.

### System Architecture Review

- Status: pass with conditions.
- Finding: All active importers already have Seed DataPipeline definitions; keeping a repository-local stage interface now creates a second runtime contract.
- Decision: Delete local `IStage` and bind analyzer stage execution rules to `[Stage]` classes.
- Condition: Seed adapter interfaces remain the orchestration boundary. Do not recreate a local executor or local pipeline interface.

### QA Review

- Status: pass with conditions.
- Finding: If `IPAC013` only detects `IStage`, deleting the interface would silently allow direct stage execution.
- Decision: Red-first analyzer tests must prove `[Stage]` classes no longer need `IStage` and direct `[Stage].Execute()` still reports `IPAC013`.
- Condition: Full `src/cli` tests must pass after mechanical stage-class changes.

## Round 2 - Implementation Review

### PO Review

- Status: pass.
- Finding: Report stage logic was not changed; only interface declarations and analyzer rules changed.
- Decision: Business behavior remains governed by existing importer functional tests and acceptance reports.

### System Architecture Review

- Status: pass.
- Finding: `IPWeb.AccountingImport.Contracts.Pipeline.IStage` was deleted.
- Finding: Report stage classes remain `[Stage]`-attributed sealed classes with one public `Execute` method.
- Finding: Seed adapter classes still implement `Infrastructure.Seed.DataPipeline` stage interfaces.
- Decision: Gate 5 in the Seed adoption plan is now satisfied for active source code.

### QA Review

- Status: pass.
- Finding: Red-first analyzer tests failed before analyzer update because `IPAC010` still required `IStage` and direct no-interface stage calls did not report `IPAC013`.
- Finding: Analyzer tests passed after rebinding stage shape/execution rules.
- Decision: Continue to full suite verification.

## Round 3 - Closeout

### PO Review

- Status: pass.
- Finding: No importer contract changed its business mapping. `尚需追蹤名單1` remains reviewed-deferred.

### System Architecture Review

- Status: pass.
- Finding: Local executor and local stage interface are both removed. Remaining pipeline authority is `Infrastructure.Seed.DataPipeline`.
- Finding: The adapter helper still wraps report behavior classes; full direct Seed implementation is a future cleanup, not part of this slice.

### QA Review

- Status: pass.
- Evidence: `dotnet test src/cli/IPWeb.AccountingImport.slnx` passed: analyzer 7, functional 54, architecture 5, integration 4, unit 107.
