# Implementation Review

## Review 1: Legacy Equivalence
- 通過：保留 legacy 的年度、學校代碼補零、金額格式、`YEAR_TYPE`、`DATA_SOURCE`、固定寫入欄位語意。
- 調整：不保留 WinForms、空 catch、SQL string、sequence 與正式 DB 寫入；v1 改為 dry-run write plan。
- 證據：functional tests 覆蓋 115 normalized header 與 legacy single-row header。

## Review 2: Architecture And Analyzer Boundary
- 通過：pipeline 固定為 ReadSource、Validate、ApplyBusinessRules、ShapeTarget、PrepareWrite、Commit、ProjectResult。
- 通過：Contracts 專案宣告 immutable data contracts；Analyzer 專案檢查 DataContract、Stage shape、pure stage dependency、direct Execute call。
- 調整：Roslyn 套件鎖定為 SDK 可載入的 5.0.0，避免 analyzer build 時版本漂移。

## Review 3: Security And Data Integrity
- 通過：prototype 不連 DB、不拼 SQL、不寫 source workbook。
- 通過：Python 前處理產出 source hash、data checksum、manifest、validation report。
- 調整：CLI 對損壞 xlsx 回傳 deterministic `UnexpectedImportError`，避免未處理例外外洩。
- 調整：Python 前處理對預期 workbook/header validation error 回傳 deterministic non-zero error，避免 traceback 外洩。

## Preprocessor QA Review
- 通過：GWT scenarios 覆蓋正常拆檔、source hash unchanged、扁平標題、metadata stop rule、missing sheet、missing header failure。
- 通過：AAA tests 使用 synthetic workbook，不依賴敏感實際 source workbook。
- 通過：QA anti-pattern review 排除只檢查檔案存在、複製實作邏輯、精準 timestamp、吞 exception 的無效測試。
- 通過：探索測試補上 formula-like literal preservation、metadata leakage、OpenXML readability、deterministic failure。

## Verification
- `dotnet build src/cli/IPWeb.AccountingImport.slnx`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build`
- `python -m py_compile src/cli/tools/normalize_accounting_excel.py`
- `python -m unittest discover -s src/cli/tests/python -p 'test_*.py' -v`
- 實際財2-1 source workbook 前處理：102 筆資料列，source hash unchanged，data checksum preserved。
- 實際 normalized workbook CLI dry-run：102 筆 write plan，7 個 stage trace 完整。
