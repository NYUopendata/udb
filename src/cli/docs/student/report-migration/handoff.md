# Student Report Migration Handoff

Document metadata:
- Version: 1.8.0
- Status: active
- Last updated: 2026-05-30
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 1.8.0 / 2026-05-30: Closed `SirdDelayGraduationStatistics`, recorded the dual-source single-table acceptance closeout, and moved the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.7.0 / 2026-05-29: Closed `SirdStudySituationStatistics`, recorded the dual-source single-table acceptance closeout, and moved the next recommendation to `SIRD_DELAY_GRADUATION_STATISTICS`.
  - 1.6.0 / 2026-05-28: Closed `SirdInternationalUniversityCooperation`, recorded the dual-source single-table acceptance closeout, and moved the next recommendation to `SIRD_STUDY_SITUATION_STATISTICS`.
  - 1.5.0 / 2026-05-28: Closed `SirdJointDualDegreeStudentsStatistics`, recorded the dual-source single-table acceptance closeout, and moved the next recommendation to `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`.
  - 1.4.0 / 2026-05-28: Closed `SirdContinuingEducationAndExchangeStudentsStatistics`, recorded the dual-source single-table acceptance closeout, and moved the next recommendation to `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`.
  - 1.3.0 / 2026-05-27: Closed `SirdGraudatedMasterAndDoctorateThesis`, recorded dual-source thesis acceptance closeout, and moved the next recommendation to `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`.
  - 1.2.0 / 2026-05-27: Closed `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`, recorded dual-source college-grand acceptance closeout, and moved the next recommendation to `SirdGraudatedMasterAndDoctorateThesis`.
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

Student migration 目前已完成十四張 slices：

- `STAT_STUDENT_STATISTICS` / `學1-1`
- `StudentInternshipInstitution` / `學21`
- `StudentInternshipSituation` / `學20`
- `MoePartTimeStudentAssistant` / `學17`
- `MoePartTimeStudentAssistantImplementation` / `學18`
- `MoePartTimeStudentAssistantAvgSalary` / `學19`
- `SirdParticipationStatisticscs` / `TVEDB 學15` + `HEDB 學19`
- `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` / `TVEDB 學2-3` + `HEDB 學20-2`
- `SirdGraudatedMasterAndDoctorateThesis` / `TVEDB 學2-4` + `HEDB 學20-3`
- `SirdContinuingEducationAndExchangeStudentsStatistics` / `TVEDB 學5` + `HEDB 學8(上下)`
- `SirdJointDualDegreeStudentsStatistics` / `TVEDB 學9、10` + `HEDB 學6(上下)`
- `SirdInternationalUniversityCooperation` / `TVEDB 學11` + `HEDB 研8`
- `SirdStudySituationStatistics` / `TVEDB 學6、7、8` + `HEDB 學9(上下)`
- `SirdDelayGraduationStatistics` / `TVEDB 學4` + `HEDB 學26`

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

`student-migration-checklist.md` 已將 `STAT_STUDENT_STATISTICS`、`StudentInternshipInstitution`、`StudentInternshipSituation`、`MoePartTimeStudentAssistant`、`MoePartTimeStudentAssistantImplementation`、`MoePartTimeStudentAssistantAvgSalary`、`SirdParticipationStatisticscs`、`SirdCollegeGrandPeopleStatisticsAndDegreeInfo`、`SirdGraudatedMasterAndDoctorateThesis`、`SirdContinuingEducationAndExchangeStudentsStatistics`、`SirdJointDualDegreeStudentsStatistics`、`SirdInternationalUniversityCooperation`、`SirdStudySituationStatistics` 與 `SirdDelayGraduationStatistics` 標記為 `CLI_DONE`；十四張 slices 都以 production-equivalent acceptance DB sign-off 關閉。

目前 local acceptance 相關狀態：

- bootstrap renderer 會在 temporary run dir 產生 `appsettings.local.json` connection override；任何 repo-local 或 temp-run secret 檔都必須保持 untracked，不可提交。
- `accounting-import-mssql` container 已重新初始化；最新 accepted student DB 為 `IPWEB_STUDENT_DELAY_GRADUATION_IT`，目前保留 delay-graduation single-table 結果：`127810` rows、`RPT_SEQ=0..127809`、`SEQ_RPT.NOW_VALUE=127810`、`HEDB=67300`、`TVEDB=60510`。
- shared bootstrap renderer 現在已支援 `SYS_RPT_MST` seed / verify / smoke，可直接供後續需要 `RPT_MST_KEY` lookup 的 slices 重用。
- `src/cli/tools/acceptance_db/university_seed.py` 已修補 openpyxl 生成 workbook 的 `/xl/...` worksheet target path parsing；local acceptance 額外用最小 `extra-school-list.xlsx` 補 `1148` / `1R04` 兩筆 school ids。
- 最新 delay-graduation acceptance 額外固定三個 slice-specific quirks：
  - HEDB `學26` row 2 真實 merged title 必須對齊 OpenXML `fill_merged_cells` 後的 23 個重複 title cells，row 4/5 factor headers 也要跟著 materialize。
  - TVEDB `學4` `因未通過畢業門檻(修件)因素` 必須 alias 到 HEDB `條件` spelling，否則 `DoNotPass` 會整欄 miss。
  - local bootstrap 需補 delay slice 專用 `SYS_SYSTEM_DET` rows，並把 university key prefix 對齊 `UNI-`。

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

最新 slice 的 closeout source of truth 是 `student-sird-delay-graduation-statistics/acceptance-evidence.md`：

- production-equivalent acceptance DB sign-off：已完成。
- evidence tier：Tier B（source copy replay artifact -> DB verification）。
- SOP primary path：雙方校庫 raw workbook -> `normalize_student_excel.py` -> normalized workbook -> CLI import。
- HEDB `sourceHeaderRows=[1,2,3,4,5]`、`sourceDataStartRow=6`；TVEDB `sourceHeaderRows=[1]`、`sourceDataStartRow=2`。
- delay-graduation acceptance 已驗證 combined row count `127810`、`RPT_SEQ=0..127809`、`SEQ_RPT.NOW_VALUE=127810`、HEDB `67300` + TVEDB `60510`。
- `(DATA_SOURCE, FACTOR)` grouped `SUM(COUNT)` 與 JSON write plan 完全一致。
- acceptance `SYS_B_UNIVERSITY` seeds 為 `148` rows；`SYS_RPT_MST` active rows = `1`（`114/1 -> RPTMST1141`）。
- 此 slice 真實 call-site 依賴 `SYS_SYSTEM_DET` 與 `SYS_RPT_MST`；local bootstrap 額外補 `12` 筆 deterministic delay-graduation `SYS_SYSTEM_DET` rows。
- 真實 production database 不在本 slice SOP 驗收邊界內。

## Suggested Next Slice

本 slice 已完成。若要繼續 student 系列，下一張建議直接接：

- `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`

理由：

- delay-graduation 已完成當前雙方校庫 family 最後一張已知來源明確的 student SIRD slice，下一步應回到 checklist 上仍有 source candidate 的 pending 項目。
- `SIRD_ACCOMMODATION_STATUS` 已在 checklist 明確對到 `SRC-STAT-P3 / 校8, 校9`，比其他仍未匹配來源的 student SIRD 表冊更適合作為下一張 closeout 目標。
- 雖然 legacy form 位於 `ImportExcel/OpenData/School`，但 procedure 歸在 student family，shared docs 已明確把它視為 student 線下一張候選。
