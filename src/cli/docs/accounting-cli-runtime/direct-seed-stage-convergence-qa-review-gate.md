# Direct Seed-Stage Convergence QA Review Gate

Document metadata:
- Version: 1.0.1
- Status: active
- Last updated: 2026-04-29
- Scope: QA gate for removing repository-local `IStage` while preserving Seed adapter behavior.
- Changelog:
  - 1.0.1 / 2026-04-29: Closed follow-up cleanup for analyzer compatibility residue and transition-only constructor tests.
  - 1.0.0 / 2026-04-29: Added three-role QA gate for the first direct Seed-stage convergence slice.

## Round 1 - Test Design

### Existing Reviewer

- Status: pass with conditions.
- Required proof: Existing importer functional tests must still pass because stage behavior should not change.

### Exploratory Reviewer

- Status: pass with conditions.
- Required proof: Source code search must show no active dependency on `IPWeb.AccountingImport.Contracts.Pipeline.IStage`.

### QA Reviewer

- Status: pass with conditions.
- Required proof: Analyzer tests must show `[Stage]` no longer requires local `IStage`, while direct `[Stage].Execute()` still reports `IPAC013`.

## Round 2 - Implementation Gate

### Existing Reviewer

- Status: pass.
- Evidence: Targeted importer functional tests passed for financial-situation, cash-flow, and web-address.

### Exploratory Reviewer

- Status: pass.
- Evidence: `rg "IPWeb.AccountingImport.Contracts.Pipeline|IStage<|IsLegacyStage" src/cli/src src/cli/tests -g"*.cs"` reports no active local stage contract or compatibility branch usage after deleting `IStage.cs`.

### QA Reviewer

- Status: pass.
- Evidence: `StageAnalyzerTests` passed after red-first update and analyzer rebinding.

## Round 3 - Closeout Gate

### Existing Reviewer

- Status: pass.
- Evidence: Full `src/cli` solution tests passed after local `IStage` removal.

### Exploratory Reviewer

- Status: pass.
- Evidence: Full `src/cli` solution tests passed; source search shows no active local `IStage` usage and no analyzer compatibility string for the deleted local pipeline contract.

### QA Reviewer

- Status: pass.
- Evidence: `dotnet test src/cli/IPWeb.AccountingImport.slnx` passed: analyzer 7, functional 54, architecture 5, integration 4, unit 107.
