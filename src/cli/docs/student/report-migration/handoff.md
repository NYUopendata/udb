# Student Report Migration Handoff

Document metadata:
- Version: 0.6.0
- Status: active
- Last updated: 2026-05-26
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.6.0 / 2026-05-26: Closed `學21 / StudentInternshipInstitution` and advanced the next recommendation to `學20 / StudentInternshipSituation`.
  - 0.5.0 / 2026-05-26: Rebound `學1-1` to the Python normalization path fed from the 156 統計處 multi-sheet raw workbook.
  - 0.4.0 / 2026-05-25: Closed the first STAT slice gates, updated gate semantics to production-equivalent acceptance DB sign-off, and advanced the slice to `CLI_DONE`.
  - 0.3.0 / 2026-05-22: Added first STAT slice implementation handoff and remaining gates.
  - 0.2.0 / 2026-05-21: Added student migration checklist and updated first-slice recommendation to internship `學20` / `學21`.
  - 0.1.0 / 2026-05-21: Preserved student-only handoff after moving school17 evidence to `../../school/report-migration/`.

## Current State

Student migration 目前已完成兩張 slices：

- `STAT_STUDENT_STATISTICS` / `學1-1`
- `StudentInternshipInstitution` / `學21`

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

`student-migration-checklist.md` 已將 `STAT_STUDENT_STATISTICS` 與 `StudentInternshipInstitution` 標記為 `CLI_DONE`；兩張 slice 都以 production-equivalent acceptance DB sign-off 關閉。

## Initial Evidence

第一輪已確認的主要來源：
- `ImportExcel/OpenData/Student/*.cs`：student WinForms 匯入入口。
- `ImportExcel/OpenDataInputModel/Student`：student input model、command、DTO 與 read model。
- `ImportExcel/Procedure.cs`：student / HEIP student 表冊代碼常數。
- `Docs/ERD/HEIP_114_PRODUCTION/tables`、`Docs/ERD/IP_114_PRODUCTION/tables`：target table `CREATE TABLE` DDL source。
- `/home/cys/mnt/openinfo/.../114年度/原始資料來源`：156/OpenInfo source workbook candidates。
- `src/cli/docs`：既有 accounting CLI 文件慣例，可作為 student 文件結構參考。

## Gate

Student 表冊進入 CLI migration 前，至少需要完成：
- legacy form pipeline 反查。
- 目標資料表與 business key 確認。
- source workbook 樣本確認。
- header flattening / normalization 規則確認。
- dry-run 或 normalized output 驗證。
- persistence 等價驗證；若涉及資料庫寫入，需有 container 或正式測試庫證據。

## Current STAT Slice Gate

`stat-student-statistics/acceptance-evidence.md` 是目前 closeout source of truth：

- production-equivalent acceptance DB sign-off：已完成。
- evidence tier：Tier B（source copy replay artifact -> DB verification）。
- SOP primary path：156 統計處 raw multi-sheet workbook -> `normalize_student_excel.py` -> normalized workbook -> CLI import。
- 真實 production database 不在本 slice SOP 驗收邊界內。

## Suggested First Slice

本 slice 已完成。若要繼續 student 系列，下一張建議直接接：

- `StudentInternshipSituation` / `學20`

理由：

- 與已完成的 `學21` 共用同一對 HEDB / TVEDB raw workbooks、同一套 normalization / bootstrap renderer / acceptance SOP。
- `學20` 雖然 target tables 增為三張，但 source / lookup / data_source provenance 邊界已在 `學21` closeout 中驗證。
- 可以直接沿用本次補強過的 shared bootstrap renderer（`SYS_SYSTEM_DET` slice seed + Traditional Chinese collation）與 dual-source sequential MSSQL acceptance pattern。

次順位才是 `MoePartTimeStudentAssistant*` (`學17` / `學18` / `學19`)。
