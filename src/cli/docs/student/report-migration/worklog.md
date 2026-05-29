# Student Report Migration Worklog

Document metadata:
- Version: 1.8.0
- Status: active
- Last updated: 2026-05-30
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 1.8.0 / 2026-05-30: Added the `SirdDelayGraduationStatistics` implementation, HEDB header materialization fix, dual-source acceptance evidence, and the next-slice handoff to `SIRD_ACCOMMODATION_STATUS`.
  - 1.7.0 / 2026-05-29: Added the `SirdStudySituationStatistics` implementation, dual-source acceptance evidence, tail-column normalization closeout, and the next-slice handoff to `SIRD_DELAY_GRADUATION_STATISTICS`.
  - 1.6.0 / 2026-05-28: Added the `SirdInternationalUniversityCooperation` implementation, dual-source acceptance evidence, minimal bootstrap closeout, and the next-slice handoff to `SIRD_STUDY_SITUATION_STATISTICS`.
  - 1.5.0 / 2026-05-28: Added the `SirdJointDualDegreeStudentsStatistics` implementation, dual-source acceptance evidence, legacy blank-field fallback closeout, and the next-slice handoff to `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`.
  - 1.4.0 / 2026-05-28: Added the `SirdContinuingEducationAndExchangeStudentsStatistics` implementation, dual-source single-table acceptance evidence, and the next-slice handoff to `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`.
  - 1.3.0 / 2026-05-27: Added the `SirdGraudatedMasterAndDoctorateThesis` implementation, dual-source master/detail acceptance evidence, scientific-notation parser fix, and the next-slice handoff to `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`.
  - 1.2.0 / 2026-05-27: Added the `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` implementation, dual-source acceptance evidence, minimal extra-school-list bootstrap note, and the next-slice handoff to `SirdGraudatedMasterAndDoctorateThesis`.
  - 1.1.0 / 2026-05-27: Added the `SirdParticipationStatisticscs` implementation, `SYS_RPT_MST` bootstrap extension, dual-source acceptance evidence, and the next-slice handoff to `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`.
  - 1.0.0 / 2026-05-27: Added the `學19 / MoePartTimeStudentAssistantAvgSalary` implementation, acceptance evidence, normalization config fix, and assistant-family closeout notes.
  - 0.9.0 / 2026-05-27: Added the `學18 / MoePartTimeStudentAssistantImplementation` implementation, acceptance evidence, and assistant-family normalization edge notes.
  - 0.8.0 / 2026-05-26: Added the `學17 / MoePartTimeStudentAssistant` implementation, acceptance evidence, and assistant-family sequencing notes.
  - 0.7.0 / 2026-05-26: Added the `學20 / StudentInternshipSituation` implementation, acceptance evidence, and closeout notes.
  - 0.6.0 / 2026-05-26: Added the `學21 / StudentInternshipInstitution` implementation, acceptance evidence, and bootstrap hardening notes.
  - 0.5.0 / 2026-05-26: Added the `學1-1` Python normalization remediation and rebound the slice to the shared normalized-workbook SOP.
  - 0.4.0 / 2026-05-25: Closed the first STAT slice with JSON replay, container MSSQL acceptance, legacy equivalence review, and gate wording overwrite.
  - 0.3.0 / 2026-05-22: Implemented the first STAT slice packet and CLI seam for `STAT_STUDENT_STATISTICS`.
  - 0.2.0 / 2026-05-21: Added complete student migration checklist, source workbook catalog, and ERD DDL coverage notes.
  - 0.1.0 / 2026-05-21: Preserved student-only inventory after moving school17 evidence to `../../school/report-migration/`.

## 2026-05-30 SIRD Slice `學4` / `學26`

- 新增 `student-sird-delay-graduation-statistics import`，對應 legacy `FrmSirdDelayGraduation`。
- 完成 dual-source reverse analysis：
  - TVEDB `學4` 是 flat-header workbook；
  - HEDB `學26` 是 5-row grouped-header workbook，row 2 真實 title 為 `學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計` 換行補充。
- 在 `src/cli/config/student-normalization.headers.json` 新增並修正 `student-sird-delay-graduation-statistics-hedb` / `student-sird-delay-graduation-statistics-tvedb`：
  - 對齊 OpenXML `fill_merged_cells` 後的 HEDB materialized header block；
  - 修補 TVEDB `因未通過畢業門檻(修件)因素` 與 HEDB `條件` spelling alias；
  - 保留 TVEDB synthetic blank `學制代碼` / `單位類別` 尾端欄位。
