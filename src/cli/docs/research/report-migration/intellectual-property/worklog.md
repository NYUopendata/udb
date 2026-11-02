# Session Worklog

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Summary

研4 contract 1.1.0 的兩份真實來源已完成七階段CLI及離線验收；仍採既有 kernal definition/executor，警告不阻斷。未commit/push，不宣告正式環境或18份歷史來源全覆蓋。

## Completed Work

- 保留1.0.0 Expected與contract；使用者核准numeric-only legacy取值，1.1.0於修正前建立Expected。業務與持久化皆decimal。
- 骨架RED、numeric追加RED、38項研4測試GREEN；Roslyn complete 28型別/7bindings/334calls/0errors。失敗的不完整掃描保留且不作PASS證據。
- 兩份原Excel500列、8000格raw逐格核對，F14/F284 numeric尾差可追溯；原檔hash不變。
- 隔離14349 DB schema16欄、identity101/3、collation950、90模擬學校通過。高教2772及技專1628各兩輪不reset，16欄逐筆/合計/既有列/JSON無寫入通過。
- 真CHECK失敗rollback恢復報表與SEQ_RPT，retry通過；最終11573列含sentinel、SEQ_RPT11572。migration清單已更新，其他dirty變更保留。

## Recent Commits

- `682a5b886 docs: 更新研1收尾紀錄與下一張審查交接`
- `e8ceb3f74 feat: 完成研1計畫經費匯入與離線驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`
- `ab022d227 feat: 新增校務評鑑 CLI 匯入 (#312)`
- `e9326f370 [codex] 初始化治理 scaffold (#310)`

## Verification Summary

完整.NET 1681 PASS/1 formal-reference SKIP/0 FAIL；Python338 PASS。研4獨立38 tests、oracle18 tests均含在上述結果。CLI與測試可建置。正式DB零連線；歷史既有nullable/xUnit warnings未宣稱消除。

## Retained Issues / Follow-up

- 正式identity/collation及學校參照NOT_VERIFIED；本輪使用者核准離線fixture。
- 缺代表單位/無標題/索引合併workbook等其他歷史profile仍deferred，不把2份驗收當18份全通過。
- 研2四校名稱與105–111教師分母問題仍保留；本批未處理。
- 尚未commit/push，須使用者另行指示；未開始下一張表冊。

## Governance Delta

使用者要求worklog/handoff，bundle handoff_needed明示true，其餘git facts未修改。透過coding同一validated bundle與worklog receipt產生slice文件，root文件只新增最新入口，不覆蓋研2紀錄。

## Evidence Refs

- `src/cli/docs/research/report-migration/intellectual-property/acceptance.md`
- `src/cli/docs/research/report-migration/intellectual-property/evidence-index.json`
- `src/cli/.local/research4-replay-20261004/receipt.json`
- `src/cli/docs/research/report-migration/intellectual-property/observed-graph-1.1.0-complete.json`

## File Refs

- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`
- `src/cli/docs/research/report-migration/intellectual-property/contract-1.1.0.yaml`

## Command Refs

- `test run --type dotnet --solution src/cli/IPWeb.AccountingImport.slnx`
- `test run --type pytest --project src/cli/tests/python`
- `research_intellectual_property_acceptance.py verify-replay (完整實際命令見acceptance.md)`
