# Student Report Migration Handoff

Document metadata:
- Version: 0.1.0
- Status: active
- Last updated: 2026-05-21
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.1.0 / 2026-05-21: Preserved student-only handoff after moving school17 evidence to `../../school/report-migration/`.

## Current State

Student migration 已從乾淨的 `github1/master` 建立獨立工作樹，但尚未正式選定或完成第一張 student CLI slice。

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

## Initial Evidence

第一輪已確認的主要來源：
- `ImportExcel/OpenData/Student/*.cs`：student WinForms 匯入入口。
- `ImportExcel/OpenDataInputModel/Student`：student input model、command、DTO 與 read model。
- `ImportExcel/Procedure.cs`：student / HEIP student 表冊代碼常數。
- `src/cli/docs`：既有 accounting CLI 文件慣例，可作為 student 文件結構參考。

## Gate

Student 表冊進入 CLI migration 前，至少需要完成：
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

