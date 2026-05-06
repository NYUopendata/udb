# Accounting Excel Normalization Preprocessor QA Plan

Document metadata:
- Version: 2.0.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 2.0.0 / 2026-04-23: Revised the QA plan from 財2-1-specific preprocessing to the generic sourceHeaders plus headers normalization contract.
  - 1.0.0 / 2026-04-23: Established the initial 財2-1 preprocessor QA plan.

## Contract Under Test
- Contract: `accounting.excel_normalization.preprocessor`
- Script: `src/cli/tools/normalize_accounting_excel.py`
- Config: `src/cli/config/accounting-normalization.headers.json`
- Acceptance output: batch result json, single-sheet normalized xlsx, manifest json, validation-report json.

## GWT Scenarios
- Given a source workbook filename and sheet that match a config mapping, when normalization runs, then `sourceHeaders` locates the source header block and the output workbook has exactly one configured `headers` row plus the original data rows only.
- Given a source workbook with additional unconfigured sheets, when normalization runs, then unconfigured sheets are ignored and no artifacts are created for them.
- Given the source workbook before normalization, when normalization completes, then the source SHA-256 before and after processing is identical.
- Given source data values that look like formulas or contain Chinese text, when the normalized workbook is written, then the output stores them as literal text and preserves the data checksum.
- Given a matched sheet data row that omits only trailing blank cells, when normalization runs, then trailing blanks are materialized up to configured `headers` width.
- Given a matched sheet data row with non-empty overflow beyond configured `headers` width, when normalization runs, then that mapping is failed with `ColumnCountMismatch` and no artifacts are produced for it.
- Given multiple matched mappings where one succeeds and one fails, when normalization runs, then the batch result classifies each mapping independently.
- Given a source workbook filename that matches no config mapping, when normalization runs, then it returns a failed batch result with `NoMatchingConfig`.
- Given a matched sheet without the configured header row, when normalization runs, then it returns `HeaderRowNotFound` without Python traceback or artifacts.
- Given a matched config mapping whose sheet is missing, when normalization runs, then it returns `SheetNotFound` without Python traceback.

## AAA Test Cases
- Arrange a synthetic workbook with grouped source headers and matching config; Act through `main`; Assert success, batch result schema, manifest `configId`, source header rows, validation checks, one output header row, preserved source hash, and preserved sample data value.
- Arrange a workbook with one configured sheet and one unconfigured sheet; Act through `main`; Assert only one normalized workbook exists and the batch has no failed items.
- Arrange a matched sheet with omitted trailing blank cells; Act through `main`; Assert success and checksum includes the materialized empty trailing cell.
- Arrange a matched sheet with a non-empty overflow data cell; Act through `main`; Assert return code 3, `ColumnCountMismatch`, empty succeeded list, and no workbook/manifest/report artifacts.
- Arrange two matched mappings where one sheet has a non-empty overflow cell; Act through `main`; Assert the successful mapping has artifacts and the failed mapping is classified.
- Arrange a workbook whose filename matches no config; Act through `main`; Assert return code 2 and `NoMatchingConfig`.
- Arrange a matched sheet without the configured header; Act through `main`; Assert return code 3, `HeaderRowNotFound`, no traceback, and no artifacts.
- Arrange a workbook containing a formula-like cell string; Act normalize and read output; Assert the value remains literal text.
- Arrange a missing requested sheet; Act through `main`; Assert return code 3, `SheetNotFound`, no traceback, and no normalized workbook.

## Role Reviews
- PO review: 通過。Config-driven contract 將驗收焦點放在「來源檔名、sheet、來源標題區塊、輸出標題列」的業務對應，不再把財2-1邏輯寫死在腳本。
- System architecture review: 通過。前處理只有單一路徑，所有 mapping 都必須宣告 `sourceHeaders`，避免旁支流程、舊硬編碼 fallback 與局部修補。
- QA review: 通過。測試覆蓋 grouped headers、成功、局部成功、trailing blank materialization、欄位 overflow 失敗、無 matching config、missing sheet、literal preservation 與 artifact absence。

## QA Review: Anti-Patterns And Invalid Tests
- 避免只檢查檔案存在；正向測試必須驗證 row shape、checks、batch/manifest contract 與至少一個 preserved value。
- 避免在測試中複製標題偵測演算法；fixtures 只描述來源資料、config 與期望輸出。
- 避免依賴私有實際 source workbook；自動測試使用 synthetic xlsx fixture，實際檔案只做本機驗收。
- 避免精準驗證 timestamp；只驗證欄位存在與 contract shape。
- 避免吞例外造成假綠；預期失敗必須 assert non-zero result、structured failure code 與 no traceback。

## Exploratory Review: Script Vulnerabilities And Test Gaps
- Config regex 若沒有 matching，必須是 structured failure，不可退回硬編碼財2-1。
- 非空 overflow 是資料驗收邊界；該 mapping 必須跳過且不得留下半成品 artifacts。
- trailing blank materialization 只補來源列尾端空值，不得截斷或改寫任何非空來源資料。
- 多 sheet/mapping batch 可能出現部分成功；batch result 必須讓驗收端能清楚區分 succeeded/failed。
- Xlsx package metadata 必須保持 OpenXML-readable；測試需讀回 generated workbook。
- Formula-like values 不得轉為可執行公式；測試需驗證 literal preservation。

## Adjustments To Green
- 已改為 `--source --config --out` contract。
- 已移除財2-1專用 normalization fallback，config 的 `sourceHeaders` 是唯一 source header mapping。
- 已補上 batch result、config schema、manifest `configId`、grouped headers、trailing blank materialization 與 failure classification 測試。
