# Direct Seed Cash-Flows QA Review Gate

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-29
- Scope: QA gate for `cash-flows import` direct Seed-stage convergence.

## Round 1 - Test Design

### Existing Reviewer

- Status: pass.
- Required proof: Existing cash-flow success and fail-stop functional tests remain unchanged and pass.

### Exploratory Reviewer

- Status: pass.
- Required proof: Architecture test fails while `CashFlowsSeed*Stage` adapter wrappers remain.

### QA Reviewer

- Status: pass.
- Required proof: Unit tests that call public cash-flow stages continue to pass, proving direct Seed interfaces do not remove existing stage-level testability.

## Round 2 - Implementation Gate

### Existing Reviewer

- Status: pass.
- Evidence: Direct conversion does not change normalized workbook interpretation, write plan shape, or persistence port.

### Exploratory Reviewer

- Status: pass.
- Evidence: `Direct_seed_importers_do_not_keep_adapter_stage_wrappers` failed before implementation with the expected wrapper type names.

### QA Reviewer

- Status: pass.
- Evidence: Cash-flow direct Seed stage interfaces preserve public stage behavior methods and route Seed execution through explicit stage interface implementations.

## Round 3 - Closeout Gate

### Existing Reviewer

- Status: pass.
- Evidence: `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter CashFlowsImporterFunctionalTests` passed with 4 tests, and full `src/cli` suite passed with functional 45.

### Exploratory Reviewer

- Status: pass.
- Evidence: `dotnet test src/cli/tests/IPWeb.AccountingImport.ArchitectureTests/IPWeb.AccountingImport.ArchitectureTests.csproj` passed with 7 tests, including the no-wrapper direct Seed guard.

### QA Reviewer

- Status: pass.
- Evidence: `dotnet test src/cli/IPWeb.AccountingImport.slnx` passed with analyzer 8, functional 45, architecture 7, integration 4, and unit 107.