- 明確處理四個高風險邊界：
  - `STATUS`：TVEDB 中文 / HEDB `Y/N` 都要 canonicalize 成 DB `Y/N`；
  - `DELAY_TIME` 必填，不可 blank -> `0`；
  - `COLLEGE_NAME` 必須用 ERD 正名，不可沿用 legacy typo `COLLAGE_NAME`；
  - 每筆 source row 展開 `10` 筆 target rows，`SubTotal` 只讀不寫。
- 真實 normalization 結果：
  - HEDB `6730` rows，data checksum `38033fe969f8e674b48b491fc54c5903d39a55e6e89d879b686789f03de4d9be`
  - TVEDB `6051` rows，data checksum `cfe050120c6cf76caec8c315ff605e6b764885b3b1b9773689bb82dc0ddef3c8`
- 真實 acceptance 結果：
  - HEDB JSON `6730 -> 67300`
  - TVEDB JSON `6051 -> 60510`
  - combined MSSQL `127810` target rows
  - `RPT_SEQ=0..127809`，`SEQ_RPT.NOW_VALUE=127810`
  - `(DATA_SOURCE, FACTOR)` grouped `SUM(COUNT)` 與 JSON write plan 完全一致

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
- 初版先以 reader/header normalization 支援 STAT P3 raw header block（title/unit/header/data）與 legacy flat headers。
- 新增 business rules：`DATA_SOURCE=STAT`、`STATUS=Normal`、`學期=1`、`COUNTY_ID=-`、`計=男+女` invariant、男/女展成兩筆 target rows。
- 新增 JSON 與 MSSQL persistence seam；MSSQL 透過 `SYS_SEQ.SEQ_RPT` 配發 `STAT_STUDENT_KEY`。
- Focused unit tests 已覆蓋 header alias、gender expansion、total mismatch、DataTable schema、JSON provider、SQL key allocation。

後續於 2026-05-25 完成：

- 使用 shared bootstrap renderer 建出 `IPWEB_STAT_STUDENT_IT` acceptance DB，並以多份 114 年 source/format workbook 生成 `147` 間學校的 deterministic seed。
- 以真實 `SRC-STAT-P3 / 學1-1` 來源檔完成 full JSON replay：`sourceRowCount=9642`、`preparedRowCount=19284`、`issues=0`。
- 完成 container MSSQL acceptance：`committedRowCount=19284`，`SYS_SEQ.SEQ_RPT.NOW_VALUE=19284`。
- 完成 artifact / DB row-level parity、numeric sums parity 與 legacy equivalence review。
- 將最終 gate 語意覆寫為 `production-equivalent acceptance DB sign-off`；真實 production database 不作為本 slice 的完成條件。

## 2026-05-26 Normalization Remediation

- shared SOP 明確要求 CLI 匯入吃 normalized workbook，因此補做 student normalization path。
- 新增 `src/cli/tools/normalize_student_excel.py`，重用既有 normalization core。
- 新增 `src/cli/config/student-normalization.headers.json`，將統計處 raw multi-sheet workbook `TO平台PART3_...xlsx` 的 `學1-1` sheet 扁平成 flat headers。
- 新增 student normalization schemas：config、batch result、manifest、validation report。
- 新增 Python test：`src/cli/tests/python/test_normalize_student_excel.py`。
- 新增 .NET integration guard：`Read_accepts_python_normalized_flat_headers_for_student_slice`。
- 使用真實 156 原始 workbook 產出 normalized workbook：`/tmp/ipweb-stat-student-normalized/統計處-學生類-學1-1-正式學籍在學學生人數-系所統計-學1-1-student-stat-student-statistics-5aa1a6c1555c.normalized.xlsx`，`outputSha256 = 6463e97c36e34b43fe7936fc7b7d9826c3915d5ca69fb946e3a5c85507fb21d9`。
- 以 normalized workbook 重跑 JSON replay：`sourceRowCount=9642`、`preparedRowCount=19284`、`issues=0`。
- 以 normalized workbook 重跑 temporary MSSQL acceptance DB `IPWEB_STAT_STUDENT_IT`：`committedRowCount=19284`、`male_sum=523821`、`female_sum=533540`、`SEQ_RPT=19284`。
- `學1-1` 的 reader raw header-block ingestion 保留為 compatibility path，不再視為 SOP 主路徑。

## 2026-05-26 Internship Slice `學21`

