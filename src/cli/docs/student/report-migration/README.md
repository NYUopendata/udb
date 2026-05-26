# Student Report Migration

Document metadata:
- Version: 0.6.0
- Status: active
- Last updated: 2026-05-26
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student/report-migration`
- Changelog:
  - 0.6.0 / 2026-05-26: Remediated `學1-1` to use Python normalization from the 156 統計處 multi-sheet workbook as the SOP primary path.
  - 0.5.0 / 2026-05-25: Closed the first STAT slice with production-equivalent acceptance DB sign-off and moved its status to complete.
  - 0.4.0 / 2026-05-22: Added the first implemented STAT slice packet for `STAT_STUDENT_STATISTICS`.
  - 0.3.0 / 2026-05-22: Added STAT implementation gates companion document for execution and self-check.
  - 0.2.0 / 2026-05-21: Added student migration checklist with ImportExcel inventory, 156/OpenInfo source candidates, and ERD DDL links.
  - 0.1.0 / 2026-05-21: Restored student-only migration planning after moving the school17 pilot packet to `../../school/report-migration/`.

## Purpose

本資料夾記錄 student 系列表冊由既有 `ImportExcel` WinForms 匯入流程收斂到 CLI / pipeline 的盤點、決策、驗證與交接紀錄。

第一張 student CLI slice 已完成：`STAT_STUDENT_STATISTICS` / `學1-1` 的 contract、Python normalization、JSON/MSSQL persistence seam、full JSON replay、container MSSQL acceptance、artifact/DB parity 與 legacy equivalence review 均已完成；最終 gate 已改為 production-equivalent acceptance DB sign-off 並已關閉。

## Reading Order

1. `../../shared-workbook-normalization/migration-sop.md`
   - 先讀共用 workbook normalization / CLI migration SOP。
2. `student-migration-checklist.md`
   - 讀取 student 表冊、legacy entry point、target ERD DDL、156/OpenInfo source candidate 與 migration gate。
3. `stat-implementation-gates.md`
   - 讀取統計處第一張 slice 的 implementation steps 與 gate checklist。
4. `worklog.md`
   - 讀取 student 初始盤點、候選表冊與未決事項。
5. `handoff.md`
   - 讀取下一位接手者應使用的工作目錄、分支、檢查點與風險。

## Current Artifacts

| File | Purpose |
| --- | --- |
| `student-migration-checklist.md` | Student 表冊 migration checklist：ImportExcel entry、source candidate、ERD DDL、狀態與 gate。 |
| `stat-implementation-gates.md` | 統計處第一張 slice 的 contract-driven implementation steps 與 gate checklist。 |
| `stat-student-statistics/` | 第一張 STAT slice 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `worklog.md` | Student migration kickoff 與盤點紀錄。 |
| `handoff.md` | Student migration 分支交接、下一步與 gate。 |
