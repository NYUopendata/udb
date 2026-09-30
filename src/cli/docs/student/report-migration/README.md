# Student Report Migration

Document metadata:
- Version: 1.21.0
- Status: active
- Last updated: 2026-06-04
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student/report-migration`
- Changelog:
  - 1.21.0 / 2026-06-04: Closed the graduate shared slice with shared bootstrap acceptance, `113/2` period convergence, and derived `學2-2` university parity; next recommendation returned to accommodation source revalidation.
  - 1.20.0 / 2026-06-04: Added the in-flight graduate shared-slice implementation, graduate contract / packet, and moved the next actionable recommendation from planning to acceptance closeout.
  - 1.19.0 / 2026-06-04: Added graduate statistics `學2-1` / derived `學2-2` to the checklist, documented the shared `FrmStatStudentStatistics` legacy importer behavior, and moved the next actionable recommendation to the graduate shared slice.
  - 1.18.0 / 2026-06-03: Revalidated `SIRD_ACCOMMODATION_STATUS` source ownership, removed the direct `校8/校9` implementation recommendation, and recorded that the discovered accommodation workbooks align to `STAT_ACCOMMODATION_STATUS`.
  - 1.17.0 / 2026-06-03: Promoted five reusable apply/skip guardrails into the shared SOP and STAT gates so `/new` sessions can continue without relying only on recent packet memory.
  - 1.16.0 / 2026-06-03: Closed `STAT_DROP_OUT_STUDENT_STATISTICS` with shared bootstrap acceptance, dual-period semantic parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.15.0 / 2026-06-03: Closed `STAT_SUSPEND_STUDENT_STATISTICS` with shared bootstrap acceptance, dual-table detail/summary parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.14.0 / 2026-06-02: Closed `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, school-level no-website parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.13.0 / 2026-06-02: Closed `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, `WEB_SITE='-'` parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.12.0 / 2026-06-02: Closed `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, restored `UNI-1085` rows, and returned the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.11.0 / 2026-06-02: Added the in-flight `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` packet, advanced `學12-1` to `CLI_IMPLEMENTED` + `JSON_ACCEPTED` + `LOCAL_MSSQL_ACCEPTED`, and changed the next recommendation to finish its shared-bootstrap closeout.
  - 1.10.0 / 2026-05-30: Closed `STAT_FOREIGN_STUDENT_STATISTICS` with normalized-workbook shared bootstrap acceptance and restored the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.9.1 / 2026-05-30: Added the in-flight `STAT_FOREIGN_STUDENT_STATISTICS` packet and recorded that foreign closeout remains outside the fourteen `CLI_DONE` slices until shared bootstrap sign-off.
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

目前已完成二十一張 student CLI slices：

1. `STAT_STUDENT_STATISTICS` / `學1-1`
2. `StatGraduateStudent` / `SRC-STAT-P3 學2-1`（同 slice derive `StatUniversityGraduateStudent` / `學2-2`）
3. `StudentInternshipInstitution` / `學21`
4. `StudentInternshipSituation` / `學20`
5. `MoePartTimeStudentAssistant` / `學17`
6. `MoePartTimeStudentAssistantImplementation` / `學18`
7. `MoePartTimeStudentAssistantAvgSalary` / `學19`
8. `SirdParticipationStatisticscs` / `TVEDB 學15` + `HEDB 學19`
9. `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` / `TVEDB 學2-3` + `HEDB 學20-2`
10. `SirdGraudatedMasterAndDoctorateThesis` / `TVEDB 學2-4` + `HEDB 學20-3`
11. `SirdContinuingEducationAndExchangeStudentsStatistics` / `TVEDB 學5` + `HEDB 學8(上下)`
12. `SirdJointDualDegreeStudentsStatistics` / `TVEDB 學9、10` + `HEDB 學6(上下)`
13. `SirdInternationalUniversityCooperation` / `TVEDB 學11` + `HEDB 研8`
14. `SirdStudySituationStatistics` / `TVEDB 學6、7、8` + `HEDB 學9(上下)`
15. `SirdDelayGraduationStatistics` / `TVEDB 學4` + `HEDB 學26`
16. `STAT_FOREIGN_STUDENT_STATISTICS` / `SRC-STAT-P3 學3-1~4`, `學3-5`, `學3-7`
17. `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` / `SRC-STAT-P3 學12-1`
18. `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` / `SRC-STAT-P3 學12-2`
19. `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` / `SRC-STAT-P3 學12-3`
20. `STAT_SUSPEND_STUDENT_STATISTICS` / `SRC-STAT-P2 學13`（同 slice derive `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS`）
21. `STAT_DROP_OUT_STUDENT_STATISTICS` / `SRC-STAT-P2 學14`（同 slice derive `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS`）