- 新增 `student-internship-institution import`，對應 legacy `FrmStudentInternshipInstitution`。
- 完成 dual-source reverse analysis：`SRC-HEDB-INTERNSHIP-20-21 / 學21` 與 `SRC-TVEDB-INTERNSHIP-20-21 / 學21` 皆為 grouped-header raw workbook。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-internship-institution-hedb` / `student-internship-institution-tvedb` 兩個 mappings，保留 `高教司` / `技職司` provenance prefix。
- 新增 `SYS_SYSTEM_DET` lookup resolver 與 dual-table persistence（`SIRD_STUDENT_INTERNSHIP_INSTITUTION` + `SIRD_STUDENT_INTERNSHIP_EQUITY`）。
- 將 deterministic business key 從 legacy `GetHashCode()` 改成 source-intrinsic SHA-256 token，避免 parent/detail linkage 漂移。
- shared bootstrap renderer 補強：
  - slice-level `acceptance_db.reference_seed_overrides.system_det_rows`
  - create-database 使用 `Chinese_Taiwan_Stroke_CI_AS`
- 修補 `SqlStudentInternshipInstitutionPersistence` 的 `rpt_seq` offset，讓 HEDB / TVEDB 可 sequential 匯入同一 acceptance DB。
- 真實 normalization 結果：
  - HEDB `3337` rows，data checksum `21f5de29d898c1320ceae1f555d93ad92808572ab3d140ec15c6d0b71acb793b`
  - TVEDB `3344` rows，data checksum `3237be23b9b379c5c5cb47f7fe275b1b5f9b6f5314f9aa13e59f87c35a46086d`
- 真實 acceptance 結果：
  - HEDB JSON `3337 -> 30033`
  - TVEDB JSON `3344 -> 30096`
  - combined MSSQL `6681` institution rows, `53448` equity rows
  - combined sums `institution=41393`, `insurance=186501`, `salary=186501`

## 2026-05-26 Internship Slice `學20`

- 新增 `student-internship-situation import`，對應 legacy `FrmStudentInternshipSituation`。
- 完成 dual-source reverse analysis：`SRC-HEDB-INTERNSHIP-20-21 / 學20` 與 `SRC-TVEDB-INTERNSHIP-20-21 / 學20` 皆為 grouped-header raw workbook。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-internship-situation-hedb` / `student-internship-situation-tvedb`，將 raw 4-row header block 扁平成 flat headers。
- 明確處理三個高風險邊界：
  - `id VARCHAR(50)` 上限；
  - `暑期實習` -> `暑假實習` alias；
  - `全學年實習` merged-header 下的 female count 不得遺失。
- 新增三表 persistence：
  - `SIRD_STUDENT_INTERNSHIP_SITUATION`
  - `SIRD_STUDENT_INTERNSHIP_PERIOD_STATS`
  - `SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS`
- 將 deterministic business key 從 legacy `GetHashCode()` 改成 source-intrinsic SHA-256 token，避免 parent/detail linkage 漂移且不依賴 acceptance-local `school_system_id`。
- 真實 normalization 結果：
  - HEDB `1512` rows，data checksum `85b6f3ef9f0563c08ed97ecb95b44b06dd87503c3b65e7aece3e2975b05d4f15`
  - TVEDB `1449` rows，data checksum `6d7b2ee3ba57d5de5f1713430352309aa7304a0f79e2ff09bd1e042cad82d7f8`
- 真實 acceptance 結果：
  - HEDB JSON `1512 -> 24192`
  - TVEDB JSON `1449 -> 23184`
  - combined MSSQL `2961` situation rows, `29610` stats rows, `14805` hours rows
  - combined sums `stats=169770`, `hours=78117039.29`

## 2026-05-26 Assistant Slice `學17`

