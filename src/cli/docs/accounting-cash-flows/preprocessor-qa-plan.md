# 財2-1 Python Preprocessor QA Plan

## Contract Under Test
- Contract: `accounting.cash_flows_statement.preprocessor`
- Script: `src/cli/tools/normalize_accounting_excel.py`
- Acceptance output: single-sheet normalized xlsx, manifest json, validation-report json.

## GWT Scenarios
- Given a source workbook with title rows, two header rows, data rows, blank rows, and `統計說明`, when normalization runs, then the output workbook has exactly one flattened header row plus the original data rows only.
- Given the source workbook before normalization, when normalization completes, then the source SHA-256 before and after processing is identical.
- Given grouped cash-flow headers in 財2-1, when headers are flattened, then detail headers `營運活動淨現金流入(出)`, `投資活動淨現金流入(出)`, `籌資活動淨現金流入(出)`, `匯率變動影響數`, `小計` are used as import headers.
- Given source data values that look like formulas or contain Chinese text, when the normalized workbook is written, then the output stores them as literal text and preserves the data checksum.
- Given a workbook without the required 財2-1 header row, when normalization runs, then it fails with a deterministic non-zero result and no Python traceback.
- Given a workbook missing the requested sheet, when normalization runs, then it fails before producing acceptance artifacts.

## AAA Test Cases
- Arrange a synthetic 財2-1 workbook with two header rows and metadata rows; Act through `main`; Assert success, manifest schema fields, validation checks, one output header row, and preserved source hash.
- Arrange a source matrix with grouped headers; Act `normalize_financial_2_1`; Assert flattened headers and exact data rows.
- Arrange a workbook containing a formula-like cell string; Act normalize and read output; Assert the value remains literal text.
- Arrange a workbook without recognizable headers; Act `main`; Assert non-zero return, structured error, and no traceback.
- Arrange a missing sheet request; Act `main`; Assert non-zero return and no normalized workbook.

## QA Review: Anti-Patterns And Invalid Tests
- Avoid tests that only check file existence; every positive test must assert row shape, checks, and at least one preserved value.
- Avoid duplicating implementation algorithms in tests; fixtures should describe source rows and expected outputs at behavior level.
- Avoid relying on the private real accounting workbook in automated tests; use generated synthetic xlsx fixtures to keep tests deterministic and non-sensitive.
- Avoid validating timestamps exactly; only validate existence and parseability.
- Avoid tests that pass by swallowing exceptions; expected failure tests must assert non-zero result and no traceback.

## Exploratory Review: Script Vulnerabilities And Test Gaps
- Expected validation failures currently risk raw stack traces if exceptions escape; tests must lock deterministic failure behavior.
- Xlsx package metadata must stay OpenXML-readable by the .NET importer; tests must read the generated workbook back through the script reader.
- Metadata sections can leak into acceptance data if stop rules drift; tests must include `統計說明` rows after data.
- Formula-like values must not become executable spreadsheet formulas in output; tests must verify literal preservation.
- Source-derived workbooks must stay out of repo; tests use temporary directories only.

## Adjustments Required Before Green
- Add a narrow error boundary around expected preprocessor validation failures.
- Keep successful stdout machine-readable JSON.
- Keep generated artifacts in caller-provided output directory only.
