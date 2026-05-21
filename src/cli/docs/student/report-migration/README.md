# Student Report Migration

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-21
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student/report-migration`
- Changelog:
  - 0.1.0 / 2026-05-21: Restored student-only migration planning after moving the school17 pilot packet to `../../school/report-migration/`.

## Purpose

本資料夾記錄 student 系列表冊由既有 `ImportExcel` WinForms 匯入流程收斂到 CLI / pipeline 的盤點、決策、驗證與交接紀錄。

目前尚未完成 student 系列的第一張 CLI slice。校17 teacher teaching ratio 屬 school / 課程網報表，已移至 `../../school/report-migration/`。

## Reading Order

1. `../../shared-workbook-normalization/migration-sop.md`
   - 先讀共用 workbook normalization / CLI migration SOP。
2. `worklog.md`
   - 讀取 student 初始盤點、候選表冊與未決事項。
3. `handoff.md`
   - 讀取下一位接手者應使用的工作目錄、分支、檢查點與風險。

## Current Artifacts

| File | Purpose |
| --- | --- |
| `worklog.md` | Student migration kickoff 與盤點紀錄。 |
| `handoff.md` | Student migration 分支交接、下一步與 gate。 |

