# Session Worklog

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Summary

共享來源學校查詢3.0完成；本批交付狀態 INCLUDED_IN_THIS_COMMIT。使用者已授權提交，由root執行最終commit，不含push。

## Completed Work

- contract3.0與有效RED後實作；exact-ID、padding、ACTIVE/IS_OLD及各表missing不变。
- 學生／會計／研1／研4 oracle同步來源master規則。
- 只stage本批；已提交HEAD b9dafcb5e上建立獨立快照，不含研2/研3/AcademicExchange dirty。

## Recent Commits

- `b9dafcb5e feat: 完成研5教師研究資助匯入與離線驗收`
- `13776dfb4 feat: 完成研4智慧財產權匯入與離線驗收`
- `682a5b886 docs: 更新研1收尾紀錄與下一張審查交接`
- `e8ceb3f74 feat: 完成研1計畫經費匯入與離線驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`

## Verification Summary

原工作目錄.NET1727/Python360 PASS；獨立staged快照完整build、.NET1681 PASS/0SKIP，Python結果見commit-closeout。fresh Roslyn四類圖無增刪，獨立14356查詢及rollback通過。正式參照與全報表Excel重播未驗證。

## Retained Issues / Follow-up

- 今日正式schema/reference未驗；未重放全部報表Excel。
- 10/2 snapshot149→168只屬歷史觀察。
- root負責最終commit；未授權push。

## Governance Delta

root已審查runtime、3.0 contract、隔離integration及學生/會計oracle，未見阻擋提交finding；migration-batch-closeout記錄legacy刻意差異與提交快照證據。

## Evidence Refs

- `src/cli/docs/shared-source-university-lookup/2026-10-05/acceptance.md`
- `/tmp/source-lookup-staged-build.log`
- `/tmp/source-lookup-staged-dotnet.log`
- `/tmp/source-university-roslyn.json`

## File Refs

- `src/cli/docs/contracts/shared-university-lookup.contract.yaml`
- `src/cli/src/IPWeb.AccountingImport.Cli/Queries/DapperUniversityQueryService.cs`

## Command Refs

- `build execute --target cli-solution`
- `test run --type dotnet --solution src/cli/IPWeb.AccountingImport.slnx`
- `test run --type pytest --project src/cli/tests/python`
- `git diff --cached --check`
