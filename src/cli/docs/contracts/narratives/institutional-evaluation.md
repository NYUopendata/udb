# Institutional Evaluation CLI Import

## Context bindings

This slice migrates the legacy institutional-evaluation Excel import into the CLI without changing the persisted business grain. The supported batch is the higher-education third-cycle recognition result for 112 through 114.

## Source bindings

The source is a first-row-header workbook. Each source row carries one category/value pair. A complete school contributes exactly two rows: recognition result and remark. School code is an identifier, not a number, and must preserve leading zeroes.

## Pipeline bindings

The pipeline reads the normalized workbook, validates the required header and row invariants, normalizes each university code to exactly four characters, resolves the university identity through `UniversityQueryService`, shapes one target row for each source row, prepares a write plan, commits through the selected provider, and projects a structured outcome. A validation failure prevents all later write stages.

## Persistence bindings

The target is the institutional-evaluation raw table. The write plan allocates one report sequence key per prepared row and preserves source row order. For MSSQL, the physical `RPT_SEQ` begins at the locked current table maximum plus one, preventing collisions with existing report rows; JSON keeps its deterministic zero-based plan sequence. The importer records the high-education source and creates inactive records for the established publication workflow. JSON is a no-side-effect provider; MSSQL uses one transaction for sequence allocation and bulk insert.

## Acceptance bindings

Acceptance uses the 20-row source workbook directly. It proves ordered source-to-target equivalence, the ten university identities, two category rows per university, the nine/single recognition-result split, audit defaults, inactive status, and sequence continuity.
