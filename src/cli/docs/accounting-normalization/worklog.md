# Accounting Normalization Worklog

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-27
- Changelog:
  - 1.1.0 / 2026-04-27: Recorded the W4 `財2-9/114年全部畫面` paired-row normalization correction and private CPA audit importer source-profile progress.
  - 1.0.0 / 2026-04-23: Logged the implemented generic normalization scope, acceptance evidence, and git-state notes.

## Session
- Date: 2026-04-23
- Branch: `feature/accounting-cash-flows-cli-prototype`
- Scope: Python Excel normalization preprocessor contract 泛化，涵蓋 `/home/cys/計畫工作/115/會計處` 的四個 source Excel。
- Status: implemented and verified, not committed.

## User Intent
- 核心目標是泛化，不只驗收 `財2-1`。
- Contract 變更必須走既定流程：reverse analysis -> proposal -> PO/system architecture/QA review -> QA GWT/AAA -> red first -> implementation -> actual acceptance.
- 本機只建置與測試 .NET 10 `src/cli`，不處理 net4.8。

## Work Completed
- Reverse analysis 四個 Excel 與 `ImportExcel/OpenData/Financial/Frm*.cs` 對應。
- 新增 governance artifacts:
  - `src/cli/docs/accounting-normalization/reverse-analysis.md`
  - `src/cli/docs/accounting-normalization/contract-revision-proposal.md`
  - `src/cli/docs/accounting-normalization/review-rounds.md`
  - `src/cli/docs/accounting-normalization/qa-plan.md`
  - `src/cli/docs/accounting-normalization/acceptance-report.md`
- Contract revision:
  - `sourceHeaders` 必填，用於定位來源標題區塊。
  - `headers` 必填，用於輸出唯一扁平化標題列。
  - 不保留 v1/v2 雙格式，不用 sheet name 分支。
  - `target` metadata 只做 traceability，不參與 runtime branching。
- Python preprocessor:
  - 支援多列 grouped headers。
  - 支援 trailing blank materialization。
  - non-empty overflow beyond configured headers width -> `ColumnCountMismatch`，該 mapping 不產 artifacts。
  - 保留 batch succeeded/failed classification。
- Config/schema:
  - 新增 `src/cli/config/accounting-normalization.headers.json`，目前 14 個 configured mappings。
  - W4 `114年全部畫面` 現在輸出 11 欄、36 筆資料列；不再保留 `保留欄1/2/3`，並移除底部合計與統計說明列。
  - W4 `114年全部畫面` 明確宣告 `materializeMergedCells` 與 `mergePairedResultExplanationRows`，第二列結果說明併回第一列後提供 importer 使用。
  - 新增/更新 config、batch result、manifest schemas。
- Tests:
  - Python tests 改為 `sourceHeaders + headers` contract。
  - red-first 已確認舊 runtime 失敗，再實作到 green。

## Real Workbook Acceptance
- `(1階)(會計私立-嘉芸)財2-1至財2-3.xlsx`: 3 succeeded, 0 failed.
- `(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx`: 4 succeeded, 0 failed.
- `(2階)(會計私立)財2-4、財2-6至財2-10_-_備查後資料0419.xlsx`: 5 succeeded, 0 failed.
- `財2-9  114年委託會計師查核第1版公告(截至115.3.31改善情形).xlsx`: 2 succeeded, 0 failed (`114年全部畫面` 36 rows; `尚需追蹤名單1` 44 rows).
- Total configured mappings: 14.
- Total succeeded: 14.
- Total failed: 0.
- Support sheets intentionally excluded: `學校清單`, `尚需追蹤名單`.

## Verification
- `python -m py_compile src/cli/tools/normalize_accounting_excel.py`
- `python -m unittest discover -s src/cli/tests/python -p 'test_*.py' -v`: 9 passed.
- JSON config/schema checks via `python -m json.tool`: passed.
- `dotnet build src/cli/IPWeb.AccountingImport.slnx`: passed, 0 warnings, 0 errors.
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build`: 21 passed.
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter FinancialSituation`: passed, 16 matched tests (9 unit, 7 functional).
- `dotnet run --no-build --project src/cli/src/IPWeb.AccountingImport.Cli -- financial-situation import --file <W4 normalized 114年全部畫面> --sheet 114年全部畫面 --target json --output <tmp.json>`: source read/validation succeeded for 36 rows, then stopped at `UniversityLookupUnavailable` because local SQL Server was not reachable.

## Git State Notes
- No commit created yet.
- Pre-existing untracked file not touched: `IP_Web.Domain.UnitTests/IP_Web.Domain.UnitTests.csproj.lscache`.
- Generated source-derived workbooks were written under `/tmp/...` only and are not intended for commit.
