# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校6指定114原件147校完成school worktree遷移與root A–E獨立review；下一張校7由root交新writer，尚未開始。

## Completed Work

- 契約0.1.0/Expected29types鎖定，163.NET/14Python有效RED後七stage
- 逐列YEAR physical狀態與－2／－3／－4動態映射，7decimal/3int固定styles，不重算來源平均
- 重用Public原義query、21欄nullable numeric18,0、atomicSEQ/bulk與獨立原件oracle

## Recent Commits

- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`
- `03cb6c935 feat: 完成校4課程授課人數遷移與四來源離線驗收`
- `28f9e9d14 feat: 完成校3畢業學分結構遷移與隔離雙輪驗收`
- `aad907788 feat: 完成校2學分表冊遷移與離線雙輪回滾驗收`
- `112777656 feat: 將校1-2遷移成果移回校務分支`
- `5fda00bd0 feat: 完成校1-1 CLI 遷移與離線雙輪回滾驗收`
- `a0fa3c58b docs: 精簡共用報表遷移標準作業程序`
- `88bc5f58c fix: 同步來源學校查詢規則並移除呈現狀態限制`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`

## Verification Summary

C#token等價排版後.NET2079pass/1既有skip（5unique TRX）、Python390pass/28subtests；真Roslyn29/7/276/0。JSON147、雙輪147、真CHECK rollback/retry147，root独立openpyxl21欄與10sum及schema/reference全PASS；final442含sentinel／SEQ442，5真query probes PASS。

## Retained Issues / Follow-up

- 僅指定114來源，正式schema/identity/reference未驗；identity離線overlay及synthetic refs
- numeric source僅General Int32整數，text decimal語意另測；duplicate first-match不保證排序
- 校17歷史DONE仍需新版SOP補驗

## Governance Delta

Root核准逐slice A-E與commit；本輪未reset、未正式DB、未push。校5已stop保留，校6等待root核實commit才stop；校7另交writer。

## Evidence Refs

- `src/cli/docs/school/report-migration/stat-university-libeary-avg-fee/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/stat-university-libeary-avg-fee/acceptance-2026-10-05.md`

## File Refs

- `src/cli/docs/contracts/school-stat-university-libeary-avg-fee.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
