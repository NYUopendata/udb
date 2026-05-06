# Implementation Review

Document metadata:
- Version: 1.2.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.2.0 / 2026-04-23: Added legacy equivalence correction review for SysSequence, lookup, YEAR_TYPE, and DATA_SOURCE.
  - 1.1.0 / 2026-04-23: Added reviews for the generic preprocessor contract, sourceHeaders contract, shared domain extraction, and optional lookup flow.
  - 1.0.0 / 2026-04-23: Established the initial cash-flow implementation review record.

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
- 通過：GWT scenarios 覆蓋 config-driven matching、source hash unchanged、單列 configured header、metadata stop rule、header row missing、column count mismatch、partial batch success、missing sheet、no matching config。
- 通過：AAA tests 使用 synthetic workbook，不依賴敏感實際 source workbook。
- 通過：QA anti-pattern review 排除只檢查檔案存在、複製實作邏輯、精準 timestamp、吞 exception 的無效測試。
- 通過：探索測試補上 formula-like literal preservation、metadata leakage、OpenXML readability、deterministic failure、failure artifact absence。

## Review 4: Generic Preprocessor Contract
- PO review：通過。來源檔名、sheet、標題列的業務對應改由 JSON config 控制，財2-1 只是目前 mapping，不是腳本分支。
- System architecture review：通過。前處理保持單一路徑，禁止舊硬編碼 fallback、旁支流程與局部修補；欄位數不合直接分類失敗且不產 artifacts。
- QA review：通過。新增 batch result contract 與獨立 succeeded/failed 清單，測試覆蓋成功、header drift、欄位數不合、局部成功與無 matching config。

## Review 5: SourceHeaders Generic Contract
- PO review：通過。四個會計處 Excel 的匯入 sheet 已以 `sourceHeaders + headers` 對應到 legacy form 與中文用途，support sheets 明確排除。
- System architecture review：通過。所有 mapping 都必須宣告 `sourceHeaders`，runtime 不保留 v1/v2 雙格式相容，也不以 sheet name 分支。
- QA review：通過。red-first 已證明舊 runtime 失敗；新增測試覆蓋 grouped headers、trailing blank materialization、overflow failure 與 partial batch classification。

## Review 6: Shared Domain And Optional Lookup
- 通過：新增 `IP.Report.Domain` 承接 cash-flow 基礎共用 value object，domain 不依賴 QueryService、Dapper 或 DB。
- superseded：CLI `Queries` 仍以 Dapper read-only DTO 讀取 university lookup，但 SQL predicate 必須等價於 legacy `Public.GetUniversityKey`。
- superseded：缺 `ConnectionStrings:Opendata` 時回 deterministic issue；查無學校時回 empty key，等價於 legacy。

## Review 7: Legacy Equivalence Correction
- 通過：`CASH_FLOWS_KEY` 經 `ISysSequenceService` 取得，格式為 12 碼 uppercase hex。
- 通過：`YEAR_TYPE` 僅依 legacy file name 判斷，未命中回 `N/A`。
- 通過：`DATA_SOURCE` 僅依 legacy source tokens 判斷，未命中回 `N/A`。

## Verification
- `dotnet build src/cli/IPWeb.AccountingImport.slnx`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build`
- `python -m py_compile src/cli/tools/normalize_accounting_excel.py`
- `python -m unittest discover -s src/cli/tests/python -p 'test_*.py' -v`
- 實際四個會計處 source workbook 前處理：14 個 configured mappings 成功、0 failed，source hash unchanged，data checksum preserved。
- 實際 normalized workbook CLI dry-run：102 筆 write plan，7 個 stage trace 完整。