- 新增 `student-moe-part-time-student-assistant import`，對應 legacy `FrmMoePartTimeStudentAssistant`。
- 完成 dual-source reverse analysis：HEDB `學17` 與 TVEDB `學17` 都是 title row + single header row + data rows。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-moe-part-time-student-assistant-hedb` / `student-moe-part-time-student-assistant-tvedb`，將 `學校統計處代碼` 與長中文 count headers canonicalize 成 flat headers。
- 明確處理三個高風險邊界：
  - `ASSISTANT_TYPE` 必須寫 `AWARD` / `LABOR`，不是中文欄名；
  - `DATA_SOURCE` 必須用 full path 或 normalized artifact prefix 推斷；
  - sequential MSSQL acceptance 的 `rpt_seq` 必須先讀 `MAX(rpt_seq)+1` offset，不能每次從 `0` 重頭開始。
- 新增單表 persistence：
  - `MOE_PART_TIME_STUDENT_ASSISTANT`
- 真實 normalization 結果：
  - HEDB `74` rows，data checksum `3ba622068dacec1d6bdbdb1362b12783346be372d9e0d09a253780e5c9693e43`
  - TVEDB `73` rows，data checksum `97fb53843420b1acc30cdf516845f132733fca2e9dfdd58f59c95bbfa7f76261`
- 真實 acceptance 結果：
  - HEDB JSON `74 -> 148`
  - TVEDB JSON `73 -> 146`
  - combined MSSQL `294` target rows
  - combined sums `count=258010`

## 2026-05-27 Assistant Slice `學18`

- 新增 `student-moe-part-time-student-assistant-implementation import`，對應 legacy `FrmMoePartTimeStudentAssistantImplementation`。
- 完成 dual-source reverse analysis：HEDB `學18` 與 TVEDB `學18` 都是 title row + 3-row grouped header + data rows 的 raw workbook。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-moe-part-time-student-assistant-implementation-hedb` / `student-moe-part-time-student-assistant-implementation-tvedb`，將 raw 4-row header block 扁平成 flat headers。
- 明確處理三個高風險邊界：
  - HEDB normalized workbook 的 blank `學年度` 只能 year carry-forward；
  - TVEDB year-only aggregate total row 必須在 reader 階段 skip；
  - `NULL` / blank numeric cells 明確 canonicalize 成 `0`。
- 新增單表 persistence：
  - `MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`
- 真實 normalization 結果：
  - HEDB `74` rows，data checksum `67a4c733334f801fc28c4e389ce95b4d27a24ec3e498d43bf20ff6d74427e891`
  - TVEDB `74` rows（含 `1` 筆 aggregate total row），data checksum `f42843e5a96cfe77645c1b3a1c3efeef959ff1f5efa0cb8ecc87c3823444a76a`
- 真實 acceptance 結果：
  - HEDB JSON `74 -> 370`
  - TVEDB JSON `73 -> 365`
  - combined MSSQL `735` target rows
  - combined sums `count=95950`, `nt=1865070`, `hour=7985.00`
  - `SEQ_RPT.NOW_VALUE=735`

## 2026-05-27 Assistant Slice `學19`

- 新增 `student-moe-part-time-student-assistant-avg-salary import`，對應 legacy `FrmMoePartTimeStudentAssistantAvgSalary`。
- 完成 dual-source reverse analysis：HEDB `學19` 與 TVEDB `學19` 都是 title row + 2-row grouped header + data rows 的 raw workbook。
- 在 `src/cli/config/student-normalization.headers.json` 新增並修正 `student-moe-part-time-student-assistant-avg-salary-hedb` / `student-moe-part-time-student-assistant-avg-salary-tvedb`：
  - grouped headers flatten 成 flat headers
  - 修補 HEDB file pattern 過寬、會誤匹配 TVEDB 檔名的 regression
- 明確處理五個高風險邊界：
  - blank `學年度` 只能 year carry-forward；
  - TVEDB blank spacer rows 必須 skip，不可 break；
  - `NULL` / blank numeric cells 明確 canonicalize 成 `0`；
  - `WORKING_MONTH` 要從 `1 個月` / `12 個月` canonicalize 成 downstream 可接受的 `1個月` / `12個月內`；
  - legacy `GetsysKey(dataList.Count() * 12 * 2 * 6)` 疑似 over-allocation，不在 CLI 重製，改為精準配置 `prepared_row_count`。
- 新增單表 persistence：
  - `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`
- 真實 normalization 結果：
  - HEDB `888` rows，data checksum `944ce9b6574cc90e7153c723738e6ef12d93ce9b5baf821b3e0c3b54fa671cdf`
  - TVEDB `804` rows，data checksum `5cc8340bdc7cb85fcf7fb3f123968a5f69311b78c3c94629bb5d7d75be59b96e`
- 真實 acceptance 結果：
  - HEDB JSON `888 -> 10656`
  - TVEDB JSON `804 -> 9648`
  - combined MSSQL `20304` target rows
  - combined sums `count=266848`
  - `RPT_SEQ max=20303`, `SEQ_RPT.NOW_VALUE=20304`
  - `expectedByType == dbByType`、`expectedByMonth == dbByMonth`

