# Student Report Migration Handoff

Document metadata:
- Version: 0.5.0
- Status: active
- Last updated: 2026-05-26
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.5.0 / 2026-05-26: Rebound `學1-1` to the Python normalization path fed from the 156 統計處 multi-sheet raw workbook.
  - 0.4.0 / 2026-05-25: Closed the first STAT slice gates, updated gate semantics to production-equivalent acceptance DB sign-off, and advanced the slice to `CLI_DONE`.
  - 0.3.0 / 2026-05-22: Added first STAT slice implementation handoff and remaining gates.
  - 0.2.0 / 2026-05-21: Added student migration checklist and updated first-slice recommendation to internship `學20` / `學21`.
  - 0.1.0 / 2026-05-21: Preserved student-only handoff after moving school17 evidence to `../../school/report-migration/`.

## Current State

Student migration 的第一張 STAT slice 已完成：`STAT_STUDENT_STATISTICS` / `學1-1` 已完成 contract、獨立 slice packet、CLI command、Python normalization、JSON/MSSQL persistence seam、full JSON replay、container MSSQL acceptance、artifact/DB parity 與 legacy equivalence review。

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

`student-migration-checklist.md` 已將 `STAT_STUDENT_STATISTICS` 標記為 `CLI_DONE`；本 slice 的最終 gate 已改寫為 production-equivalent acceptance DB sign-off，並已完成。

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

本 slice 已完成。若要繼續 student 系列，原先第一批建議仍是 Internship 兩張：

- `StudentInternshipSituation` / `學20`
- `StudentInternshipInstitution` / `學21`

理由：

- 高教司與技職司 114 source workbook 明確，sheet 名稱直接是 `學20` / `學21`。
- target table 集中在五張 internship SIRD tables，ERD DDL 已存在。
- `OpenDataInputModel/Student` 已有 command handler，可直接 reverse application boundary。

次順位可選 `MoePartTimeStudentAssistant*` (`學17` / `學18` / `學19`)，source 也明確，但會牽涉三個 MOE target table。
