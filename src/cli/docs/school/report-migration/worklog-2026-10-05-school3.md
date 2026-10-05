# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校3已在udb-school/refactor/school完成114高教與技專平面來源離線migration，root A–E及0.2數值修訂逐gate核准，下一張校4。

## Completed Work

- 契約與Expected鎖定、七stage、20欄YEAR overlay、JSON/SQL兩段SEQ atomic writer
- 保留NoCenter實作、分類decimal、LastRowNum AREA配額、filtered gaps與append
- 原件JSON／雙輪SQL／各rollback retry與root獨立逐欄重算；same-container續跑未reset

## Recent Commits

- `aad907788 feat: 完成校2學分表冊遷移與離線雙輪回滾驗收`
- `112777656 feat: 將校1-2遷移成果移回校務分支`
- `5fda00bd0 feat: 完成校1-1 CLI 遷移與離線雙輪回滾驗收`
- `a0fa3c58b docs: 精簡共用報表遷移標準作業程序`
- `88bc5f58c fix: 同步來源學校查詢規則並移除呈現狀態限制`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`
- `f1ed183ac 資訊查詢清單表格列高調整 (#320)`

## Verification Summary

build成功；.NET1761 passed/1 skipped、Python350 passed。原49.NET與8Python有效RED、增量8.NET assertion RED後fill；Roslyn28types/7bindings/301calls/0errors。2JSON、雙輪176280筆、各rollback/retry，final264421含sentinel／SEQ290872；root獨立openpyxl驗證PASS。

## Retained Issues / Follow-up

- 正式YEAR/RPT_MST_KEY schema衝突未解；identity/reference為離線overlay/synthetic
- numeric General/@限已核精度範圍；其他來源/部署未驗
- 校17歷史DONE仍需本輪新版SOP最後補驗審查

## Governance Delta

依當前精簡SOP；root依本輪自主監控授權審定有限offline差異，非使用者逐條核准。保留0.1契約/Expected與初次JSON失敗，0.2先新增有效RED再fill。

## Evidence Refs

- `src/cli/docs/school/report-migration/graduate-credit-structure/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/graduate-credit-structure/acceptance-2026-10-05.md`

## File Refs

- `src/cli/docs/contracts/school-graduate-credit-structure.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