## 2026-05-27 SIRD Slice `學15` / `學19`

- 新增 `student-sird-participation-statistics import`，對應 legacy `FrmSirdParticipation`。
- 完成 dual-source reverse analysis：
  - TVEDB `學15` 是 flat-header workbook；
  - HEDB `學19` 是 title + grouped-header workbook，但 title row 仍標 `學15-在學學生參與競賽、論文出版等成效-校學制統計`。
- shared bootstrap renderer 補強 `SYS_RPT_MST`：
  - `render_reference_seed_sql()`、`render_verify_sql()`、`render_lookup_smoke()` 都納入 `SYS_RPT_MST`
  - `shared-acceptance-db-bootstrap.contract.yaml` 升版到 `1.3.0`
  - 後續需要 `RPT_MST_KEY` 的 student/school slices 可直接重用同一條 acceptance DB 路徑。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-sird-participation-statistics-hedb` / `student-sird-participation-statistics-tvedb`：
  - HEDB mapping 明確對齊 Python materialized merged-cell shape；
  - `_config.py` 放寬 `sourceHeaders` 驗證，允許 grouped-header 來源列含 blank cells。
- 明確處理五個高風險邊界：
  - `RPT_MST_KEY` 必須從 `SYS_RPT_MST` 取 `113/2` active row；
  - `學制代碼` 有值時先走 `SCHOOL_SYSTEM`，否則 fallback `SYSTEM_NAME`；
  - 每筆來源列固定展開 4 筆 target rows；
  - `ISCED_ID` / `DEPARTMENT_NAME` 缺 source 欄位時固定寫 `"-"`；
  - legacy `DataTable.TableName` trailing tab 不複製到 CLI persistence。
- 真實 normalization 結果：
  - HEDB `451` rows，data checksum `817199322e9f05437881f6f7eaab861401dd8ad0887b8ffea997d9953f582a2b`
  - TVEDB `408` rows，data checksum `79e21fc08623c9036ae5633b231ce0505089e3d668c23542df07235d8b5cb851`
- 真實 acceptance 結果：
  - HEDB JSON `451 -> 1804`
  - TVEDB JSON `408 -> 1632`
  - combined MSSQL `3436` target rows
  - combined `COUNT` sum `132544`
  - `RPT_SEQ max=3435`, `SEQ_RPT.NOW_VALUE=3436`, `RPT_MST_KEY=RPTMST1132`
  - `expectedGroupedSums == dbGroupedSums`

## 2026-05-27 SIRD Slice `學2-3` / `學20-2`

- 新增 `student-sird-college-grand-people-statistics-and-degree-info import`，對應 legacy `FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo`。
- 完成 dual-source reverse analysis：
  - TVEDB `學2-3(大漢也要匯)` 是 flat-header workbook；
  - HEDB `學20-2(含停辦)` 是 note + title + 3-row grouped-header workbook。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-sird-college-grand-people-statistics-and-degree-info-hedb` / `student-sird-college-grand-people-statistics-and-degree-info-tvedb`：
  - HEDB mapping 對齊 Python materialized merged-cell shape；
  - TVEDB mapping canonicalize `學校代碼(統計處)` / `單位代碼(統計處)` / `畢業生數-*` headers。
- 明確處理五個高風險邊界：
  - `學制代碼` 有值時先走 `SCHOOL_SYSTEM`，否則 fallback `SYSTEM_NAME`；
  - `DEPARTMENT_GROUP` / degree 欄位 blank fallback 必須收斂成 `"-"`；
  - `DEGREE_ENGLISH_SHORT_NAME` 必須移除所有空白；
  - HEDB normalized workbook 保留 `備註` / `單位類別`，但 persistence 不寫入 target；
  - 真實來源含停辦與宗教研修學院 school ids `1148` / `1R04`，acceptance `SYS_B_UNIVERSITY` seed 需補最小 extra school list。
- `src/cli/tools/acceptance_db/university_seed.py` 修補 openpyxl 生成 workbook 的 `/xl/...` worksheet target parsing bug，避免 bootstrap parser 把 target path 組成 `xl/xl/...`。
- 真實 normalization 結果：
  - HEDB `5720` rows，data checksum `e040b4b05ba8a086909b6d6ce53319d11ba73bb65ef29890ea47bd96dab121f7`
  - TVEDB `3381` rows，data checksum `fe7effe66ee271a4224ad128daaebe579eadbe11c6026ff65959e92324aa3337`
