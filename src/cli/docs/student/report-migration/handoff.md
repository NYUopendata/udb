# Student Report Migration Handoff

Document metadata:
- Version: 1.1.0
- Status: active
- Last updated: 2026-05-27
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 1.1.0 / 2026-05-27: Closed `SirdParticipationStatisticscs`, recorded `SYS_RPT_MST`-backed acceptance closeout, and moved the next recommendation to `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`.
  - 1.0.0 / 2026-05-27: Closed `學19 / MoePartTimeStudentAssistantAvgSalary`, recorded assistant-family closeout, and moved the next recommendation to `SirdParticipationStatisticscs`.
  - 0.9.0 / 2026-05-27: Closed `學18 / MoePartTimeStudentAssistantImplementation` and moved the next recommendation to `學19 / MoePartTimeStudentAssistantAvgSalary`.
  - 0.8.0 / 2026-05-26: Closed `學17 / MoePartTimeStudentAssistant` and moved the next recommendation to `學18 / MoePartTimeStudentAssistantImplementation`.
  - 0.7.0 / 2026-05-26: Closed `學20 / StudentInternshipSituation` and moved the next recommendation to `學17 / MoePartTimeStudentAssistant`.
  - 0.6.0 / 2026-05-26: Closed `學21 / StudentInternshipInstitution` and advanced the next recommendation to `學20 / StudentInternshipSituation`.
  - 0.5.0 / 2026-05-26: Rebound `學1-1` to the Python normalization path fed from the 156 統計處 multi-sheet raw workbook.
  - 0.4.0 / 2026-05-25: Closed the first STAT slice gates, updated gate semantics to production-equivalent acceptance DB sign-off, and advanced the slice to `CLI_DONE`.
  - 0.3.0 / 2026-05-22: Added first STAT slice implementation handoff and remaining gates.
  - 0.2.0 / 2026-05-21: Added student migration checklist and updated first-slice recommendation to internship `學20` / `學21`.
  - 0.1.0 / 2026-05-21: Preserved student-only handoff after moving school17 evidence to `../../school/report-migration/`.

## Current State

Student migration 目前已完成七張 slices：

- `STAT_STUDENT_STATISTICS` / `學1-1`
- `StudentInternshipInstitution` / `學21`
- `StudentInternshipSituation` / `學20`
- `MoePartTimeStudentAssistant` / `學17`
- `MoePartTimeStudentAssistantImplementation` / `學18`
- `MoePartTimeStudentAssistantAvgSalary` / `學19`
- `SirdParticipationStatisticscs` / `TVEDB 學15` + `HEDB 學19`

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

`student-migration-checklist.md` 已將 `STAT_STUDENT_STATISTICS`、`StudentInternshipInstitution`、`StudentInternshipSituation`、`MoePartTimeStudentAssistant`、`MoePartTimeStudentAssistantImplementation`、`MoePartTimeStudentAssistantAvgSalary` 與 `SirdParticipationStatisticscs` 標記為 `CLI_DONE`；七張 slice 都以 production-equivalent acceptance DB sign-off 關閉。

目前 local acceptance 相關狀態：

- bootstrap renderer 會在 temporary run dir 產生 `appsettings.local.json` connection override；任何 repo-local 或 temp-run secret 檔都必須保持 untracked，不可提交。
- `accounting-import-mssql` container 已重新初始化；最新 accepted student DB 為 `IPWEB_STUDENT_SIRD_PARTICIPATION_IT`，目前保留 `3436` 筆 participation rows、`RPT_MST_KEY=RPTMST1132`、`SEQ_RPT.NOW_VALUE=3436`。
- shared bootstrap renderer 現在已支援 `SYS_RPT_MST` seed / verify / smoke，可直接供後續需要 `RPT_MST_KEY` lookup 的 slices 重用。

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

## Current Acceptance Gate Reference

最新 slice 的 closeout source of truth 是 `student-sird-participation-statistics/acceptance-evidence.md`：

- production-equivalent acceptance DB sign-off：已完成。
- evidence tier：Tier B（source copy replay artifact -> DB verification）。
- SOP primary path：雙方校庫 raw workbook -> `normalize_student_excel.py` -> normalized workbook -> CLI import。
- `expectedGroupedSums == dbGroupedSums` 已成立；`RPT_MST_KEY` acceptance seed 為 `RPTMST1132`。
- HEDB raw workbook 的 worksheet 名稱是 `學19`，但 title row 仍標 `學15...`；hand off 與後續 contract 都必須用 workbook path + sheet name 區分，不能只看 title 文字。
- 真實 production database 不在本 slice SOP 驗收邊界內。

## Suggested Next Slice

本 slice 已完成。若要繼續 student 系列，下一張建議直接接：

- `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` / TVEDB `學2-3(大漢也要匯)` + HEDB `學20-2(含停辦)`

理由：

- participation 已經把 `SYS_RPT_MST` + dual-source `SYS_SYSTEM_DET` bootstrap 路徑打通，下一張可延續同一批雙方校庫 student workbook family。
- checklist 已明確列出雙來源候選：TVEDB `學生類.xlsx / 學2-3(大漢也要匯)` 與 HEDB `114【校庫】學生類.xlsx / 學20-2(含停辦)`。
- 這張是 single-table slice，能先消化另一個 source-candidate-清楚、但尚未實作的 student workbook 報表，再決定是否往雙表 `GraudatedMasterAndDoctorateThesis` 推進。
