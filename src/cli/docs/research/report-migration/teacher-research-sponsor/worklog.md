# Session Worklog

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Summary

研5contract 1.1七階段CLI與兩份113第三次真Excel離線SQL驗收完成；未commit/push。

## Completed Work

- 鎖定D01來源学校exact normalized-ID active/non-old查詢，缺校/歧義零寫入，保留1.0歷史並修訂1.1與RED。
- 來源manifest/hash驗證、Int32無效0警告/負額保留、九資助展開、DB identity及同交易業務配號完成。
- 真Dapper缺校/歧義/同碼old排除及1195非CURRENT匯入邊界通過；原始Excel與參照前後不變。

## Recent Commits

- `13776dfb4 feat: 完成研4智慧財產權匯入與離線驗收`
- `682a5b886 docs: 更新研1收尾紀錄與下一張審查交接`
- `e8ceb3f74 feat: 完成研1計畫經費匯入與離線驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`
- `ab022d227 feat: 新增校務評鑑 CLI 匯入 (#312)`

## Verification Summary

.NET1726通過、1正式參照跳過；本表45通過；Python357通過/28 subtests。Observed28types/7bindings/337calls/0semantic/0diff。兩來源每輪140733與20646筆，20欄/合計雙輪吻合、CHECK失敗rollback與retry通過，最終463492列/SEQ463491。

## Retained Issues / Follow-up

- 正式identity/collation與今日正式學校參照未驗證；125所UT-key為模擬。
- 仅113兩份第三次profile完成，18份raw歷史及每師平均呈現/發布不在本次驗收範圍。
- 研2/研3/AcademicExchange既有dirty保留；未stage/hooks/commit/push。

## Governance Delta

使用者要求更新handoff，故僅人工handoff_needed gate設true；git facts不變。coding共用lineage生成本slice worklog/handoff，根目錄僅增加入口保留歷史。

## Evidence Refs

- `src/cli/docs/research/report-migration/teacher-research-sponsor/acceptance.md`
- `src/cli/.local/research5-replay-20261005/receipt.json`
- `/tmp/research5-full-dotnet-green.log`
- `/tmp/research5-final-python-green.log`

## File Refs

- `src/cli/docs/research/report-migration/teacher-research-sponsor/contract-1.1.0.yaml`
- `src/cli/docs/research/report-migration/teacher-research-sponsor/observed-graph-1.1.0.json`
- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`

## Command Refs

- `research_teacher_research_sponsor_acceptance.py render-bundle / verify-replay`
- `core/operations/import-acceptance-db/run.py`
- `normalize_excel.py --source --config --out`