- 真實 acceptance 結果：
  - HEDB JSON `5720 -> 5720`
  - TVEDB JSON `3381 -> 3381`
  - combined MSSQL `9101` target rows
  - HEDB `RPT_SEQ=0..5719`、TVEDB `RPT_SEQ=5720..9100`
  - DB `short_name_with_space=0`
  - combined sums `male=124182`, `female=134498`, `male+female=258680`

## 2026-05-27 SIRD Slice `學2-4` / `學20-3`

- 新增 `student-sird-graudated-master-and-doctorate-thesis import`，對應 legacy `FrmSirdGraudatedMasterAndDoctorateThesis`。
- 完成 dual-source reverse analysis：
  - TVEDB `學2-4` 是 flat-header workbook，row 1 header、row 2 起 data。
  - HEDB `學20-3` 是 note + title + 2-row grouped-header workbook，row 1-4 header block、row 5 起 data。
  - 每筆來源列展開成 `1 master + 13 detail`，target tables 為 `GraudatedMasterAndDoctorateThesisMaster` / `Detail`。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-sird-graudated-master-and-doctorate-thesis-hedb` / `student-sird-graudated-master-and-doctorate-thesis-tvedb`：
  - HEDB mapping 對齊 grouped-header flattening 後的 canonical欄位。
  - TVEDB mapping 對齊 `學校代碼(統計處)` / `單位代碼(統計處)` / `學制班別` aliases。
  - 真實 acceptance 後確認 raw `學2-4` 沒有 `學籍分組`，因此 normalizer 會在輸出尾端補一欄 blank canonical `學籍分組`。
- CLI 實作重點：
  - `EDU_SYSTEM_ID` 採 name-first / code-fallback lookup。
  - `B/D/H` 百分比欄維持 legacy 規則：`%` literal 直接 parse、fraction literal 乘 `100`、blank -> `0`。
  - HEDB normalized workbook 的 fraction cell 可能以 scientific notation 出現，因此 parser 改成 `NumberStyles.Float`。
  - MSSQL persistence `RptSeq` offset 改成讀 `MAX([RptSeq])`，避免誤用不存在的 `[rpt_seq]` 欄位名。
- 真實 normalization 結果：
  - HEDB `3667` rows，data checksum `e5c77f0ce4b174c96b1a4fb38f934e0f6b63889f1a29462bcd23804740bc762c`
  - TVEDB `949` rows，data checksum `e371878f9ba58a56c89a7c639ba0206d6637aa346405431ad77c816eb1ab8bef`
- 真實 acceptance 結果：
  - bootstrap DB `IPWEB_STUDENT_THESIS_IT`
  - HEDB JSON `3667 -> 51338`
  - TVEDB JSON `949 -> 13286`
  - combined master `4616`、detail `60008`
  - master `RptSeq=0..4615`、detail `RptSeq=0..60007`
  - HEDB master/detail `3667/47671`；TVEDB master/detail `949/12337`
  - `SEQ_RPT.NOW_VALUE = 64624`
  - ordered spot checks：HEDB blank `B/D/H` -> DB `0.000/0.000/0.000`；TVEDB `100% / 33.33% / 0%` -> DB `100.000 / 33.330 / 0.000`

## 2026-05-28 SIRD Slice `學5` / `學8(上下)`

- 新增 `student-sird-continuing-education-and-exchange-students-statistics import`，對應 legacy `FrmSirdContinuingEducationAndExchangeStudentStatistics`。
- 完成 dual-source reverse analysis：
  - TVEDB `學5` 是 flat-header workbook；
  - HEDB `學8(上下)` 是 note + merged title + grouped-header workbook。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-sird-continuing-education-and-exchange-students-statistics-hedb` / `student-sird-continuing-education-and-exchange-students-statistics-tvedb`，將 raw workbook canonicalize 成 shared 17 欄 normalized workbook。
- 補上 CLI command、JSON/MSSQL persistence、unit tests、functional tests 與 command tests。
- 這張 slice 額外鎖住兩個高風險邊界：
  - `ExchangeCategory` 必須同時接受 HEDB code `001..010` 與 TVEDB 中文名稱；
  - TVEDB raw 沒有 `學制代碼` / `單位類別`，normalized workbook 必須把這兩個 blank synthetic columns append 在尾端，不能插在中間，否則 normalized workbook re-read 會把 `女` 欄 left-shift。