二十一張 slices 都已完成 contract、Python normalization、JSON/MSSQL acceptance 與 legacy equivalence review；最終 gate 均以 production-equivalent acceptance DB sign-off 關閉。最新 closeout slice `學2-1` / derived `學2-2` 額外鎖住 shared bootstrap `IPWEB_STAT_GRADUATE_STUDENT_IT`、detail `51636` rows、`RPT_SEQ=0..51635`、`SEQ_RPT.NOW_VALUE=51636`、`148` distinct `UNIVERSITY_KEY`、`3757` distinct `(UNIVERSITY_KEY, DEPARTMENT_ID)`，以及 derived `學2-2` `D_6..D_14` ordered parity。

目前 student board 沒有 in-flight implementation slice。graduate shared slice `StatGraduateStudent` / derived `StatUniversityGraduateStudent`（`學2-1` / `學2-2`）已完成 shared importer implementation 與 acceptance closeout：真實 `學2-1` workbook normalization 成功（`8606` rows），bootstrap run-dir lookup override 修正了 earlier stale local config，period seed 也跟 sheet data 收斂到 `113/2=PERIOD-113-2`，最後同 slice 關閉 raw-table replay 與 derived `學2-2` university parity。

`SIRD_ACCOMMODATION_STATUS` 目前回到 source revalidation：原本 first-pass 指向的統計處 `校8 `/`校9` raw workbook 與 split derivatives 已證明對齊 `STAT_ACCOMMODATION_STATUS` 的 school-level aggregate shape，而不是 `FrmSirdAccommodationStatus` 需要的 flat `學期` + `學生類別` + male/female applicant schema。在真正來源確認前，不建議直接開工這張 slice。

`StatGraduateStudent` / derived `StatUniversityGraduateStudent` 已補回 checklist 並正式關閉。reverse analysis 顯示 `學2-1` 與 `學1-1` 共用 legacy `FrmStatStudentStatistics` importer；`FileName.Contains("畢業生")` 會切到 graduate mode，把 `Graduate` / `MinorGraduate` / `DoubleMajorGraduate` rows 寫進同一張 `STAT_STUDENT_STATISTICS` raw table。raw `SRC-STAT-P3` workbook 沒有 `學2-2` worksheet，`學2-2` 是同一批 graduate rows 的 university-level view，不是第二份 raw source；這個 same-slice boundary 也已在 acceptance closeout 中被驗證。

## Reading Order

1. `../../shared-workbook-normalization/migration-sop.md`
   - 先讀共用 workbook normalization / CLI migration SOP。
2. `handoff.md`
   - 先接手最新 closeout 與目前 acceptance DB 狀態。
3. `student-migration-checklist.md`
   - 讀取 student 表冊、legacy entry point、target ERD DDL、156/OpenInfo source candidate 與 migration gate。
4. 確認當前 migration
   - 以 `handoff.md` 的 next-step recommendation 與 checklist status 交叉確認；目前較可執行的下一步是 `SIRD_ACCOMMODATION_STATUS` source revalidation，而不是直接把 `校8` / `校9` 當成實作入口。
5. `stat-implementation-gates.md`
   - 讀取統計處第一張 slice 的 implementation steps，以及後續 `學12-*` / `學13` / `學14` 提煉出的 reusable apply/skip guardrails。
6. `worklog.md`
   - 讀取 student 初始盤點、候選表冊與未決事項。

## Current Artifacts

| File | Purpose |
| --- | --- |
| `student-migration-checklist.md` | Student 表冊 migration checklist：ImportExcel entry、source candidate、ERD DDL、狀態與 gate。 |
| `stat-implementation-gates.md` | 統計處第一張 slice 的 contract-driven implementation steps，外加後續 STAT slices 共通的 apply/skip guardrails。 |
| `stat-student-statistics/` | 第一張 STAT slice 的 reverse analysis、test design 與 acceptance evidence packet。 |
| `stat-graduate-student-statistics/` | graduate shared slice（`學2-1` + derived `學2-2`）的 acceptance packet；記錄 shared importer 邊界、`113/2` period seed、shared bootstrap closeout與 derived university parity。 |
| `stat-foreign-student-statistics/` | 第十五張 STAT slice（`學3-1~4`, `學3-5`, `學3-7`）的 reverse analysis、test design 與 production-equivalent acceptance evidence packet。 |
| `stat-department-registration-rate-statistics/` | 第十六張 STAT slice（`學12-1`）的 reverse analysis、test design 與 production-equivalent acceptance evidence packet。 |
| `stat-system-registration-rate-statistics/` | 第十七張 STAT slice（`學12-2`）的 reverse analysis、test design 與 production-equivalent acceptance evidence packet。 |
| `stat-university-registration-rate-statistics/` | 第十八張 STAT slice（`學12-3`）的 reverse analysis、test design 與 production-equivalent acceptance evidence packet。 |
| `stat-suspend-student-statistics/` | 第十九張 STAT slice（`學13`）的 reverse analysis、test design 與 production-equivalent acceptance evidence packet。 |
| `stat-drop-out-student-statistics/` | 第二十張 STAT slice（`學14`）的 reverse analysis、test design 與 production-equivalent acceptance evidence packet。 |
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
