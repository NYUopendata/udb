# Accounting Normalization QA Plan

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.0.0 / 2026-04-23: Established QA scenarios and anti-pattern checks for the generic normalization contract.

## GWT Scenarios
- Given a single-row source header mapping, when normalization runs, then `sourceHeaders` locates the row and `headers` becomes the only output header row.
- Given a multi-row grouped source header mapping, when normalization runs, then the entire ordered `sourceHeaders` block is skipped and data begins after the block.
- Given a source data row with missing trailing blank cells, when normalization runs, then trailing blanks are materialized up to the configured header width and data checksum is computed against the normalized data rows.
- Given a source data row with non-empty cells beyond configured header width, when normalization runs, then the mapping fails with `ColumnCountMismatch` and no artifacts are created for that mapping.
- Given support sheets in a matched workbook, when normalization runs, then only configured mappings are evaluated.
- Given all four accounting source workbooks, when the preprocessor runs with the shared config, then every configured mapping is classified and the acceptance report lists succeeded/failed counts.

## AAA Test Cases
- Arrange a synthetic workbook with one source header row and separate output headers; Act through `main`; Assert output header equals configured `headers` and manifest includes source header rows.
- Arrange a synthetic workbook with two source header rows; Act through `main`; Assert output has one header row and data starts after the second source header row.
- Arrange a synthetic workbook whose last data column is blank and omitted by OpenXML; Act through `main`; Assert output pads the missing trailing blank cell.
- Arrange a synthetic workbook with a non-empty overflow cell beyond configured `headers`; Act through `main`; Assert `ColumnCountMismatch`, empty succeeded list, and no artifacts.
- Arrange a workbook with one configured sheet and one support sheet; Act through `main`; Assert only the configured sheet creates artifacts.
- Arrange the four real accounting source workbooks; Act with shared config; Assert command exit code, succeeded count, failed count, source hash unchanged, and generated artifact readability.

## QA Anti-Pattern Review
- Avoid tests that prove only the current `財2-1` case.
- Avoid keeping v1 config style in tests; this would hide a dual contract.
- Avoid algorithm duplication in tests; expected headers are declared fixtures.
- Avoid accepting non-empty overflow cells by truncation.
- Avoid relying on source-derived artifacts inside the repo.

## Exploratory Testing Focus
- Multi-row merged headers with repeated group labels.
- OpenXML rows that omit trailing blank cells.
- Sheets with non-import support data.
- Unlabelled source columns such as `財2-9/114年全部畫面`.
- Partial batch success and deterministic failure reporting.
