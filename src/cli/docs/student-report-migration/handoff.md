# Student Report Migration Handoff

Document metadata:
- Version: 0.1.0
- Status: kickoff
- Last updated: 2026-05-19
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.1.0 / 2026-05-19: Recorded the separate branch/worktree handoff for student report migration.

## Current State

student migration 已從乾淨的 `github1/master` 建立獨立工作樹。

目前只完成 kickoff 文件與第一輪 inventory，尚未修改 CLI 程式碼、contract YAML、測試或既有 `ImportExcel` 行為。

## Worktree

使用此工作目錄繼續 student 線：

```bash
cd /home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration
git status --short --branch
```

預期分支：

```text
migration/student-report-migration...github1/master
```

## Initial Evidence

第一輪已確認的主要來源：
- `ImportExcel/OpenData/Student/*.cs`：student WinForms 匯入入口。
- `ImportExcel/OpenDataInputModel/Student`：student input model、command、DTO 與 read model。
- `ImportExcel/Procedure.cs`：student / HEIP student 表冊代碼常數。
- `src/cli/docs`：既有 accounting CLI 文件慣例，可作為 student 文件結構參考。

## Gate

student 表冊進入 CLI migration 前，至少需要完成：
- legacy form pipeline 反查。
- 目標資料表與 business key 確認。
- source workbook 樣本確認。
- header flattening / normalization 規則確認。
- dry-run 或 normalized output 驗證。
- persistence 等價驗證；若涉及資料庫寫入，需有 container 或正式測試庫證據。

## Suggested First Slice

第一批應優先選擇欄位相對穩定、target table 明確、source workbook 易取得的 student 表冊。

候選方向：
- `STAT_*` 系列：通常較接近統計表格匯入，可先檢查是否能共用 normalization / persistence pattern。
- `StudbStudentStatistics`：已有 command / report 類別，適合反查是否存在清楚的 application boundary。
- Internship 兩張：範圍較小，但要先確認資料表與匯入規則是否足夠單純。

尚未正式選定第一張表冊；下一步應先建立 checklist，再由 checklist 決定 slice。

## Do Not Mix

不要把 accounting branch 的未提交檔案搬進此 worktree。若需要重用 accounting CLI runtime pattern，應以文件或已合併的 `github1/master` 內容為準，必要時再明確 cherry-pick 或重建。
