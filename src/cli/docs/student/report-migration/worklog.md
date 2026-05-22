# Student Report Migration Worklog

Document metadata:
- Version: 0.3.0
- Status: active
- Last updated: 2026-05-22
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 0.3.0 / 2026-05-22: Implemented the first STAT slice packet and CLI seam for `STAT_STUDENT_STATISTICS`.
  - 0.2.0 / 2026-05-21: Added complete student migration checklist, source workbook catalog, and ERD DDL coverage notes.
  - 0.1.0 / 2026-05-21: Preserved student-only inventory after moving school17 evidence to `../../school/report-migration/`.

## 2026-05-19 Kickoff

已建立獨立分支 `migration/student-report-migration`，來源為 `github1/master`，避免混入 accounting migration convergence 工作樹中的未提交變更。

第一輪盤點範圍：
- `ImportExcel/OpenData/Student`
- `ImportExcel/OpenDataInputModel/Student`
- `ImportExcel/Procedure.cs` 中 student / HEIP student 相關常數
- `src/cli/docs` 既有 CLI 文件結構

## Initial Inventory

目前找到 31 個 student WinForms 匯入入口：

| Family | Forms |
| --- | --- |
| MOE part-time assistant | `FrmMoePartTimeStudentAssistant`, `FrmMoePartTimeStudentAssistantAvgSalary`, `FrmMoePartTimeStudentAssistantImplementation` |
| SIRD | `FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo`, `FrmSirdContinuingEducationAndExchangeStudentStatistics`, `FrmSirdDelayGraduation`, `FrmSirdFreshmanSource`, `FrmSirdGraudatedMasterAndDoctorateThesis`, `FrmSirdInterNationalUniversityCooperation`, `FrmSirdJointDualDegreeStudentsStatistics`, `FrmSirdParticipation`, `FrmSirdStudentCounselingAndGuidance`, `FrmSirdStudentOutSideSchoolTraining`, `FrmSirdStudyProgramingSituation`, `FrmSirdStudySituationStatistics` |
| STAT | `FrmStatDepartmentRegistrationRateStatistics`, `FrmStatDropOutStudentStatistics`, `FrmStatForeignStudentStatistics`, `FrmStatStudentRetentionRateStatistics`, `FrmStatStudentStatistics`, `FrmStatSuspendStudentStatistics`, `FrmStatSystemRegistrationRateStatistics`, `FrmStatUniversityDropOutStudentStatistics`, `FrmStatUniversityRegistrationRateStatistics`, `FrmStatUniversitySuspendStudentStatistics` |
| STUDB / follow-up | `FrmStudbChineseDegreeDropOutStatus`, `FrmStudbFllowUpOfDropOutStudent`, `FrmStudbFllowUpOfStudentStatus`, `FrmStudbStudentStatistics` |
| Internship | `FrmStudentInternshipInstitution`, `FrmStudentInternshipSituation` |

`ImportExcel/OpenDataInputModel/Student` 已存在多個對應 input model / command 類別，包含 `STAT_*`、`SIRD_*`、`StudbStudentStatistics`、`SirdStudySituation`、`SirdStudyPrograming`、`SirdJointDualDegreeStudentsStatistics`、`SirdContinuingEducationAndExchangeStudents`、實習相關模型等。

## 2026-05-21 Checklist Update

已新增 `student-migration-checklist.md`，將 student 表冊盤點收斂為 migration 待辦清單：

- 依 `ImportExcel/Procedure.cs`、`ImportExcel/OpenData/Student/*.cs`、`ImportExcel/OpenDataInputModel/Student` 掃描 legacy entry point。
- 補入 procedure 屬於 student、但 legacy form 位於 `ImportExcel/OpenData/School` 的 `SIRD_ACCOMMODATION_STATUS` 與 `SIRD_ASSISTANCES_FOR_STUDENT`，並標註 folder quirk。
- 以 `Docs/ERD/HEIP_114_PRODUCTION/tables` / `Docs/ERD/IP_114_PRODUCTION/tables` 作為 target table `CREATE TABLE` DDL source。
- 第一輪 156/OpenInfo source candidate 已定位到統計處、學基庫、雙方校庫、高教司、技職司的 114 年度 workbook 與主要 sheet。
- `StudentInternshipInstitution` / `StudentInternshipSituation` 被標為建議 first slice，因為 `學20` / `學21` HEDB/TVEDB source 明確，且 target table scope 相對集中。

