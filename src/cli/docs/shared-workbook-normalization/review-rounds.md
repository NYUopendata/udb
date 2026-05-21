# Accounting Normalization Contract Reviews

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.0.0 / 2026-04-23: Recorded PO, system architecture, and QA review outcomes for the generic normalization contract.

## Round 1

### PO Review
- Status: passed.
- Finding: The proposed contract solves the business need because all accounting sheets can be represented by source workbook, sheet, source header block, and output header row.
- Required adjustment: Support sheets must be explicitly documented as out of normalization scope so they are not mistaken for missing coverage.

### System Architecture Review
- Status: passed with constraint.
- Finding: Requiring `sourceHeaders` for every mapping keeps one path and avoids previous hard-coded fallback.
- Required adjustment: Do not support v1/v2 config compatibility in runtime. Existing mapping files and tests must migrate to the new shape.
- Required adjustment: Target metadata is traceability only and must not branch runtime behavior.

### QA Review
- Status: passed with test additions.
- Finding: Existing tests cover batch classification but not multi-row `sourceHeaders`, trailing blank materialization, or all-source Excel acceptance.
- Required adjustment: Add red-first tests for grouped headers, shorter trailing rows, overflow failure, and actual four-file batch acceptance.

## Round 2
- Not required. Round 1 passed after accepting the listed adjustments.

## Round 3
- Not required.
