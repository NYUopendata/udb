# Student Report Migration

Document metadata:
- Version: 1.9.0
- Status: active
- Last updated: 2026-05-30
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student/report-migration`
- Changelog:
  - 1.9.0 / 2026-05-30: Closed the fourteenth student slice `SirdDelayGraduationStatistics`, added its packet, and advanced the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.8.0 / 2026-05-29: Closed the thirteenth student slice `SirdStudySituationStatistics`, added its packet, and advanced the next recommendation to `SIRD_DELAY_GRADUATION_STATISTICS`.
  - 1.7.0 / 2026-05-28: Closed the twelfth student slice `SirdInternationalUniversityCooperation`, added its packet, and advanced the next recommendation to `SIRD_STUDY_SITUATION_STATISTICS`.
  - 1.6.0 / 2026-05-28: Closed the eleventh student slice `SirdJointDualDegreeStudentsStatistics`, added its packet, and advanced the next recommendation to `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`.
  - 1.5.0 / 2026-05-28: Closed the tenth student slice `SirdContinuingEducationAndExchangeStudentsStatistics`, added its packet, and advanced the next recommendation to `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`.
  - 1.4.0 / 2026-05-27: Closed the ninth student slice `SirdGraudatedMasterAndDoctorateThesis`, added its packet, and advanced the next recommendation to `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`.
  - 1.3.0 / 2026-05-27: Closed the eighth student slice `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`, added its packet, and advanced the next recommendation to `SirdGraudatedMasterAndDoctorateThesis`.
  - 1.2.0 / 2026-05-27: Closed the seventh student slice `SirdParticipationStatisticscs`, added its packet, and advanced the next recommendation to `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`.
  - 1.1.0 / 2026-05-27: Closed the sixth student slice `學19 / MoePartTimeStudentAssistantAvgSalary`, added its packet, and advanced the next recommendation to `SirdParticipationStatisticscs`.
  - 1.0.0 / 2026-05-27: Closed the fifth student slice `學18 / MoePartTimeStudentAssistantImplementation` and advanced the next recommendation to `學19 / MoePartTimeStudentAssistantAvgSalary`.
  - 0.9.0 / 2026-05-26: Closed the fourth student slice `學17 / MoePartTimeStudentAssistant` and advanced the next recommendation to `學18 / MoePartTimeStudentAssistantImplementation`.
  - 0.8.0 / 2026-05-26: Closed the third student slice `學20 / StudentInternshipSituation` and moved the next recommendation to `學17 / MoePartTimeStudentAssistant`.
  - 0.7.0 / 2026-05-26: Closed the second student slice `學21 / StudentInternshipInstitution` with dual-source normalization and acceptance evidence.
  - 0.6.0 / 2026-05-26: Remediated `學1-1` to use Python normalization from the 156 統計處 multi-sheet workbook as the SOP primary path.
  - 0.5.0 / 2026-05-25: Closed the first STAT slice with production-equivalent acceptance DB sign-off and moved its status to complete.
  - 0.4.0 / 2026-05-22: Added the first implemented STAT slice packet for `STAT_STUDENT_STATISTICS`.
  - 0.3.0 / 2026-05-22: Added STAT implementation gates companion document for execution and self-check.
  - 0.2.0 / 2026-05-21: Added student migration checklist with ImportExcel inventory, 156/OpenInfo source candidates, and ERD DDL links.
  - 0.1.0 / 2026-05-21: Restored student-only migration planning after moving the school17 pilot packet to `../../school/report-migration/`.

## Purpose

本資料夾記錄 student 系列表冊由既有 `ImportExcel` WinForms 匯入流程收斂到 CLI / pipeline 的盤點、決策、驗證與交接紀錄。

目前已完成十四張 student CLI slices：

1. `STAT_STUDENT_STATISTICS` / `學1-1`
2. `StudentInternshipInstitution` / `學21`
3. `StudentInternshipSituation` / `學20`
4. `MoePartTimeStudentAssistant` / `學17`
5. `MoePartTimeStudentAssistantImplementation` / `學18`
6. `MoePartTimeStudentAssistantAvgSalary` / `學19`
7. `SirdParticipationStatisticscs` / `TVEDB 學15` + `HEDB 學19`
8. `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` / `TVEDB 學2-3` + `HEDB 學20-2`
9. `SirdGraudatedMasterAndDoctorateThesis` / `TVEDB 學2-4` + `HEDB 學20-3`
10. `SirdContinuingEducationAndExchangeStudentsStatistics` / `TVEDB 學5` + `HEDB 學8(上下)`
11. `SirdJointDualDegreeStudentsStatistics` / `TVEDB 學9、10` + `HEDB 學6(上下)`
12. `SirdInternationalUniversityCooperation` / `TVEDB 學11` + `HEDB 研8`
13. `SirdStudySituationStatistics` / `TVEDB 學6、7、8` + `HEDB 學9(上下)`
14. `SirdDelayGraduationStatistics` / `TVEDB 學4` + `HEDB 學26`

十四張 slices 都已完成 contract、Python normalization、JSON/MSSQL acceptance 與 legacy equivalence review；最終 gate 均以 production-equivalent acceptance DB sign-off 關閉。最新 delay-graduation slice 另外鎖住 HEDB `學26` OpenXML merged-cell materialization、TVEDB `修件/條件` alias、`STATUS -> Y/N` 與 10-factor single-table expansion。

## Reading Order

1. `../../shared-workbook-normalization/migration-sop.md`
   - 先讀共用 workbook normalization / CLI migration SOP。
2. `handoff.md`
   - 先接手最新 closeout、目前 acceptance DB 狀態與下一張建議表冊。
3. `student-migration-checklist.md`
   - 讀取 student 表冊、legacy entry point、target ERD DDL、156/OpenInfo source candidate 與 migration gate。
4. 確認下一個 migration
   - 以 `handoff.md` 的 next-slice recommendation 與 checklist status 交叉確認，鎖定當前要做的 slice。
5. `stat-implementation-gates.md`
   - 讀取統計處第一張 slice 的 implementation steps 與 gate checklist。
6. `worklog.md`
   - 讀取 student 初始盤點、候選表冊與未決事項。

## Current Artifacts

| File | Purpose |
| --- | --- |
| `student-migration-checklist.md` | Student 表冊 migration checklist：ImportExcel entry、source candidate、ERD DDL、狀態與 gate。 |
| `stat-implementation-gates.md` | 統計處第一張 slice 的 contract-driven implementation steps 與 gate checklist。 |
| `stat-student-statistics/` | 第一張 STAT slice 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-internship-institution/` | 第二張 internship slice (`學21`) 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-internship-situation/` | 第三張 internship slice (`學20`) 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-moe-part-time-student-assistant/` | 第四張 assistant slice (`學17`) 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-moe-part-time-student-assistant-implementation/` | 第五張 assistant slice (`學18`) 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-moe-part-time-student-assistant-avg-salary/` | 第六張 assistant slice (`學19`) 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-participation-statistics/` | 第七張 SIRD slice（TVEDB `學15` / HEDB `學19`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-college-grand-people-statistics-and-degree-info/` | 第八張 SIRD slice（TVEDB `學2-3` / HEDB `學20-2`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-graudated-master-and-doctorate-thesis/` | 第九張 SIRD slice（TVEDB `學2-4` / HEDB `學20-3`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-continuing-education-and-exchange-students-statistics/` | 第十張 SIRD slice（TVEDB `學5` / HEDB `學8(上下)`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-joint-dual-degree-students-statistics/` | 第十一張 SIRD slice（TVEDB `學9、10` / HEDB `學6(上下)`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-international-university-cooperation/` | 第十二張 SIRD slice（TVEDB `學11` / HEDB `研8`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-study-situation-statistics/` | 第十三張 SIRD slice（TVEDB `學6、7、8` / HEDB `學9(上下)`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `student-sird-delay-graduation-statistics/` | 第十四張 SIRD slice（TVEDB `學4` / HEDB `學26`）的 reverse analysis、test design 與 acceptance evidence packet。 |
| `worklog.md` | Student migration kickoff 與盤點紀錄。 |
| `handoff.md` | Student migration 分支交接、下一步與 gate。 |
