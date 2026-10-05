# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校2已在udb-school/refactor/school完成113高教與技專平面來源離線migration，root A-E逐gate審查通過，下一張校3。

## Completed Work

- 校2契約與Expected鎖定、七stage/DTO/18欄DataModel/JSON和SQL writer
- 保留物理缺格與空白、decimal、學制last-wins、缺school強制ISCED與append
- 原件只讀、隔離container guard、雙輪/回滾/重試與證據封存

## Recent Commits

- `112777656 feat: 將校1-2遷移成果移回校務分支`
- `5fda00bd0 feat: 完成校1-1 CLI 遷移與離線雙輪回滾驗收`
- `a0fa3c58b docs: 精簡共用報表遷移標準作業程序`
- `88bc5f58c fix: 同步來源學校查詢規則並移除呈現狀態限制`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`
- `f37e256de feat: 完成技專校務評鑑第二週期匯入與正式切換治理 (#316)`

## Verification Summary

build成功；.NET 1704 passed/1 skipped；Python342 passed。32.NET與2Python有效RED，12.NET guard及normalizer為regression。Roslyn 27types/7stages/283calls/0errors。2JSON、雙輪37114業務列、兩來源各rollback/retry，最終55672列含sentinel；root獨立openpyxl逐欄重算PASS。

## Retained Issues / Follow-up

- 正式schema/identity/reference未驗；其他年度/來源/發布不在範圍
- 校17歷史完成仍未本輪新版SOP重驗

## Governance Delta

SOP依使用者指定路徑；root以本輪自主監控授權審定有限offline差異，非使用者逐條核准。正式schema/identity/reference與部署未驗。

## Evidence Refs

- `src/cli/docs/school/report-migration/compulsory-course-credits/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/compulsory-course-credits/acceptance-2026-10-05.md`

## File Refs

- `src/cli/docs/contracts/school-compulsory-course-credits.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
