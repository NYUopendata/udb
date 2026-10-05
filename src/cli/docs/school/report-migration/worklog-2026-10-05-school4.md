# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校4四個113/2與114/1平面來源完成udb-school/refactor/school離線migration，root逐gate及獨立review核准，下一張校5尚未開始。

## Completed Work

- 契約0.1.1及Expected鎖定、七stage、17欄CP950/identity overlay、單SEQ atomic writer
- 保留accepted-only dedup/current、first-retained period、Int32及unknown passthrough；warning不阻擋
- 四原件JSON、兩輪SQL與各profile真CHECK rollback/retry；root獨立openpyxl重算

## Recent Commits

- `28f9e9d14 feat: 完成校3畢業學分結構遷移與隔離雙輪驗收`
- `aad907788 feat: 完成校2學分表冊遷移與離線雙輪回滾驗收`
- `112777656 feat: 將校1-2遷移成果移回校務分支`
- `5fda00bd0 feat: 完成校1-1 CLI 遷移與離線雙輪回滾驗收`
- `a0fa3c58b docs: 精簡共用報表遷移標準作業程序`
- `88bc5f58c fix: 同步來源學校查詢規則並移除呈現狀態限制`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`

## Verification Summary

有效66.NET/6Python原RED，加4warnings/3exact-query/6oracle增量RED；U202F真SQL RED修正後17query PASS。完整.NET1834passed/1既有skip，Python362passed；排版token相同、73targeted再GREEN、fresh Roslyn29types/7bindings/304calls/0errors。最終4912列含sentinel／SEQ4912；root12批與4rollback獨立PASS。

## Retained Issues / Follow-up

- 正式schema/identity/collation/reference未驗；只四profiles與synthetic refs
- 初RED源檔事後依保留generator重建並與當時12檔SHA一致，當時已有有效build/discovery/TRX證據
- 校17歷史DONE尚須本輪新版SOP補驗審查

## Governance Delta

root依自主監控授權核有限offline差異；未連正式DB、未push。U202F修正保留失敗probe/rawhex/runtime SHA，同庫無reset。

## Evidence Refs

- `src/cli/docs/school/report-migration/moe-lecture-info/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/moe-lecture-info/acceptance-2026-10-05.md`

## File Refs

- `src/cli/docs/contracts/school-moe-lecture-info.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
