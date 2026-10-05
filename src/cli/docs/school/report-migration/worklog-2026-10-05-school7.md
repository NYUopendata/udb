# Session Worklog

**Repository:** `/home/cys/core/projects/udb-school`
**Branch:** `refactor/school`

## Summary

校7指定114原件217×6完成school worktree遷移與root A–E獨立review；下一張校8待root派發。

## Completed Work

- 契約0.1.0/Expected30types鎖定，74.NET/6Python初RED及18oracle增量RED後實作
- 六項physical順序與county Unicode Nd/noTrim，Int32四styles與decimal10,2範圍guard
- 重用兩query、14欄nullable decimal10,2、atomicSEQ/bulk與獨立原件oracle

## Recent Commits

- `48c26c13b feat: 完成校6圖書館平均經費遷移與隔離驗收`
- `c84689327 feat: 完成校5圖書館統計遷移與隔離雙輪驗收`
- `03cb6c935 feat: 完成校4課程授課人數遷移與四來源離線驗收`
- `28f9e9d14 feat: 完成校3畢業學分結構遷移與隔離雙輪驗收`
- `aad907788 feat: 完成校2學分表冊遷移與離線雙輪回滾驗收`
- `112777656 feat: 將校1-2遷移成果移回校務分支`
- `5fda00bd0 feat: 完成校1-1 CLI 遷移與離線雙輪回滾驗收`
- `a0fa3c58b docs: 精簡共用報表遷移標準作業程序`
- `88bc5f58c fix: 同步來源學校查詢規則並移除呈現狀態限制`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`

## Verification Summary

C#token等價排版後.NET2153pass/1既有skip（5unique TRX）、Python full初413pass/1layoutfail，更新白名單後layout4pass，414cases覆蓋；真Roslyn30/7/288/0。JSON1302、雙輪1302、真CHECKrollback/retry1302；root独立openpyxl14欄/六sum、schema/reference/sentinel全PASS，final3907/SEQ3907，10真query probes PASS。

## Retained Issues / Follow-up

- 僅指定114来源，formal schema/identity/reference未驗；identity overlay及synthetic refs
- source numeric僅General Int32整數；duplicate first-match無排序
- 校8/9須review既有共用CLI profile/SOP，校17歷史DONE需新版SOP補驗

## Governance Delta

Root核准A–E與scoped commit；未reset、未正式DB、未push。校7待root核實commit後stop保留；下一張未開始。

## Evidence Refs

- `src/cli/docs/school/report-migration/stat-university-area-of-land/acceptance-receipt.json`
- `src/cli/docs/school/report-migration/stat-university-area-of-land/acceptance-2026-10-05.md`

## File Refs

- `src/cli/docs/contracts/school-stat-university-area-of-land.contract.yaml`
- `src/cli/docs/school/report-migration/school-migration-checklist.yaml`

## Command Refs

- `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore`
- `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-build --logger trx`
- `python -m pytest src/cli/tests/python`