ERD DDL coverage:

- 大多數 `STAT_*`、`SIRD_*`、`MOE_*`、`STUDB_*` target table 已在 HEIP ERD 內。
- `STAT_FOREIGN_STUDENT_STATISTICS` 同時出現在 HEIP 與 IP ERD，slice contract 需先確認實際 write target。
- `GraudatedMasterAndDoctorateThesisMaster/Detail` 與 internship target tables 的 ERD 檔名保留 legacy / DB 大小寫；CLI contract 不得用 table name 猜路徑，應直接宣告 DDL path。
- `SIRD_ASSISTANCES_FOR_STUDENT`、`SIRD_FRESHMAN_SOURCE_STATISTICS`、`SIRD_STUDENT_OUTSIDE_SCHOOL_TRAINING`、`SIRD_STUDENT_COUNSELING_AND_GUIDANCE`、`SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS` 尚需來源 workbook confirmation。

## 2026-05-22 First STAT Slice Trial

使用者指定「先從統計處開始」後，第一張 slice 固定為 `SRC-STAT-P3 / 學1-1 -> STAT_STUDENT_STATISTICS`。本輪完成：

- 新增 contract：`src/cli/docs/contracts/student-stat-student-statistics.contract.yaml` 與 narrative。
- 新增獨立 slice packet：`stat-student-statistics/`。
- 新增 CLI command：`student-stat-student-statistics import`。
- 新增 reader/header normalization：支援 STAT P3 raw header block（title/unit/header/data）與 legacy flat headers。
- 新增 business rules：`DATA_SOURCE=STAT`、`STATUS=Normal`、`學期=1`、`COUNTY_ID=-`、`計=男+女` invariant、男/女展成兩筆 target rows。
- 新增 JSON 與 MSSQL persistence seam；MSSQL 透過 `SYS_SEQ.SEQ_RPT` 配發 `STAT_STUDENT_KEY`。
- Focused unit tests 已覆蓋 header alias、gender expansion、total mismatch、DataTable schema、JSON provider、SQL key allocation。

仍待完成：

- 以 lookup DB 或 bootstrap container 跑完整 9,642 rows source replay。
- 用 shared bootstrap renderer 建 container MSSQL acceptance DB，並比較 19,284 target rows 與 numeric sums。
- production 寫入前需補 `STAT_STUDENT_STATISTICS.RPT_SEQ` identity / non-identity 直接查核。

## Open Decisions

尚未收斂的決策：
- 第一張 STAT slice 的 MSSQL acceptance bootstrap seed 要使用哪份可提交外部的 deterministic school-list fixture provenance。
- 各表冊的目標資料表、business key、upsert 規則與 LOG 規則。
- source workbook 的權威路徑與年度驗收樣本。
- 是否沿用 accounting CLI 的 normalization / contract / persistence 文件慣例，或建立 student-specific contract 命名規則。

## Next Steps

1. 完成 `STAT_STUDENT_STATISTICS` full JSON replay：需要 `ConnectionStrings:Opendata` 或 seeded container lookup DB。
2. 完成 `STAT_STUDENT_STATISTICS` container MSSQL acceptance：bootstrap `SYS_B_UNIVERSITY`、`SYS_B_PERIOD`、`SYS_SEQ` 與 target table。
3. 補 production schema sampling：`RPT_SEQ` identity behavior、`SYS_B_PERIOD` 114/1 實際 period key、既有 STAT rows 的 DNS/LEVEL 值域。
4. STAT slice 完成後，再決定下一張統計處表冊或回到 internship `學20` / `學21`。
