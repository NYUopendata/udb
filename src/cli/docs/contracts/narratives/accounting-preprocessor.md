# Contract Narrative: Accounting Excel Normalization Preprocessor

Document metadata:
- Version: 1.0.1
- Status: implemented
- Last updated: 2026-10-03
- Changelog:
  - 1.0.1 / 2026-10-03: Bound teacher metadata profile and four artifact schemas without changing shared normalization mechanics.
  - 1.0.0 / 2026-04-23: Established semantic bindings for the structured accounting preprocessor YAML contract.

## Version 3.0.1

The same `normalize_excel.py` entry selects `TEACHER_PROFILE` exclusively from `ipweb.teacher.normalization-config.v1`. The profile changes artifact schema labels and the default filename prefix only; header detection, row handling, checksums and validation mechanics remain shared. The YAML `profiles.teacher` section binds config, batch result, normalized-sheet manifest and validation-report schemas. Accounting and student profiles keep their existing labels and behavior.

This amendment closes documentation/schema coverage, not a new parser behavior change. Tests validate all four actual teacher JSON products against their schemas and retain accounting/student dispatch regression coverage. Source-specific presentation rules remain mapping-owned and must not be inferred from the domain label.

## Version 3.0.0
`accounting-preprocessor.contract.yaml` is now a machine contract. It stores identifiers, operators, references, artifact types, schema references, and failure codes only. Human-readable interpretation is kept in this narrative.

## Version 2.0.0
The preprocessor moved from a `財2-1`-specific contract to a generic config-driven normalization contract. Every mapping must define `sourceHeaders` for detection and `headers` for the output row.

## Version 1.0.0
The initial contract normalized a single `財2-1` source sheet into one acceptance workbook.

## Context Bindings
- `accounting_source_workbook` represents source Excel workbooks from the accounting office.
- `src/cli/config/accounting-normalization.headers.json` is the mapping source for filename patterns, worksheet names, source header blocks, output headers, stop markers, and target traceability.
- `accounting.cash_flows_statement.import` is one downstream consumer of the normalized workbook artifacts.
- `normalized_acceptance_batch` means one execution classifies all config mappings that match the source file.
- `single_sheet_xlsx_per_successful_mapping` means each successful mapping produces one normalized workbook with one worksheet.

## Command Bindings
- `--source` is the source `.xlsx` path.
- `--config` is the normalization mapping JSON path.
- `--out` is an external artifact directory. Source-derived normalized workbooks must not be committed to the repository.

## Config Bindings
- `fileNamePattern` selects mappings by source filename using regular expression matching.
- `sheetName` selects the worksheet by exact name.
- `sourceHeaders` is the ordered source header block used to locate where data starts.
- `headers` is the single flattened header row written into the normalized workbook.
- `target.titleZh`, `target.legacyForm`, and `target.table` are traceability fields. They document business mapping only and must not create runtime branches.

## Invariant Bindings
- `source_hash_unchanged` verifies the source workbook was not modified.
- `data_row_count_preserved` verifies normalized output has the same number of source data rows detected from the matched range.
- `data_cell_checksum_preserved` verifies source data cell values are preserved after trailing blank materialization.
- `output_openxml_readable` verifies the generated workbook can be read by the OpenXML-based import path.
- `expected_failure_without_traceback` requires expected validation failures to return structured failures without Python traceback output.
- `overflow_blocks_artifacts` means non-empty cells beyond configured header width fail that mapping and prevent partial artifacts.

## Failure Bindings
- `NoMatchingConfig` means no config mapping matched the source filename.
- `SheetNotFound` means a matched mapping references a worksheet missing from the workbook.
- `HeaderRowNotFound` means the ordered `sourceHeaders` block was not found.
- `ColumnCountMismatch` means a source data row contains non-empty cells beyond configured output header width.
- `NoDataRows` means no data rows exist after the matched header block.
- `ValidationFailed` means post-write artifact checks failed.
