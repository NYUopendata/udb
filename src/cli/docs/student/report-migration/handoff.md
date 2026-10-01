# Student Report Migration Handoff

Document metadata:
- Version: 1.23.0
- Status: active
- Last updated: 2026-10-01
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 1.22.0 / 2026-06-05: Closed `學16 / STAT_STUDENT_RETENTION_RATE_STATISTICS` with shared bootstrap acceptance, container run-dir override, and returned the next recommendation to accommodation source revalidation.
  - 1.21.0 / 2026-06-05: Landed the in-flight `學16 / STAT_STUDENT_RETENTION_RATE_STATISTICS` implementation, recorded the lookup-auth blocker, and changed the next recommendation to finish `學16` acceptance closeout before resuming accommodation source revalidation.
  - 1.20.0 / 2026-06-04: Closed `學2-1` / derived `學2-2` with shared bootstrap acceptance, `113/2` period convergence, and returned the next recommendation to accommodation source revalidation.
  - 1.19.0 / 2026-06-04: Landed the in-flight graduate shared-slice implementation for `學2-1`, added the graduate contract / packet, and changed the next recommendation to graduate acceptance closeout while keeping accommodation blocked on source revalidation.
  - 1.18.0 / 2026-06-04: Added graduate statistics `學2-1` / derived `學2-2` to the checklist, recorded the shared `FrmStatStudentStatistics` legacy importer analysis, and changed the next recommendation to the graduate shared slice while keeping accommodation blocked on source revalidation.
  - 1.17.0 / 2026-06-03: Revalidated `SIRD_ACCOMMODATION_STATUS` source ownership, pulled `校8/校9` back from direct implementation, and recorded that the discovered raw/stat derivatives align to `STAT_ACCOMMODATION_STATUS` rather than `FrmSirdAccommodationStatus`.
  - 1.16.0 / 2026-06-03: Promoted five reusable STAT guardrails into the shared SOP and STAT gates with explicit apply/skip semantics for `/new` continuity.
  - 1.15.0 / 2026-06-03: Closed `STAT_DROP_OUT_STUDENT_STATISTICS` with shared bootstrap acceptance, dual-period subtotal parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.14.0 / 2026-06-03: Closed `STAT_SUSPEND_STUDENT_STATISTICS` with shared bootstrap acceptance, derived university-summary parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.13.0 / 2026-06-02: Closed `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, school-level no-website parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.12.0 / 2026-06-02: Closed `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, `WEB_SITE='-'` parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.11.0 / 2026-06-02: Closed `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, restored `UNI-1085` rows, and returned the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.10.0 / 2026-06-02: Recorded the in-flight `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` JSON + local scratch MSSQL acceptance, exact `學12-1` normalization remediation, and changed the next recommendation to finish its shared-bootstrap closeout before moving on.
  - 1.9.0 / 2026-05-30: Closed `STAT_FOREIGN_STUDENT_STATISTICS` with normalized-workbook shared bootstrap acceptance and restored the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.8.1 / 2026-05-30: Recorded the in-flight `STAT_FOREIGN_STUDENT_STATISTICS` real-workbook JSON / local scratch MSSQL acceptance and changed the next recommendation to finish its closeout before moving to `SIRD_ACCOMMODATION_STATUS`.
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

## 2026-10-01 境外生架構修正與 SOP closeout

- 本輪完成 AR01～03 修正：移除跨角色公開 helper、Apply 產出 typed ruled rows、Shape 承擔展開、QueryService／唯讀 DTO 分離報表主檔 SQL。
- SOP architecture gate 放在實作填充後、完整 green／acceptance 前；既有泛型／介面內可行解直接實作，必要設計變更才提出 review，沒有 blanket static/private 規則。
- CLI 561／561、Python 39／39、build／Roslyn 通過。
- 真實 normalized corpus sequential JSON／本地隔離 MSSQL 重播：45378 source → 488766 rows；RPT_SEQ 0..488765，SEQ_RPT 488766；113 grouped buckets 的三方數值與完整逐列 parity 通過。
- production DDL／DB／DataTable／model 25 欄 type、length、nullable、order、audit shape 通過。驗收 DB IPWEB_FOREIGN_SOP_20261001；bootstrap 本地學校來源147，非舊輪149；sources/config/secrets不提交。
- reviewer 第一輪 P2 為預期數字混同歷史實績；以本輪 facts 刷新，舊430518／95保留為歷史。第二輪 review 與精確 commit reference 見 plan/reviews/migration-batch-closeout/。
- commit reference：`392ab8e8b7debefb44f0cf9ba3912a56593f196f`（實作／完整驗收）；共用 SOP 更新由本輪後續 docs commit 收尾。
- 不開始下一張 sheet；後續建議仍為 SIRD_ACCOMMODATION_STATUS 的校8／校9 source revalidation。


## Current State

Student migration 目前已完成二十二張 slices：

- `STAT_STUDENT_STATISTICS` / `學1-1`
- `StatGraduateStudent` / `SRC-STAT-P3 學2-1`（同 slice derive `StatUniversityGraduateStudent` / `學2-2`）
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
- `STAT_FOREIGN_STUDENT_STATISTICS` / `SRC-STAT-P3 學3-1~4`, `學3-5`, `學3-7`
- `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` / `SRC-STAT-P3 學12-1`
- `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` / `SRC-STAT-P3 學12-2`
- `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` / `SRC-STAT-P3 學12-3`
- `STAT_SUSPEND_STUDENT_STATISTICS` / `SRC-STAT-P2 學13`（同 slice derive `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS`）
- `STAT_DROP_OUT_STUDENT_STATISTICS` / `SRC-STAT-P2 學14`（同 slice derive `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS`）
- `STAT_STUDENT_RETENTION_RATE_STATISTICS` / `SRC-STUDB-1141205 學16`

校17 teacher teaching ratio 是 school / 課程網報表，已移至 `../../school/report-migration/`。

`student-migration-checklist.md` 已將 `STAT_STUDENT_STATISTICS`、`StatGraduateStudent`、`StudentInternshipInstitution`、`StudentInternshipSituation`、`MoePartTimeStudentAssistant`、`MoePartTimeStudentAssistantImplementation`、`MoePartTimeStudentAssistantAvgSalary`、`SirdParticipationStatisticscs`、`SirdCollegeGrandPeopleStatisticsAndDegreeInfo`、`SirdGraudatedMasterAndDoctorateThesis`、`SirdContinuingEducationAndExchangeStudentsStatistics`、`SirdJointDualDegreeStudentsStatistics`、`SirdInternationalUniversityCooperation`、`SirdStudySituationStatistics`、`SirdDelayGraduationStatistics`、`STAT_FOREIGN_STUDENT_STATISTICS`、`STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS`、`STAT_SYSTEM_REGISTRATION_RATE_STATISTICS`、`STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS`、`STAT_SUSPEND_STUDENT_STATISTICS`、`STAT_DROP_OUT_STUDENT_STATISTICS` 與 `STAT_STUDENT_RETENTION_RATE_STATISTICS` 標記為 `CLI_DONE`；伴隨的 `StatUniversityGraduateStudent`、`STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS` / `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS` rows 已註明為同 slice derive output。二十二張 slices 都以 production-equivalent acceptance DB sign-off 關閉。

目前 student board 沒有 in-flight implementation slice；最新 closeout slice 為 `學16 / StatStudentRetentionRateStatistics`。

最新 closeout slice facts：

- shared bootstrap acceptance DB：`IPWEB_STAT_STUDENT_RETENTION_RATE_IT`
- real-workbook replay：`147` source rows -> `301` committed rows，`issues=0`
- `139` distinct `UNIVERSITY_KEY`
- `1` distinct `RPT_MST_KEY` (`PERIOD-114-1`)
- `RPT_SEQ=0..300`
- `SEQ_RPT.NOW_VALUE=301`
- ordered write-plan / DB parity：passed

`學16` closeout 重點：

- command：`student-stat-student-retention-rate-statistics import`
- source：`SRC-STUDB-1141205 / 【學基庫】學生類_學16_1141205.xlsx / 學16.學士班以下就學穩定率`
- normalization：真實 workbook `147` rows / `301` candidate system rows
- business semantics：
  - `SEMESTER = "1"`
  - persisted `DATA_SOURCE = STUDB`
  - raw grouped headers 不直接由 reader ingestion，accepted path 是先 normalize 再 import
  - per-row expansion 只對 non-blank retention-rate systems 產生 output rows
- acceptance fix：
  - earlier local `UniversityLookupUnavailable / Login failed for user 'sa'` 不是 importer logic；
  - accepted path 是 shared bootstrap renderer 產生的 run-dir `appsettings.local.json`；
  - 以 container DB `IPWEB_STAT_STUDENT_RETENTION_RATE_IT` 重跑後，JSON / MSSQL replay 與 ordered parity 全數通過。

`SIRD_ACCOMMODATION_STATUS` 仍維持 source revalidation backlog：`FrmSirdAccommodationStatus` 需要 `學期`、`學生類別`、`申請學校宿舍人數(男/女)` 等 flat 欄位，並把每列展開成 `DORMITORY_TYPE=A/B/C/D` × `GENDER=Male/Female` 的 8 筆 target rows；但目前找到的統計處 `校8 `/`校9` raw workbook 與 `樞紐/第一階段/4.校務類` split derivatives 都只有 school-level aggregate shape，結構上對齊 `FrmStatAccommodationStatus` / `STAT_ACCOMMODATION_STATUS`。在找到真正的 SIRD source 前，`student-migration-checklist.md` 已把此 slice 降回 `SOURCE_NEEDS_CONFIRMATION`。

graduate family `學2-1` / derived `學2-2` 已正式完成 `CLI_DONE`。shared CLI `student-stat-student-statistics import` 現在已支援 graduate raw grouped-header 與 normalized flat workbook，會固定 `SEMESTER=2`，並把每列展成 `Graduate` / `MinorGraduate` / `DoubleMajorGraduate` × `Male/Female` 六筆 target rows；實際 closeout 則在 shared bootstrap acceptance DB `IPWEB_STAT_GRADUATE_STUDENT_IT` 完成。這張 slice 額外固定兩個 acceptance gotchas：

- repo-root stale `appsettings.local.json` 不是 accepted lookup source；closeout 必須使用 bootstrap run-dir override；
- workbook 雖然位於 114 年度 source folder，但實際 period lookup 要跟 sheet data 收斂到 `113/2=PERIOD-113-2`。

目前 local acceptance 相關狀態：

- bootstrap renderer 會在 temporary run dir 產生 `appsettings.local.json` connection override；任何 repo-local 或 temp-run secret 檔都必須保持 untracked，不可提交。
- bootstrap renderer 產生的 run-dir `appsettings.local.json` 才是 accepted lookup path；repo-root stale local override 會把 lookup 指到錯的 DB，不應再拿來做 closeout。
- `accounting-import-mssql` container 已重新初始化；最新 accepted student DB 為 `IPWEB_STAT_STUDENT_RETENTION_RATE_IT`，目前保留 `學16` closeout 結果：`301` rows、`RPT_SEQ=0..300`、`SEQ_RPT.NOW_VALUE=301`、`139` distinct `UNIVERSITY_KEY`、ordered parity=passed。
- `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` 的 local scratch acceptance DB `IPWEB_STAT_DEPT_REG_RATE_ACCEPTANCE_IT` 仍保留為過渡 evidence：它曾驗證 `7991` rows，但因 stale active-school coverage 漏掉 `UNIVERSITY_ID = 1085`，不再作為 closeout source of truth。
- 先前 foreign local scratch DB `IPWEB_STAT_FOREIGN_LOOKUP_IT` 只剩 compatibility evidence 角色：它曾驗證 raw workbook single-shot replay，但不再作為 closeout source of truth。
- shared bootstrap renderer 現在已支援 `SYS_RPT_MST` seed / verify / smoke，可直接供後續需要 `RPT_MST_KEY` lookup 的 slices 重用。
- `src/cli/tools/acceptance_db/university_seed.py` 已修補 openpyxl 生成 workbook 的 `/xl/...` worksheet target path parsing；local acceptance 目前額外用最小 `extra-school-list.xlsx` 補 `1148` / `1195` / `1R04` 三筆 school ids。
- 最新 `學14` acceptance 額外固定三個 slice-specific quirks：
  - raw materialized header widths 需對齊 `row1=23 / row2=26 / row3~5=28`，不能拿肉眼看到的 merged-cell 空白形狀當 `sourceHeaders`。
  - `學期間退學人數總計` / `學生自請退學小計` / `學校勒令退學小計` 只能作 arithmetic verification，不能落成 pseudo-row。
  - `DROPOUT_STATUS` 保留 legacy token `StudentInitiatedSuspend` / `UniversityOrderedSuspend`，且 local bootstrap 仍需把 university key prefix 對齊 `UNI-`。
- 上述近期重複出現的五類高風險規則，已正式提升到 `../../shared-workbook-normalization/migration-sop.md` 與 `stat-implementation-gates.md`；下一個 `/new` session 應逐條判定 `apply` 或 `skip`，而不是直接照抄前一張 slice。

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

最新 closeout slice 的 gate source of truth 是 `student-stat-student-retention-rate-statistics.contract.yaml` 與 `narratives/student-stat-student-retention-rate-statistics.md`：

- final gate：Production-equivalent acceptance DB sign-off completed
- source shape：`學16` 4-row grouped-header block，data row 自 row `5` 開始
- shared bootstrap replay：`147 -> 301`
- workbook semantics：single-period `114/1` replay、five-system expansion、blank-metric schools remain verification-only
- final acceptance DB：`IPWEB_STAT_STUDENT_RETENTION_RATE_IT`
- final parity：single-table ordered parity passed

## Recently Closed Slice

`學16 / StatStudentRetentionRateStatistics` 是最新一張已完成 closeout 的 slice：

- command：`student-stat-student-retention-rate-statistics import`
- normalized source：`學16` 一份 normalized workbook
- final acceptance：`301` rows、`139` distinct `UNIVERSITY_KEY`、`RPT_SEQ=0..300`、`SEQ_RPT.NOW_VALUE=301`
- legacy equivalence：shared bootstrap replay confirms `DATA_SOURCE=STUDB`、`SEMESTER=1`、五系統 expansion 與 blank-metric school skip semantics
- row parity：single-table persisted business columns與 JSON write plan ordered parity 通過

## Suggested Next Work

目前建議優先順序：

- `SIRD_ACCOMMODATION_STATUS` 繼續維持 source revalidation backlog，先找出真正符合 `FrmSirdAccommodationStatus` flat schema 的 source，再決定是否進 implementation。
- 其餘 `CLI_PENDING` / `SOURCE_NEEDS_CONFIRMATION` rows 可在 accommodation source ownership 釐清後，再依 checklist 重新排序。

理由：

- `學16` 已用 shared bootstrap container DB 關閉，當前沒有其他 in-flight implementation slice。
- graduate family 的 legacy entry、raw source ownership、shared importer implementation、shared bootstrap acceptance 與 `學2-2` derived parity 都已完成，不再是當前阻塞點。
- `校8` / `校9` 目前只對齊 school-level `STAT_ACCOMMODATION_STATUS`；如果 source ownership 沒先釐清，會直接把錯的 row grain 與欄位語意做進 CLI。