- shared bootstrap acceptance DB 延續 `SYS_RPT_MST` 路徑，`IPWEB_STUDENT_CONTEDU_IT` 已驗證：
  - `SYS_B_UNIVERSITY ACTIVE=118`
  - `SYS_RPT_MST ACTIVE=2`
  - bootstrap `SEQ_RPT=0`
- 真實 acceptance 結果：
  - HEDB JSON `9878 -> 19756`
  - TVEDB JSON `1826 -> 3652`
  - combined MSSQL `23408` target rows
  - `RPT_SEQ=0..23407`
  - `SEQ_RPT.NOW_VALUE=23408`
  - grouped gender sums `HEDB Male=4969/Female=10163`、`TVEDB Male=1215/Female=2507`
- 下一張 handoff 改為 `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`，沿用同一條雙方校庫 SIRD acceptance SOP。

## 2026-05-28 SIRD Slice `學9、10` / `學6(上下)`

- 新增 `student-sird-joint-dual-degree-students-statistics import`，對應 legacy `FrmSirdJointDualDegreeStudentsStatistics`。
- 完成 dual-source reverse analysis：
  - TVEDB `學9、10` 是 flat-header workbook；
  - HEDB `學6(上下)` 是 note + merged title + 3-row grouped-header workbook，且 row 2 真實 title 仍是 `學9、學10.雙聯學制學生人數、合作案件數統計`。
- 在 `src/cli/config/student-normalization.headers.json` 新增並修正 `student-sird-joint-dual-degree-students-statistics-hedb` / `student-sird-joint-dual-degree-students-statistics-tvedb`：
  - HEDB mapping 對齊 Python/OpenXML merged-cell materialization 後的 `1 / 22 / 23 / 23 / 23` header block；
  - TVEDB mapping 保留 raw `國別名稱 -> 國別代碼` 順序，並把 blank `學制代碼` / `單位類別` 固定留在 normalized workbook 尾端。
- 補上 Python normalization tests、unit tests、functional tests、command tests、contract、narrative 與 packet docs。
- 這張 slice 額外鎖住三個高風險邊界：
  - base table 不能先把 cooperation rows 摺成案件數，因為 `學9` 案件 view 會在下游再 distinct/group；
  - HEDB blank `DepartmentId` 必須沿 legacy `AcademicDepartment` 寫成 `N/A`；
  - HEDB blank `CooperationName` 必須沿 legacy `CooperationUnit` 寫成 `無`。
- shared bootstrap acceptance DB `IPWEB_STUDENT_JOINT_DUAL_IT` 已驗證：
  - `SYS_B_UNIVERSITY ACTIVE=149`
  - `SYS_RPT_MST ACTIVE=2`
  - bootstrap `SEQ_RPT=0`
- 真實 acceptance 結果：
  - HEDB JSON `3535 -> 7070`
  - TVEDB JSON `912 -> 1824`
  - combined MSSQL `8894` target rows
  - `RPT_SEQ=0..8893`
  - `SEQ_RPT.NOW_VALUE=8894`
  - by source/gender counts `HEDB Male=3535/Female=3535`、`TVEDB Male=912/Female=912`
  - `DEPARTMENT_ID='N/A'` rows `636`
  - `COOPERATION_NAME='無'` rows `90`
- 下一張 handoff 改為 `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`，延續同一條雙方校庫 SIRD acceptance SOP。

## 2026-05-28 SIRD Slice `學11` / `研8`

