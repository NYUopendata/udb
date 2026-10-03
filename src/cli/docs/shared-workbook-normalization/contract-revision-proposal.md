# Accounting Normalization Contract Revision Proposal

Document metadata:
- Version: 2.0.1
- Status: implemented
- Last updated: 2026-10-03
- Changelog:
  - 2.0.1 / 2026-10-03: Add teacher schema dispatch labels to the existing single normalizer; no teacher-specific processing branch or command.
  - 2.0.0 / 2026-04-23: Proposed the breaking revision from v1 single headers to mandatory sourceHeaders plus flattened headers.
  - 1.0.0 / 2026-04-23: Established the initial 財2-1 preprocessor contract baseline.

## Problem
The v1 preprocessor contract uses one `headers` array for both source header detection and output workbook generation. This works for `財2-1` only because the final source header row already resembles the desired flattened header row. It does not close the generic problem:

- Multi-row grouped headers need a source header block to locate data.
- Output headers may need canonical import names such as `學校代碼`, while source headers use `學校統計處代碼`.
- Some source rows omit trailing blank cells in OpenXML; those blanks must be represented consistently in the normalized workbook.
- Some sheets contain support data and must be explicitly out of normalization scope.

## Proposed Contract
Replace the v1 single-purpose `headers` mapping with a single generic mapping structure:

- `id`: stable mapping id.
- `fileNamePattern`: regex that selects source workbook names.
- `sheetName`: exact worksheet name.
- `target`: traceability metadata containing Chinese purpose, legacy form, and table when known.
- `sourceHeaders`: ordered array of source header rows. This is required for every mapping, including single-row headers.
- `headers`: one flattened output header row.
- `stopBefore`: row-leading markers that stop data capture.

## Acceptance Rules
- Matching is only by `fileNamePattern` and `sheetName`.
- Header detection succeeds only when the ordered `sourceHeaders` block is found after header normalization.
- Output workbook contains exactly one header row: `headers`.
- Data rows start immediately after the matched `sourceHeaders` block.
- If a data row has fewer cells than `headers`, missing trailing cells are materialized as empty strings up to the configured width.
- If a data row has more cells than `headers`, the mapping fails with `ColumnCountMismatch` and emits no artifacts for that mapping.
- Source hash and data checksum are verified for every successful mapping.
- Batch result reports every matched mapping as succeeded or failed.

## Rejected Alternatives
- Keep v1 `headers` as both detector and output row: rejected because it cannot model grouped source headers without sheet-specific code.
- Add sheet-name branches inside Python: rejected as a second path and a direct violation of the generic target.
- Infer flattened headers algorithmically from merged rows: rejected because legacy import wording and unlabelled source columns require explicit business decisions.
- Allow both old and new config styles: rejected as residual dual contract. All mappings must use `sourceHeaders`.

## Closed Solution Statement
The preprocessor becomes a config-driven normalizer with one execution path: match mapping, locate `sourceHeaders`, write configured `headers`, copy data rows with trailing blank materialization, validate source/data invariants, and classify failures. The Python code owns mechanics only; business meaning and target traceability live in JSON contract data and docs.

## Teacher additive profile

The existing `normalize_excel.py` dispatches `ipweb.teacher.normalization-config.v1` to a metadata-only teacher profile: batch `ipweb.teacher.normalization-batch-result.v1`, manifest `ipweb.teacher.normalized-sheet.v1`, validation `ipweb.teacher.normalization-validation.v1`. Mapping and transforms remain shared. Existing accounting/student schemas retain their exact labels. Teacher cell-type/physical-blank source equivalence is a separate acceptance check; this profile does not authorize the generic normalizer to change business or stopping semantics.
