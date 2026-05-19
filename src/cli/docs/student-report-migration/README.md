# Student Report Migration

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-19
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student-report-migration`
- Changelog:
  - 0.1.0 / 2026-05-19: Established the student-series migration documentation entry point, worklog, and handoff boundary.

## Purpose

本資料夾記錄 student 系列表冊由既有 `ImportExcel` WinForms 匯入流程收斂到 CLI / pipeline 的盤點、決策、驗證與交接紀錄。

本線與 accounting migration convergence 分支分開處理；accounting 的未完成變更不在此分支重做或搬移。

## Reading Order

1. `worklog.md`
   - 讀取目前已完成的盤點、分支來源、初始範圍與待辦事項。
2. `handoff.md`
   - 讀取下一位接手者應使用的工作目錄、分支、檢查點與風險。
3. Future checklist / report folders
   - 待完成 student 表冊盤點後，再建立 checklist 與 report-specific 文件。

## Current Artifacts

| File | Purpose |
| --- | --- |
| `worklog.md` | student migration kickoff 與盤點紀錄。 |
| `handoff.md` | student migration 分支交接、下一步與 gate。 |

## Scope Boundary

此階段先建立 student 系列的 migration 工作線與初始盤點，不直接修改既有 `ImportExcel` 行為，也不宣告任何 student 表冊已完成 CLI 等價。