- 新增 `student-sird-international-university-cooperation import`，對應 legacy `FrmSirdInterNationalUniversityCooperation`。
- 完成 dual-source reverse analysis：
  - TVEDB `學11` 是 flat-header workbook；
  - HEDB `研8` 是 title + 2-row grouped-header workbook，且 raw/OpenXML materialization 後 row 2 的 `與國外及兩岸學校進行學術合作交流計畫` merged header 只會出現一次。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-sird-international-university-cooperation-hedb` / `student-sird-international-university-cooperation-tvedb`，將兩邊來源 canonicalize 成同一組 9 欄 normalized workbook。
- 補上 Python normalization tests、unit tests、functional tests、command tests、contract、narrative 與 packet docs。
- 這張 slice 額外鎖住四個高風險邊界：
  - target table 不寫 `RPT_MST_KEY` / `SYSTEM_ID` / `SEMESTER`；
  - 每筆來源列必須固定展開 `Partner` / `DualDegree` / `ExchangeProgrammeAmount` / `ExchangeProgrammeCount` 四筆；
  - TVEDB `交流計畫金額` 必須接受 decimal-like string 並向零截斷成整數；
  - legacy `GetsysKey(dataList.Count())` 明顯少配；CLI 改成 `prepared_row_count` exact allocation。
- shared bootstrap acceptance DB `IPWEB_STUDENT_INTLCOOP_IT` 已驗證：
  - `SYS_B_UNIVERSITY ACTIVE=149`
  - `SYS_B_PERIOD ACTIVE=1`
  - bootstrap `SEQ_RPT=0`
- 真實 acceptance 結果：
  - HEDB JSON `1858 -> 7432`
  - TVEDB JSON `348 -> 1392`
  - combined MSSQL `8824` target rows
  - `RPT_SEQ=0..8823`
  - `SEQ_RPT.NOW_VALUE=8824`
  - by-item row counts `Partner=2206`、`DualDegree=2206`、`ExchangeProgrammeCount=2206`、`ExchangeProgrammeAmount=2206`
- 下一張 handoff 改為 `SIRD_STUDY_SITUATION_STATISTICS`，延續同一條雙方校庫 SIRD acceptance SOP，優先反查三個 public reports 匯入單一 target table 的 flattening 規則。

## 2026-05-29 SIRD Slice `學6、7、8` / `學9(上下)`

- 新增 `student-sird-study-situation-statistics import`，對應 legacy `FrmSirdStudySituationStatistics`。
- 完成 dual-source reverse analysis：
  - TVEDB `學6、7、8` 是 flat-header workbook；
  - HEDB `學9(上下)` 是 note + merged title + flat-header workbook，且 row 2 真實 title 仍是 `學6、7 、8.校際選課、輔系、雙主修、學分學程人次`。
- 在 `src/cli/config/student-normalization.headers.json` 新增並修正 `student-sird-study-situation-statistics-hedb` / `student-sird-study-situation-statistics-tvedb`：
  - HEDB mapping 對齊 Python/OpenXML merged-cell materialization 後的 `1 / 13 / 13` header block；
  - TVEDB mapping 讓 blank `學制代碼` / `單位類別` 固定留在 normalized workbook 尾端，避免 re-read left-shift。
- 補上 Python normalization tests、unit tests、functional tests、command tests、contract、narrative 與 packet docs。
- 這張 slice 額外鎖住四個高風險邊界：
  - 每筆來源列固定展開 `Interscholastic` / `Minor` / `DoubleMajor` / `Coures` 四筆 target rows；
  - target column `STUDEY_KIND` 與 token `Coures` 都必須保留 legacy typo；
  - HEDB code-first 與 TVEDB name-only `SYS_SYSTEM_DET` lookup 都要在 acceptance DB 命中；
  - deterministic university seed 需額外補 `1195 / 馬偕學校財團法人馬偕醫學院`。
- 真實 normalization 結果：
  - HEDB `11538` rows，data checksum `65d4bc22e6abda5f3443a7a0e117e475180af93b7e105859c087f68d94963e5a`
  - TVEDB `4473` rows，data checksum `006fd2f21c7844e9515f7197bde1a23cbe5927a9b8b74f9d205f62d6939b5209`
- 真實 acceptance 結果：
  - HEDB JSON `11538 -> 46152`
  - TVEDB JSON `4473 -> 17892`
  - combined MSSQL `64044` target rows
  - `RPT_SEQ=0..64043`
  - `SEQ_RPT.NOW_VALUE=64044`
  - by-study-kind row counts `Interscholastic=16011`、`Minor=16011`、`DoubleMajor=16011`、`Coures=16011`
  - `(DATA_SOURCE, STUDEY_KIND, GENDER)` grouped `SUM(COUNT)` 與 JSON write plan 完全一致
- 下一張 handoff 改為 `SIRD_DELAY_GRADUATION_STATISTICS`，延續同一條雙方校庫 SIRD acceptance SOP。

## Open Decisions

尚未收斂的決策：
- 各表冊的目標資料表、business key、upsert 規則與 LOG 規則。
- source workbook 的權威路徑與年度驗收樣本。
- 是否再補獨立的 student preprocessor contract YAML；目前先以 slice contract + normalization schema refs 管理。

## Next Steps

1. 直接接 `SIRD_DELAY_GRADUATION_STATISTICS`。
2. 以單一雙來源 slice 同時處理 TVEDB `學生類.xlsx / 學4` 與 HEDB `114【校庫】學生類.xlsx / 學26`。
3. 先確認 delay-graduation slice 的身分別與延畢原因 mapping，再進入 contract / reverse analysis。
