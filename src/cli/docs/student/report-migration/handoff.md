# Student Report Migration Handoff

Document metadata:
- Version: 0.3.0
- Status: active
- Last updated: 2026-05-22
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.3.0 / 2026-05-22: Added first STAT slice implementation handoff and remaining gates.
  - 0.2.0 / 2026-05-21: Added student migration checklist and updated first-slice recommendation to internship `學20` / `學21`.
  - 0.1.0 / 2026-05-21: Preserved student-only handoff after moving school17 evidence to `../../school/report-migration/`.

## Current State

Student migration 已進入第一張 STAT slice trial：`STAT_STUDENT_STATISTICS` / `學1-1` 已有 contract、獨立 slice packet、CLI command、reader normalization、JSON/MSSQL persistence seam 與 focused tests。

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

`student-migration-checklist.md` 已標記 `STAT_STUDENT_STATISTICS` 為 `CLI_PARTIAL`；尚未標記 `CLI_DONE`，因 full JSON replay 與 MSSQL acceptance 尚未完成。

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

`stat-student-statistics/acceptance-evidence.md` 是目前 remaining gate source of truth：

- full real-source JSON replay pending：需要 `ConnectionStrings:Opendata` 或 seeded local container lookup DB。
- container MSSQL acceptance pending：需要 shared bootstrap renderer 產出 DB、seed `SYS_B_UNIVERSITY` / `SYS_B_PERIOD` / `SYS_SEQ`。
- production write sign-off blocked：需先查 `STAT_STUDENT_STATISTICS.RPT_SEQ` identity behavior。

## Suggested First Slice

`STAT_STUDENT_STATISTICS` 完成前不要切到下一張。若完成後要繼續 student 系列，原先第一批建議仍是 Internship 兩張：

- `StudentInternshipSituation` / `學20`
- `StudentInternshipInstitution` / `學21`

理由：

- 高教司與技職司 114 source workbook 明確，sheet 名稱直接是 `學20` / `學21`。
- target table 集中在五張 internship SIRD tables，ERD DDL 已存在。
- `OpenDataInputModel/Student` 已有 command handler，可直接 reverse application boundary。

次順位可選 `MoePartTimeStudentAssistant*` (`學17` / `學18` / `學19`)，source 也明確，但會牽涉三個 MOE target table。
