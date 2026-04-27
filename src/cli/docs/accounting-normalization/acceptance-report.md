# Accounting Normalization Acceptance Report

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-27
- Changelog:
  - 1.1.0 / 2026-04-27: Updated W4 `114年全部畫面` acceptance after paired-row result-explanation merge; data rows are now 36 with no preserved unlabeled placeholder columns.
  - 1.0.0 / 2026-04-23: Recorded synthetic and real-workbook acceptance results for the generic accounting normalization contract.

## Commands
- `python -m py_compile src/cli/tools/normalize_accounting_excel.py`
- `python -m unittest discover -s src/cli/tests/python -p 'test_*.py' -v`
- `python src/cli/tools/normalize_accounting_excel.py --source <source.xlsx> --config src/cli/config/accounting-normalization.headers.json --out <tmp-artifact-dir>`

## Synthetic Test Result
- Python unit tests: 9 passed.
- Covered behaviors: grouped `sourceHeaders`, output `headers`, trailing blank materialization, overflow failure, no matching config, missing sheet, missing header, literal formula-like values, partial batch classification.

## Real Workbook Acceptance

| Source Excel | Exit | Succeeded | Failed | Succeeded mappings |
| --- | ---: | ---: | ---: | --- |
| `(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx` | 0 | 3 | 0 | `財2-1` 102 rows; `財2-2` 102 rows; `財2-3` 102 rows |
| `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx` | 0 | 4 | 0 | `財1-4` 46 rows; `財1-5` 46 rows; `財1-6-113年度查核(已更新至115年3月) ` 8 rows; `財1-6-114年度查核(已更新至115年3月) ` 8 rows |
| `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx` | 0 | 5 | 0 | `財2-4(0130已提供)` 104 rows; `財2-6` 102 rows; `財2-7` 102 rows; `財2-8` 102 rows; `財2-10` 102 rows |
| `財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx` | 0 | 2 | 0 | `114年全部畫面` 36 rows; `尚需追蹤名單1` 44 rows |

## Result
- Total configured mappings: 14.
- Total succeeded: 14.
- Total failed: 0.
- Support sheets intentionally not normalized: `學校清單`, `尚需追蹤名單`.
