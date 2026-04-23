# CLI Contracts Changelog

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.3.0 / 2026-04-23: Added local accounting import MSSQL test database bootstrap contract.
  - 1.2.0 / 2026-04-23: Converted contract YAML to machine-only structure and moved human-readable semantics into narrative bindings.
  - 1.1.0 / 2026-04-23: Added related contract governance documents to the tracked version set.
  - 1.0.0 / 2026-04-23: Established the CLI contracts changelog.

This changelog tracks contract document versions under `src/cli/docs/contracts`.
Contract YAML changelog entries are structured as version, date, category,
change set, and binding reference. Human-readable details live here and in the
narrative binding documents.

## accounting.test_db.bootstrap

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Added a Docker Compose based SQL Server 2022 local test database contract for CLI accounting import integration.
- Captured QueryService support tables, generated UniversityInfo seed policy, accounting report table empty-state rule, init order, and verification checks.
- Bound the machine-readable YAML to `narratives/accounting-test-db.md`.

## accounting.cash_flows_statement.import

### 2.0.0 - 2026-04-23

Change type: major, breaking contract document format.

- Converted the YAML from human-readable sentences to a machine-oriented structure using ids, enum values, refs, command option objects, operators, and artifact schema references.
- Moved semantic explanations for context, preprocessing, rules, and quality gates into `narratives/accounting-cash-flows.md`.
- Added `bindings` so tooling can locate the Markdown explanation without treating natural language as contract data.

### 1.1.0 - 2026-04-23

Change type: minor, backward compatible.

- Added the explicit CLI command contract for `cash-flows import`.
- Added the optional university lookup mode, configured database source, and deterministic lookup failure classes.
- Clarified preprocessing outputs, configured header invariant, and column-count failure behavior.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Established the initial dry-run write-plan contract for `ACCOUNTING_CASH_FLOWS_STATEMENT` import.
- Captured required and optional headers, core business rules, write-plan fixed values, and quality gates.

## accounting.excel_normalization.preprocessor

### 3.0.0 - 2026-04-23

Change type: major, breaking contract document format.

- Converted the YAML from human-readable rule sentences to a machine-oriented structure using ids, enum values, refs, command option objects, selectors, operators, and schema references.
- Moved semantic explanations for context, command options, config selectors, invariants, and failure codes into `narratives/accounting-preprocessor.md`.
- Added `bindings` so tooling can locate the Markdown explanation without treating natural language as contract data.

### 2.0.0 - 2026-04-23

Change type: major, breaking contract revision.

- Replaced the v1 sheet-specific contract with a generic config-driven batch normalization contract.
- Made `sourceHeaders` mandatory for detection and `headers` mandatory for the flattened output row.
- Added batch result, manifest, validation report, schema references, matching rules, and expected failure classes.
- Rejected dual v1 and v2 config support so every mapping follows one contract path.
- Bumped normalized sheet manifest instances to `ipweb.accounting.normalized-sheet.v2` because `configId` became required traceability.
- Brought the normalization schema artifacts into the versioned contract set:
  `accounting-normalization-config.schema.json`,
  `accounting-normalization-batch-result.schema.json`,
  `accounting-normalized-sheet-manifest.schema.json`, and
  `accounting-normalization-validation-report.schema.json`.

### 1.0.0 - 2026-04-23

Change type: initial contract baseline.

- Established the initial `財2-1` normalized acceptance workbook contract.
- Captured source immutability, single-sheet normalized workbook shape, header detection, stop rules, and validation gates.

## Related Contract Governance Documents

- `../accounting-cash-flows/prd.md` - 1.1.0, implemented, 2026-04-23.
- `../accounting-cash-flows/test-plan.md` - 1.1.0, implemented, 2026-04-23.
- `../accounting-cash-flows/preprocessor-qa-plan.md` - 2.0.0, implemented, 2026-04-23.
- `../accounting-cash-flows/implementation-review.md` - 1.1.0, implemented, 2026-04-23.
- `narratives/accounting-cash-flows.md` - 2.0.0, implemented, 2026-04-23.
- `narratives/accounting-preprocessor.md` - 1.0.0, implemented, 2026-04-23.
- `narratives/accounting-test-db.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/reverse-analysis.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/contract-revision-proposal.md` - 2.0.0, implemented, 2026-04-23.
- `../accounting-normalization/review-rounds.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/qa-plan.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/acceptance-report.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/worklog.md` - 1.0.0, implemented, 2026-04-23.
- `../accounting-normalization/handoff.md` - 1.0.0, implemented, 2026-04-23.
