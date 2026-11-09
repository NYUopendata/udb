# Student Migration Checklist

2026-11-04補充：當期HE-S22高教學10-2標準明細已修正並正式補匯，見[驗收與交接](student-internship-institution/current-details-20261104.md)。原CLI_DONE不代表所有新來源格式均已驗證。


Document metadata:
- Version: 1.41.0
- Status: active
- Last updated: 2026-10-02
- Owner: Student report CLI migration
- Scope: `src/cli/docs/student/report-migration`
- Changelog:
  - 1.41.0 / 2026-10-02: All twenty-six student role/helper audits closed; suspension implementation 2f2e44c73; formal references remain deferred.
  - 1.40.0 / 2026-10-02: STUDB student statistics role closeout; twenty-five reviewed, one pending; implementation 022ff3481.
  - 1.39.0 / 2026-10-02: STUDB dropout role closeout; twenty-four reviewed, two pending; implementation a6377a653.
  - 1.38.0 / 2026-10-02: STAT foreign role closeout; twenty-three reviewed, three pending; implementation d4264e80c.
  - 1.37.0 / 2026-10-02: STAT accommodation role closeout; twenty-two reviewed, four pending; implementation 8ca4b59f6.
  - 1.36.0 / 2026-10-02: Assistance role closeout; twenty-one reviewed, five pending; implementation 261525888.
  - 1.35.0 / 2026-10-02: Registration three-pipeline role closeout; twenty reviewed, six pending; implementation 39b829983.
  - 1.34.0 / 2026-10-02: Four existing SIRD role closeout; seventeen reviewed, nine pending; implementation f10f9a836.
  - 1.33.0 / 2026-10-02: Internship two-pipeline role closeout; thirteen reviewed, thirteen pending; implementation b79782099.
  - 1.32.0 / 2026-10-02: Thesis role closeout; eleven reviewed, fifteen pending; implementation 2efed104a.
  - 1.31.0 / 2026-10-02: SIRD three-pipeline role closeout; ten reviewed, sixteen pending; implementation 9c28cd398.
  - 1.30.0 / 2026-10-01: MOE assistant three-pipeline role closeout; seven reviewed, nineteen pending; implementation 97897847b.
  - 1.29.0 / 2026-10-01: STAT suspension/dropout role closeout; four pipelines reviewed, twenty-two pending; next MOE assistant family.
  - 1.25.0 / 2026-10-01: In-student seven-role migration and 147-to-2352 full source acceptance; no pending in-scope student importer remains.
  - 1.24.0 / 2026-10-01: Canonical dropout migration accepts user-approved header typo and supersedes broken alternate; full source/DB parity with simulated HEIP reference.
  - 1.23.0 / 2026-10-01: STUDB suspension full source and rollback acceptance pass with authorized simulated SYS_HEIP degree reference; formal NOT_RUN.
  - 1.22.0 / 2026-10-01: STAT accommodation implementation and source parity pass with explicitly authorized simulated CITY; real reference acceptance remains NOT_RUN.
  - 1.21.0 / 2026-10-01: Closed assistance TVEDB113/1 scope; user excluded four SIRD migrations and superseded SIRD accommodation with STAT accommodation; next serial SOP target STAT_ACCOMMODATION_STATUS.
  - 1.20.0 / 2026-10-01: Added the post-implementation architecture gate and foreign-student FAIL review; prior data-acceptance records remain historical evidence.
  - 1.19.0 / 2026-06-04: Closed `學2-1` / derived `學2-2` with shared bootstrap acceptance, `113/2` period convergence, and university-level derived parity.
  - 1.18.0 / 2026-06-04: Landed the in-flight graduate shared-slice implementation for `學2-1`, added the graduate contract / packet, and advanced `學2-1` + derived `學2-2` from pure planning to `CLI_IMPLEMENTED` with acceptance closeout still pending.
  - 1.17.0 / 2026-06-04: Added `學2-1` / derived `學2-2` graduate statistics rows, documented the shared `FrmStatStudentStatistics` legacy importer, and changed the next actionable recommendation from blocked accommodation revalidation to the graduate shared slice.
  - 1.16.0 / 2026-06-03: Revalidated `SIRD_ACCOMMODATION_STATUS` source ownership, downgraded the first-pass `校8/校9` mapping to `SOURCE_NEEDS_CONFIRMATION`, and recorded that the discovered raw/stat derivatives align to `STAT_ACCOMMODATION_STATUS`.
  - 1.15.0 / 2026-06-03: Closed `STAT_DROP_OUT_STUDENT_STATISTICS`, marked its companion university summary row as same-slice derived output, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.14.0 / 2026-06-03: Closed `STAT_SUSPEND_STUDENT_STATISTICS`, marked its companion university summary row as same-slice derived output, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.13.0 / 2026-06-02: Closed `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, school-level no-website parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.12.0 / 2026-06-02: Closed `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, `WEB_SITE='-'` parity, and kept the next recommendation at `SIRD_ACCOMMODATION_STATUS`.
  - 1.11.0 / 2026-06-02: Closed `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, restored `UNI-1085` rows, and advanced the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.10.0 / 2026-06-02: Advanced `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` to `CLI_IMPLEMENTED`, `JSON_ACCEPTED`, and `LOCAL_MSSQL_ACCEPTED` after real-workbook normalization plus local scratch target-table replay; shared-bootstrap closeout remains pending.
  - 1.9.0 / 2026-05-30: Closed `STAT_FOREIGN_STUDENT_STATISTICS` with normalized-workbook shared bootstrap acceptance and advanced the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.8.1 / 2026-05-30: Advanced `STAT_FOREIGN_STUDENT_STATISTICS` to `CLI_IMPLEMENTED`, `JSON_ACCEPTED`, and `LOCAL_MSSQL_ACCEPTED` while keeping shared bootstrap closeout pending.
  - 1.8.0 / 2026-05-30: Closed `SirdDelayGraduationStatistics` and advanced the next recommendation to `SIRD_ACCOMMODATION_STATUS`.
  - 1.7.0 / 2026-05-29: Closed `SirdStudySituationStatistics` and advanced the next recommendation to `SIRD_DELAY_GRADUATION_STATISTICS`.
  - 1.6.0 / 2026-05-28: Closed `SirdInternationalUniversityCooperation` and advanced the next recommendation to `SIRD_STUDY_SITUATION_STATISTICS`.
  - 1.5.0 / 2026-05-28: Closed `SirdJointDualDegreeStudentsStatistics` and advanced the next recommendation to `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION`.
  - 1.4.0 / 2026-05-28: Closed `SirdContinuingEducationAndExchangeStudentsStatistics` and advanced the next recommendation to `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS`.
  - 1.3.0 / 2026-05-27: Closed `SirdGraudatedMasterAndDoctorateThesis` and advanced the next recommendation to `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS`.
  - 1.2.0 / 2026-05-27: Closed `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` and advanced the next recommendation to `SirdGraudatedMasterAndDoctorateThesis`.
  - 1.1.0 / 2026-05-27: Closed `SirdParticipationStatisticscs` and advanced the next recommendation to `SirdCollegeGrandPeopleStatisticsAndDegreeInfo`.
  - 1.0.0 / 2026-05-27: Closed `學19 / MoePartTimeStudentAssistantAvgSalary` and advanced the next recommendation to `SirdParticipationStatisticscs`.
  - 0.9.0 / 2026-05-27: Closed `學18 / MoePartTimeStudentAssistantImplementation` and advanced the next recommendation to `學19 / MoePartTimeStudentAssistantAvgSalary`.
  - 0.8.0 / 2026-05-26: Closed `學17 / MoePartTimeStudentAssistant` and advanced the next recommendation to `學18 / MoePartTimeStudentAssistantImplementation`.
  - 0.7.0 / 2026-05-26: Closed `學20 / StudentInternshipSituation` and advanced the next recommendation to `學17 / MoePartTimeStudentAssistant`.
  - 0.6.0 / 2026-05-26: Closed `學21 / StudentInternshipInstitution` and moved the next recommendation to `學20 / StudentInternshipSituation`.
  - 0.5.0 / 2026-05-26: Recorded the `學1-1` Python normalization remediation so the first STAT slice now follows the shared normalized-workbook SOP.
  - 0.4.0 / 2026-05-25: Closed the first STAT slice as `CLI_DONE` with production-equivalent acceptance DB sign-off.
  - 0.3.0 / 2026-05-22: Added implemented first STAT slice packet link and status for `STAT_STUDENT_STATISTICS`.
  - 0.2.0 / 2026-05-22: Linked STAT implementation gates as the execution companion for the first statistics-office slice.
  - 0.1.0 / 2026-05-21: Inventoried student ImportExcel entry points, 156/OpenInfo source candidates, and ERD `CREATE TABLE` DDL paths.

## 目前狀態：26／26 完成（2026-10-02）

本輪學生 Role／Helper 審查與修正已全部完成：26 pipelines／182 stages，EF01／SH01／SH02／HP01 已結案，無剩餘 in-scope 架構填充待辦。原36 legacy入口的30 CLI_DONE／4使用者排除／2被取代不變；既有CLI_DONE與本輪角色驗收分別追蹤。下方較早批次的進度數字及下一步為當時紀錄，以本節及[審查板](stage-role-audit-2026-10-01/audit-board.md)為準。

最後休學實作 `2f2e44c73e2d90914b2dad2ef7dfc92c31c30fc0`：contract0.3、27 successfully compiled（15 Assert red／12 controls）、兩既有檔最小修正 Year 歸 Rules 第一 private invariant／Shape 真1:1八counts及三key容量／private wide checked sequence；原CLI positive文法、signed counts、readonly HEIP及counts-before-lookup不改。fresh Roslyn三project compile0、37 pipelines／259 bindings（學生26／182、會計control10／70及師生比校務control1／7）、Pure query0、四合法1:1 Shape保留。獨立 design／architecture／final PASS；CLI1528／Python174／build0warning0error；原631×13 lexical、完整JSON631／兩輪DB1262、全17schema/model/DataTable/probe／8buckets／1893來源小計／SEQ及7actualnegative三hash回滾、149schools／8simHEIP／完整reference schema復原 PASS。見[休學證據](stage-role-audit-2026-10-01/studb-suspension/)及[全體架構圖](stage-role-audit-2026-10-01/)。

剩餘驗收：正式 CITY／HEIP等reference及建置SQL到位後，在新隔離DB用同一來源全欄重播；助學HEDB真實來源仍待提供。這些保持 NOT_RUN／deferred，已授權模擬資料不升格為正式驗收。Linux完整legacy .NET Framework沿既有COE未跑，不宣稱遠端CI或production驗收；temp不提交、未push。

## 歷史批次紀錄

## 2026-10-02 學20／21實習主明細職責修正驗收

實作commit `b79782099d4141459a8578c4f13d90b1ae3c9135`：contract1.2.0、96 compiled red（25 assertionfails／71controls）、Rules來源具名metrics及原business Id／Shape主1+權益8或主1+人次10+工時5／Prepare純技術連結、privateparser／family readonly QueryDTO。學20共享structurederror正確轉型，工時decimal10,2容量、5checkedoffset及所有DataTables在Bulk前完成；學21僅target科系名17NFKC，保Rules原name/SHA/Id。FreshRoslyn26／182、3compilations0errors、wrapper6→4；獨立design／architecture／oracle／final review PASS。CLI1058／Python125／build0w0e；四source全lexical／JSON及兩輪五DB13362／106896／5922／59220／29610，全15／10／13／10／9欄、originalId／parent／numericbuckets／SEQunchanged，actual第二權益／第二人次／第三工時共同rollback與missing校／學制failstop、完整reference restore及live11snapshot bytes一致。

[本批證據](stage-role-audit-2026-10-01/internship/)；本輪13 pipeline PASS、13 PENDING。wrapper4候選為College合法1:1已PASS＋registration3待審。下一其餘SIRD四份（進修交換／雙聯／就學／延畢），再STAT／STUDB與助學。四排除與兩取代維持，正式reference／CITY／HEIP建置SQL與助學HEDB来源仍deferred。

## 2026-10-02 碩博士論文主明細職責修正驗收

實作commit `2efed104a1a3c4fc3e15dffa98d0c386c6de47f7`：contract1.1.0、47 compiled red（13 assertionfails／34controls）、Rules保留13具名來源metrics、Shape主1／明細13及ParentIndex，Prepare僅技術projection；private parser／readonly QueryDTO保留name-first同connection SQL，decimal10,3與乘100溢位回原欄位failure，兩checked offsets及兩DataTables在Bulk前完成。Fresh Roslyn26／182 semantic0errors、wrapper7→6；design／architecture／oracle／final review PASS。CLI996／Python116／build0；真實3667／949全部JSON exact、兩輪主9232／明細120016／SEQ129248，全16／7欄、13桶與父子keys，actual第二Bulk共同回滾／missing school與system零寫入、reference還原及完整快照hash通過。

[本批證據](stage-role-audit-2026-10-01/thesis/)；本輪11 pipeline PASS、15 PENDING。wrapper6候選中College合法1:1已PASS，餘registration3／Internship2待審。下一學20／21實習父子表，再其餘SIRD／STAT／STUDB。四排除與兩取代維持；正式reference、CITY／HEIP建置SQL與助學HEDB來源仍deferred。

## 2026-10-02 SIRD參與統計／國際合作／院系學位職責修正驗收

實作commit `9c28cd398590baff6a5d4463ba5244856c4ca47b`：Rules來源粒度／Shape原四列，College保留合法1:1兩性同列；三public parser收回stage，readonly QueryDTO保留原SQL與同connection fallback，原MAXoffset加checked，nullable對齊DDL。院系三name欄限定NFKC，原來源lexical不改，beforeDB文字loss42cell與afterNFKC4／33／7各自留證。48 compiled red（25 assertionfails／23controls），fresh Roslyn26／182 semantic0errors；design／architecture／oracle／final review全PASS。完整CLI963／Python109／build0warning0error；真實六來源兩輪DB6872／17648／18202，全19／14／19欄及SEQ6872／17648／0、actualBulk rollback／缺校零寫入全快照hash相同。

[本批證據](stage-role-audit-2026-10-01/sird-source/)；本輪10 pipeline PASS、16 PENDING。wrapper掃描7候選中College1:1已核PASS，餘6逐項核，不能用wrapper總數取代角色判定。下一碩博士論文，再學20／21實習父子表，之後其餘SIRD／STAT／STUDB；四排除與兩取代維持。正式reference、CITY／HEIP建置SQL與助學HEDB來源仍deferred。

## 2026-10-01 MOE 學17／18／19 職責修正驗收

實作commit `97897847ba8b18c08d764f245782e6778202734d`：contract1.1.0、62 compiled red（17失敗／45controls）、Rules來源粒度／Shape2／5／12、private parser，金額工時精度上界、checked RPT_SEQ及nullable COUNT。fresh Roslyn26／182、semantic0errors、wrapper12→9；獨立架構／oracle／final review PASS。CLI890／Python96／build0；六來源全欄與兩輪DB588／1470／40608、SEQ、實際Bulk共同回滾／缺學校零寫入PASS。見[本批證據](stage-role-audit-2026-10-01/moe-assistant/)。本輪7 pipeline PASS、19 PENDING；下一SIRD參與統計／國際合作／院系學位，1:1 Shape須按語意判定，不把wrapper候選直接當錯。正式reference、CITY／HEIP／助學HEDB deferred不變。

## 2026-10-01 既有學生 stage 職責重審（當時進行中，現已結案）

使用者授權第3項及剩餘全部學生報表審查修正。已掃26 pipelines／182 bindings；EF01首批20 query stage Pure→Effect，query／construct／型別接線不變。contract/QA先PASS、20validred6controls、fullsource只attribute差異、freshsemantic0errors且queryInPure=0。SH01／SH02／HP01仍open，16wrapper須逐family審／修，不能宣稱全role完成；既有CLI_DONE只表示原遷移及驗收狀態。正式reference/HEDB來源deferred保持。見[審查板](stage-role-audit-2026-10-01/)。

## 2026-10-01 STUDB在學生完整驗收

147校原12cells exact、僅校碼header rename、Year114metadata；固定八legacycodes無degreequery，Apply schoolDTO與numeric、Shape school-major八rows含零。31validred後fill，freshRoslyn9checks先PASS再CLI706含analyzer／Python82／build0error；JSON1176／DB兩輪2352、13欄／8桶／1062zerorows／keys/SEQ／actualBulk回滾PASS。[packet](studb-student-statistics/)。本輪149school seed涵蓋147source，actualkeys oracle；正式SQL到位另建DB重播。

## 2026-10-01 STUDB退學使用者裁定與完整驗收

原退學sheet總欄寫休學，使用者採認表頭誤植；literal與SHA保存、canonical header rename、原633×13cells不變。broken FrmStudbChineseDegreeDropOutStatus由完整八項canonical承接，非duplicate等價宣稱。

新七stage／重用既有HEIP readonlyport／singleplan、strict8counts、YEAR113 metadata、17DDL；24cases validred後填充，Roslyn9checksPASS才fullCLI666 core另analyzer9／Python78／build0error。真實633→JSON633→兩次DB1266、17欄／8桶／1899subtotal／sequence1266、actualfailedBulk兩者rollbackPASS。初次seed缺1148在581列零寫入，source-derived146校school-list补本批union149學校。degree8fixture使用者授權simulated，正式NOT_RUN。[packet](studb-dropout-status/)及[正式重播](studb-dropout-status/real-reference-replay.md)。

## Purpose

本 checklist 用來追蹤 student 系列表冊從 legacy `ImportExcel` WinForms / command handler migration 到 CLI pipeline 的待辦狀態。列入範圍以 `ImportExcel/Procedure.cs` 的 `OpenData.Student` 常數、`ImportExcel/OpenData/Student` 表單、`ImportExcel/OpenDataInputModel/Student` command handler 為準；`SIRD_ACCOMMODATION_STATUS` 與 `SIRD_ASSISTANCES_FOR_STUDENT` 雖位於 legacy `OpenData/School` 目錄，但 procedure 歸在 student family，因此列入並標註 legacy folder quirk。

統計處 slice 的執行步驟與自檢 gate 由 companion 文件 [`stat-implementation-gates.md`](stat-implementation-gates.md) 驅動；本 checklist 提供該文件所需的表冊 inventory、來源候選與 ERD DDL link。

## Status Legend

| Status | Meaning |
| --- | --- |
| `INVENTORIED` | 已找到 legacy entry point 與 target table。 |
| `SOURCE_CANDIDATE_FOUND` | 已在 156/OpenInfo 掃到候選 workbook / sheet，仍需逐欄 reverse analysis。 |
| `SOURCE_NEEDS_CONFIRMATION` | 尚未在第一輪來源掃描中明確對上 sheet。 |
| `ERD_READY` | repo ERD 已有 target table 的 `CREATE TABLE` DDL，可作為 acceptance DB schema source。 |
| `CLI_PENDING` | 尚未建立 student CLI slice。 |
| `CLI_IMPLEMENTED` | CLI command / packet / contract 已建立，但 closeout gate 尚未全數關閉。 |
| `JSON_ACCEPTED` | 真實 workbook JSON replay 已通過。 |
| `LOCAL_MSSQL_ACCEPTED` | 真實 workbook 已在 local scratch MSSQL DB 驗證通過，但尚未升格為 shared bootstrap acceptance DB sign-off。 |
| `OUT_OF_SCOPE` | 使用者明示不migration，保留legacy inventory，不計CLI待辦。 |
| `SUPERSEDED_BY_CANONICAL_DROPOUT` | 使用者批准broken退學入口由完整八項canonical承接；非duplicate等價聲稱。 |
| `SUPERSEDED_BY_STAT` | 住宿改採STAT來源，原SIRD路徑退出；新STAT row另走完整SOP。 |
| `CLI_DONE_REFERENCE_SIMULATED` | 完成本批架構／來源JSON/MSSQL／review／commit；reference為使用者明示模擬，正式代碼驗收NOT_RUN，後續新庫正式SQL重播。 |
| `CLI_DONE` | 已完成 contract、normalization、JSON/MSSQL acceptance、closeout docs 與 next-slice handoff。 |

## 156/OpenInfo Source Catalog

| Source ID | Workbook | Candidate sheets |
| --- | --- | --- |
| `SRC-STAT-P2` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART2_114學年公開指標資料_(休退學).xlsx` | `學13`, `學14` |
| `SRC-STAT-P3` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` | `學1-1`, `學2-1`, `學3-1~4`, `學3-5`, `學3-7`, `學12-1`, `學12-2`, `學12-3`, `註冊率調整規則`, `校8`, `校9` |
| `SRC-STUDB-1141205` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/學基庫/114.12.01第2次/【學基庫】學生類_學16_1141205.xlsx` | `學16.學士班以下就學穩定率`, `休學(全)`, `退學(全)`, `114在學生` |
| `SRC-TVEDB-STUDENT-1141201` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/技專/學生類.xlsx` | `學2-1(大漢也要匯)`, `學2-3(大漢也要匯)`, `學2-4`, `學4`, `學5`, `學6、7、8`, `學9、10`, `學11`, `學15` |
| `SRC-HEDB-STUDENT-1141201` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/雙方校庫/114.12.01第3次提供/校庫/114【校庫】學生類.xlsx` | `學20-2(含停辦)`, `學20-3`, `學26`, `學8(上下)`, `學9(上下)`, `學6(上下)`, `研8`, `學19`, `(X)學10`, `(X)學10-2` |
| `SRC-HEDB-ASSISTANT-17` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/(1階)【學17】兼任助理-4.xlsx` | `學17` |
| `SRC-HEDB-ASSISTANT-18-19` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/(1階)【學18、學19】兼任助理-3.xlsx` | `學18`, `學19` |
| `SRC-TVEDB-ASSISTANT-17-19` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/技職司/(1階)原始資料(不用匯)/(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx` | `學17`, `學18`, `學19` |
| `SRC-HEDB-INTERNSHIP-20-21` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/高教司/1141216更新學20數據/(1階)學20、學21.學生實習(高教)(1141215).xlsx` | `學20`, `學21` |
| `SRC-TVEDB-INTERNSHIP-20-21` | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/技職司/(1階)原始資料(不用匯)/(1階)學20、學21.學生實習(技職冠華)-回填.xlsx` | `學20`, `學21` |

## Checklist

### STAT / STUDB

| Report / legacy entry | Target table DDL | Source candidate | Status / next gate |
| --- | --- | --- | --- |
| `STAT_STUDENT_STATISTICS` / [`FrmStatStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs) | [STAT_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_STUDENT_STATISTICS.md) | `SRC-STAT-P3` / `學1-1` | `CLI_DONE`; first STAT slice packet [`stat-student-statistics/`](stat-student-statistics/) has completed Python normalization from the 156 raw multi-sheet workbook, normalized-workbook JSON replay, container MSSQL acceptance, artifact/DB parity baseline, and production-equivalent acceptance DB sign-off. |
| `StatGraduateStudent` / [`FrmStatStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs) | [STAT_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_STUDENT_STATISTICS.md), [OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW](../../../../../Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW.md) | `SRC-STAT-P3` / `學2-1` | `CLI_DONE`; shared CLI `student-stat-student-statistics import` accepts raw grouped `學2-1` and normalized flat graduate workbooks, defaults `SEMESTER=2`, expands `Graduate` / `MinorGraduate` / `DoubleMajorGraduate` six-row output, and is bound by contract [`student-stat-graduate-student-statistics.contract.yaml`](../../contracts/student-stat-graduate-student-statistics.contract.yaml) plus packet [`stat-graduate-student-statistics/`](stat-graduate-student-statistics/). Shared bootstrap acceptance DB `IPWEB_STAT_GRADUATE_STUDENT_IT` closes the slice with `8606 -> 51636` rows, `RPT_SEQ=0..51635`, `SEQ_RPT.NOW_VALUE=51636`, `148` distinct `UNIVERSITY_KEY`, `3757` distinct `(UNIVERSITY_KEY, DEPARTMENT_ID)`, and exact `(STATUS, GENDER)` parity. |
| `StatUniversityGraduateStudent` / [`FrmStatStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs) | [STAT_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_STUDENT_STATISTICS.md), [OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW](../../../../../Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW.md) | same shared raw slice as `SRC-STAT-P3` / `學2-1`; no standalone `學2-2` sheet in the raw workbook | `CLI_DONE`; no dedicated legacy importer. `學2-2` is the university-level projection over the same `STAT_STUDENT_STATISTICS` graduate rows loaded from `學2-1`, and same-slice closeout verifies derived `D_6..D_14` parity with `0` mismatches across `148` universities. |
| `STAT_FOREIGN_STUDENT_STATISTICS` / [`FrmStatForeignStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatForeignStudentStatistics.cs) | [STAT_FOREIGN_STUDENT_STATISTICS/HEIP](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_FOREIGN_STUDENT_STATISTICS.md), [STAT_FOREIGN_STUDENT_STATISTICS/IP](../../../../../Docs/ERD/IP_114_PRODUCTION/tables/STAT_FOREIGN_STUDENT_STATISTICS.md) | `SRC-STAT-P3` / `學3-1~4`, `學3-5`, `學3-7` | `CLI_DONE`; slice packet [`stat-foreign-student-statistics/`](stat-foreign-student-statistics/) 與 contract [`student-stat-foreign-student-statistics.contract.yaml`](../../contracts/student-stat-foreign-student-statistics.contract.yaml) 已完成 normalized-workbook SOP、shared bootstrap acceptance DB `IPWEB_FOREIGN_SOP_20261001`、`488766` committed rows、`RPT_SEQ=0..488765`、`SEQ_RPT.NOW_VALUE=488766`，並鎖住 production-DDL `RPT_SEQ` continuity fix。 **2026-10-01：新架構 gate 修正後 `PASS`**；見 [架構 review](stat-foreign-student-statistics/architecture-review.md)。`CLI_DONE` 為既有資料驗收標記，AR01～03 已實作修正並關閉；本輪隔離 MSSQL 完整重播、488766 筆逐列及 113 buckets 三方數值 parity 已通過，見 slice acceptance-evidence。 |
| `STAT_ACCOMMODATION_STATUS` / [`FrmStatAccommodationStatus`](../../../../../ImportExcel/OpenData/School/FrmStatAccommodationStatus.cs) | [STAT_ACCOMMODATION_STATUS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_ACCOMMODATION_STATUS.md) | SRC-STAT-P3 / 校8、校9；使用者採認STAT數據 | `CLI_DONE_REFERENCE_SIMULATED`; 校8/校9共329→329，兩輪658，21欄與43桶全parity、Roslyn／CLI618／Python70 PASS，final review PASS。CITY為使用者授權SIMCITY模擬，正式reference NOT_RUN；見[住宿packet](stat-accommodation-status/acceptance-evidence.md)。 |
| `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` / [`FrmStatDepartmentRegistrationRateStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatDepartmentRegistrationRateStatistics.cs), [`BatchInsertRowCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/SataDepartmentRegistrationRate/Command/BatchInsertRowCommand.cs) | [STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS.md) | `SRC-STAT-P3` / `學12-1`, `註冊率調整規則` | `CLI_DONE`; packet [`stat-department-registration-rate-statistics/`](stat-department-registration-rate-statistics/) 與 contract [`student-stat-department-registration-rate-statistics.contract.yaml`](../../contracts/student-stat-department-registration-rate-statistics.contract.yaml) 已完成 normalization、focused tests、real-workbook JSON replay、local scratch MSSQL replay，以及 shared bootstrap acceptance DB `IPWEB_STAT_DEPT_REG_RATE_IT` closeout：`8005` committed rows、`RPT_SEQ=0..8004`、`SEQ_RPT.NOW_VALUE=8005`、`146` distinct `UNIVERSITY_KEY`、`UNI-1085` published rows `14` 筆恢復，且 write-plan / DB ordered parity 通過。 |
| `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` / [`FrmStatSystemRegistrationRateStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatSystemRegistrationRateStatistics.cs) | [STAT_SYSTEM_REGISTRATION_RATE_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_SYSTEM_REGISTRATION_RATE_STATISTICS.md) | `SRC-STAT-P3` / `學12-2` | `CLI_DONE`; packet [`stat-system-registration-rate-statistics/`](stat-system-registration-rate-statistics/) 與 contract [`student-stat-system-registration-rate-statistics.contract.yaml`](../../contracts/student-stat-system-registration-rate-statistics.contract.yaml) 已完成 normalization、focused tests、real-workbook JSON replay，以及 shared bootstrap acceptance DB `IPWEB_STAT_SYSTEM_REG_RATE_IT` closeout：`720` committed rows、`RPT_SEQ=0..719`、`SEQ_RPT.NOW_VALUE=720`、`146` distinct `UNIVERSITY_KEY`、`UNI-1085` rows `5` 筆，且 `WEB_SITE='-'` 的 write-plan / DB ordered parity 通過。 |
| `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` / [`FrmStatUniversityRegistrationRateStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatUniversityRegistrationRateStatistics.cs) | [STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS.md) | `SRC-STAT-P3` / `學12-3`, `註冊率調整規則` | `CLI_DONE`; packet [`stat-university-registration-rate-statistics/`](stat-university-registration-rate-statistics/) 與 contract [`student-stat-university-registration-rate-statistics.contract.yaml`](../../contracts/student-stat-university-registration-rate-statistics.contract.yaml) 已完成 normalization、focused tests、real-workbook JSON replay，以及 shared bootstrap acceptance DB `IPWEB_STAT_UNIVERSITY_REG_RATE_IT` closeout：`146` committed rows、`RPT_SEQ=0..145`、`SEQ_RPT.NOW_VALUE=146`、`146` distinct `UNIVERSITY_KEY`、`UNI-1085` rows `1` 筆，並鎖住 school-level no-website parity、`各學制招生特色說明 -> 各校招生特色說明` alias 與 ordered write-plan / DB parity。 |
| `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS` / [`FrmStatUniversitySuspendStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatUniversitySuspendStudentStatistics.cs) | [STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS.md) | `SRC-STAT-P2` / `學13`; `SRC-STUDB-1141205` / `休學(全)` for verification-only context | `CLI_DONE`; same slice packet [`stat-suspend-student-statistics/`](stat-suspend-student-statistics/) derives university summary rows inside `student-stat-suspend-student-statistics import`, so there is no standalone summary importer. Shared bootstrap acceptance DB `IPWEB_STAT_SUSPEND_STUDENT_IT` verifies `25330` summary rows, `RPT_SEQ=0..25329`, `148` distinct `UNIVERSITY_KEY`, and `summary_parity=0`. |
| `STAT_SUSPEND_STUDENT_STATISTICS` / [`FrmStatSuspendStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatSuspendStudentStatistics.cs) | [STAT_SUSPEND_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_SUSPEND_STUDENT_STATISTICS.md), [STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS.md) | `SRC-STAT-P2` / `學13` | `CLI_DONE`; packet [`stat-suspend-student-statistics/`](stat-suspend-student-statistics/) 與 contract [`student-stat-suspend-student-statistics.contract.yaml`](../../contracts/student-stat-suspend-student-statistics.contract.yaml) 已完成 normalization、focused tests、real-workbook JSON replay，以及 shared bootstrap acceptance DB `IPWEB_STAT_SUSPEND_STUDENT_IT` closeout：`348092` prepared rows、detail `322762`、derived university summary `25330`、`RPT_SEQ=0..322761 / 0..25329`、`SEQ_RPT.NOW_VALUE=348092`、`148` distinct `UNIVERSITY_KEY`、`2902` distinct `DEPARTMENT_ID`、`suspend_total_rows=0`，且 dual-table ordered parity 通過。 |
| `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS` / [`FrmStatUniversityDropOutStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatUniversityDropOutStudentStatistics.cs) | [STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS.md) | `SRC-STAT-P2` / `學14`; `SRC-STUDB-1141205` / `退學(全)` for verification-only context | `CLI_DONE`; same slice packet [`stat-drop-out-student-statistics/`](stat-drop-out-student-statistics/) derives university summary rows inside `student-stat-drop-out-student-statistics import`, so there is no standalone summary importer. Shared bootstrap acceptance DB `IPWEB_STAT_DROP_OUT_STUDENT_IT` verifies `39039` summary rows, `RPT_SEQ=0..39038`, `148` distinct `UNIVERSITY_KEY`, and `summary_parity=0`. |
| `STAT_DROP_OUT_STUDENT_STATISTICS` / [`FrmStatDropOutStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatDropOutStudentStatistics.cs) | [STAT_DROP_OUT_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_DROP_OUT_STUDENT_STATISTICS.md), [STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS.md) | `SRC-STAT-P2` / `學14` | `CLI_DONE`; packet [`stat-drop-out-student-statistics/`](stat-drop-out-student-statistics/) 與 contract [`student-stat-drop-out-student-statistics.contract.yaml`](../../contracts/student-stat-drop-out-student-statistics.contract.yaml) 已完成 normalization、focused tests、real-workbook JSON replay，以及 shared bootstrap acceptance DB `IPWEB_STAT_DROP_OUT_STUDENT_IT` closeout：`545896` prepared rows、detail `506857`、derived university summary `39039`、`RPT_SEQ=0..506856 / 0..39038`、`SEQ_RPT.NOW_VALUE=545896`、`148` distinct `UNIVERSITY_KEY`、`2913` distinct `DEPARTMENT_ID`、`DROPOUT_STATUS=-/StudentInitiatedSuspend/UniversityOrderedSuspend`，且 dual-table ordered parity 通過。 |
| `StatStudentRetentionRateStatistics` / [`FrmStatStudentRetentionRateStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStatStudentRetentionRateStatistics.cs) | [STAT_STUDENT_RETENTION_RATE_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_STUDENT_RETENTION_RATE_STATISTICS.md) | `SRC-STUDB-1141205` / `學16.學士班以下就學穩定率` | `CLI_DONE`; command `student-stat-student-retention-rate-statistics import`, normalization mapping, focused tests, and contract [`student-stat-student-retention-rate-statistics.contract.yaml`](../../contracts/student-stat-student-retention-rate-statistics.contract.yaml) are landed. Shared bootstrap acceptance DB `IPWEB_STAT_STUDENT_RETENTION_RATE_IT` closes the slice with `147 -> 301` rows, `139` distinct `UNIVERSITY_KEY`, `RPT_SEQ=0..300`, `SEQ_RPT.NOW_VALUE=301`, and ordered write-plan / DB parity. Command family stays under `student-stat-*`, but persisted `DATA_SOURCE` is fixed to `STUDB` because the real source filename is 學基庫. |
| `StudbFllowUpOfStudentStatus` / [`FrmStudbFllowUpOfStudentStatus`](../../../../../ImportExcel/OpenData/Student/FrmStudbFllowUpOfStudentStatus.cs) | [STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT.md) | `SRC-STUDB-1141205` / `休學(全)` | `CLI_DONE_REFERENCE_SIMULATED`; 真實113YEAR source631→兩輪1262／17schema／8數值桶／失敗Bulk與SEQ共同rollbackPASS，Roslyn／CLI642／Python73PASS；finalreview PASS。SYS_HEIP學位為使用者授權模擬，正式referenceNOT_RUN；[packet](studb-suspension-status/acceptance-evidence.md)。 |
| `StudbFllowUpOfDropOutStudent` / [`FrmStudbFllowUpOfDropOutStudent`](../../../../../ImportExcel/OpenData/Student/FrmStudbFllowUpOfDropOutStudent.cs) | [STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT.md) | `SRC-STUDB-1141205` / `退學(全)` | `CLI_DONE`; [完整退學packet](studb-dropout-status/)，使用者採認表頭誤植；七階段、633來源→两輪1266、17欄／8numeric桶／1899加總／failedBulk與SEQ回滾PASS。HEIP明示simulated，正式NOT_RUN；target `DROP_UP` spelling保留。 |
| `FrmStudbChineseDegreeDropOutStatus` / [`FrmStudbChineseDegreeDropOutStatus`](../../../../../ImportExcel/OpenData/Student/FrmStudbChineseDegreeDropOutStatus.cs) | [STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT.md) | `SRC-STUDB-1141205` / `退學(全)` | `SUPERSEDED_BY_CANONICAL_DROPOUT`; 使用者已批准完整八項canonical遷移承接，broken Initial／ACADEMIC_YEAR／缺4必填counts不另遷移；不是duplicate等價宣稱。 |
| `StudbStudentStatistics` / [`FrmStudbStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmStudbStudentStatistics.cs), [`BatchInsertStudbStudentStatisticsCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/StudbStudentStatistics/BatchInsertStudbStudentStatisticsCommand.cs) | [STUDB_STUDENT_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/STUDB_STUDENT_STATISTICS.md) | `SRC-STUDB-1141205` / `114在學生` | `CLI_DONE`; [在學生packet](studb-student-statistics/)，147來源→1176/run→2352兩輪／13欄／固定8code桶／1062zerorows／businesskeys與SEQ／actualfailedBulkrollbackPASS；無學位lookup或模擬。 |

### SIRD

| Report / legacy entry | Target table DDL | Source candidate | Status / next gate |
| --- | --- | --- | --- |
| `SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS` / [`FrmSirdContinuingEducationAndExchangeStudentStatistics`](../../../../../ImportExcel/OpenData/Student/FrmSirdContinuingEducationAndExchangeStudentStatistics.cs) | [SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS.md) | `SRC-TVEDB-STUDENT-1141201` / `學5`; `SRC-HEDB-STUDENT-1141201` / `學8(上下)` | `CLI_DONE`; slice packet [`student-sird-continuing-education-and-exchange-students-statistics/`](student-sird-continuing-education-and-exchange-students-statistics/) 已完成 dual-source normalization、JSON replay、container MSSQL acceptance、grouped gender sums parity，以及 TVEDB synthetic blank `學制代碼` / `單位類別` 尾端 canonicalization 驗證。 |
| `SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS` / [`FrmSirdJointDualDegreeStudentsStatistics`](../../../../../ImportExcel/OpenData/Student/FrmSirdJointDualDegreeStudentsStatistics.cs), [`BatchInsertJointDualDegreeStudentCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/SirdJointDualDegreeStudentsStatistics/Command/BatchInsertJointDualDegreeStudentCommand.cs) | [SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS.md) | `SRC-TVEDB-STUDENT-1141201` / `學9、10`; `SRC-HEDB-STUDENT-1141201` / `學6(上下)` | `CLI_DONE`; slice packet [`student-sird-joint-dual-degree-students-statistics/`](student-sird-joint-dual-degree-students-statistics/) 已完成 dual-source normalization、JSON replay、container MSSQL acceptance、case-count/base-row grain parity，以及 HEDB blank `DepartmentId -> N/A` / blank `CooperationName -> 無` legacy fallback 驗證。 |
| `SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION` / [`FrmSirdInterNationalUniversityCooperation`](../../../../../ImportExcel/OpenData/Student/FrmSirdInterNationalUniversityCooperation.cs) | [SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION.md) | `SRC-TVEDB-STUDENT-1141201` / `學11`; `SRC-HEDB-STUDENT-1141201` / `研8` | `CLI_DONE`; slice packet [`student-sird-international-university-cooperation/`](student-sird-international-university-cooperation/) 已完成 dual-source normalization、single-table JSON replay、shared bootstrap MSSQL acceptance、4-item row parity，以及 HEDB raw grouped-header / TVEDB decimal-like amount parsing 驗證。 |
| `SIRD_STUDY_SITUATION_STATISTICS` / [`FrmSirdStudySituationStatistics`](../../../../../ImportExcel/OpenData/Student/FrmSirdStudySituationStatistics.cs), [`BatchInsertStudySituationCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/SirdStudySituation/Command/BatchInsertStudySituationCommand.cs) | [SIRD_STUDY_SITUATION_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_STUDY_SITUATION_STATISTICS.md) | `SRC-TVEDB-STUDENT-1141201` / `學6、7、8`; `SRC-HEDB-STUDENT-1141201` / `學9(上下)` | `CLI_DONE`; slice packet [`student-sird-study-situation-statistics/`](student-sird-study-situation-statistics/) 已完成 dual-source normalization、JSON replay、shared bootstrap MSSQL acceptance、`STUDEY_KIND` grouped parity，以及 HEDB merged-title / TVEDB tail synthetic columns 驗證。 |
| `SIRD_DELAY_GRADUATION_STATISTICS` / [`FrmSirdDelayGraduation`](../../../../../ImportExcel/OpenData/Student/FrmSirdDelayGraduation.cs), [`CreateDelayGraduationCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/DelayGraduation/Command/CreateDelayGraduationCommand.cs) | [SIRD_DELAY_GRADUATION_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_DELAY_GRADUATION_STATISTICS.md) | `SRC-TVEDB-STUDENT-1141201` / `學4`; `SRC-HEDB-STUDENT-1141201` / `學26` | `CLI_DONE`; slice packet [`student-sird-delay-graduation-statistics/`](student-sird-delay-graduation-statistics/) 已完成 dual-source normalization、10-factor JSON replay、shared bootstrap MSSQL acceptance、`(DATA_SOURCE, FACTOR)` grouped parity，以及 HEDB merged-cell materialization / TVEDB `修件` alias 驗證。 |
| `SIRD_ACCOMMODATION_STATUS` / [`FrmSirdAccommodationStatus`](../../../../../ImportExcel/OpenData/School/FrmSirdAccommodationStatus.cs) | [SIRD_ACCOMMODATION_STATUS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_ACCOMMODATION_STATUS.md) | 使用者2026-10-01明示採認統計處STAT數據 | `SUPERSEDED_BY_STAT`；不遷移此SIRD路徑，住宿改以STAT_ACCOMMODATION_STATUS獨立slice／校8、校9。 |
| `SIRD_ASSISTANCES_FOR_STUDENT` / [`FrmSirdAssistancesForStudent`](../../../../../ImportExcel/OpenData/School/FrmSirdAssistancesForStudent.cs) | [SIRD_ASSISTANCES_FOR_STUDENT](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_ASSISTANCES_FOR_STUDENT.md) | 技專第三次校務原始xlsx（113/1、TVEDB303列），local core來源／SHA見[packet](student-sird-assistances-for-student/) | `CLI_DONE`（本批TVEDB113/1scope）；七階段Roslyn／CLI594／Python64／full303→606兩輪1212／schema16／10桶numeric PASS，第二人review PASS。HEDB真實source/acceptance未完成，不宣稱雙來源驗收。 |
| `SirdFreshmanSourceStatistics` / [`FrmSirdFreshmanSource`](../../../../../ImportExcel/OpenData/Student/FrmSirdFreshmanSource.cs) | [SIRD_FRESHMAN_SOURCE_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_FRESHMAN_SOURCE_STATISTICS.md) | 使用者2026-10-01範圍決策 | `OUT_OF_SCOPE`；使用者明示不用migration，不再列來源待辦或CLI_PENDING。 |
| `SirdParticipationStatisticscs` / [`FrmSirdParticipation`](../../../../../ImportExcel/OpenData/Student/FrmSirdParticipation.cs) | [SIRD_PARTICIPATION_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_PARTICIPATION_STATISTICS.md) | `SRC-TVEDB-STUDENT-1141201` / `學15`; `SRC-HEDB-STUDENT-1141201` / `學19` | `CLI_DONE`; slice packet [`student-sird-participation-statistics/`](student-sird-participation-statistics/) 已完成 dual-source normalization、four-row JSON replay、container MSSQL acceptance、grouped-sum parity 與 legacy equivalence review。 |
| `SirdStudentOutSideSchoolTraining` / [`FrmSirdStudentOutSideSchoolTraining`](../../../../../ImportExcel/OpenData/Student/FrmSirdStudentOutSideSchoolTraining.cs) | [SIRD_STUDENT_OUTSIDE_SCHOOL_TRAINING](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_STUDENT_OUTSIDE_SCHOOL_TRAINING.md) | 使用者2026-10-01範圍決策 | `OUT_OF_SCOPE`；使用者明示不用migration，不再列來源待辦或CLI_PENDING。 |
| `SirdStudentCounselingAndGuidance` / [`FrmSirdStudentCounselingAndGuidance`](../../../../../ImportExcel/OpenData/Student/FrmSirdStudentCounselingAndGuidance.cs) | [SIRD_STUDENT_COUNSELING_AND_GUIDANCE](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_STUDENT_COUNSELING_AND_GUIDANCE.md) | 使用者2026-10-01範圍決策 | `OUT_OF_SCOPE`；使用者明示不用migration，不再列來源待辦或CLI_PENDING。 |
| `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` / [`FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo`](../../../../../ImportExcel/OpenData/Student/FrmSirdCollegeGrandPeopleStatisticsAndDegreeInfo.cs) | [SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO.md) | `SRC-TVEDB-STUDENT-1141201` / `學2-3(大漢也要匯)`; `SRC-HEDB-STUDENT-1141201` / `學20-2(含停辦)` | `CLI_DONE`; slice packet [`student-sird-college-grand-people-statistics-and-degree-info/`](student-sird-college-grand-people-statistics-and-degree-info/) 已完成 dual-source normalization、single-table JSON replay、container MSSQL acceptance、male/female parity 與 short-name space removal verification。 |
| `SirdGraudatedMasterAndDoctorateThesis` / [`FrmSirdGraudatedMasterAndDoctorateThesis`](../../../../../ImportExcel/OpenData/Student/FrmSirdGraudatedMasterAndDoctorateThesis.cs) | [GraudatedMasterAndDoctorateThesisMaster](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/GraudatedMasterAndDoctorateThesisMaster.md), [GraudatedMasterAndDoctorateThesisDetail](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/GraudatedMasterAndDoctorateThesisDetail.md) | `SRC-TVEDB-STUDENT-1141201` / `學2-4`; `SRC-HEDB-STUDENT-1141201` / `學20-3` | `CLI_DONE`; slice packet [`student-sird-graudated-master-and-doctorate-thesis/`](student-sird-graudated-master-and-doctorate-thesis/) 已完成 dual-source normalization、master/detail JSON replay、container MSSQL acceptance、scientific-notation fraction parsing、TVEDB synthetic blank `學籍分組` normalization 與 `RptSeq` continuity 驗證。 |
| `SirdStudyProgramingSituation` / [`FrmSirdStudyProgramingSituation`](../../../../../ImportExcel/OpenData/Student/FrmSirdStudyProgramingSituation.cs), [`BatchInsertStudyProgramingSituationCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/SirdStudyPrograming/Command/BatchInsertStudyProgramingSituationCommand.cs) | [SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS.md) | 使用者2026-10-01範圍決策 | `OUT_OF_SCOPE`；使用者明示不用migration，不再列來源待辦或CLI_PENDING。 |

### MOE assistant / internship

| Report / legacy entry | Target table DDL | Source candidate | Status / next gate |
| --- | --- | --- | --- |
| `MoePartTimeStudentAssistant` / [`FrmMoePartTimeStudentAssistant`](../../../../../ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistant.cs), [`BatchMoePartTimeStudentAssistantCommandHandler`](../../../../../ImportExcel/OpenDataInputModel/Student/MoePartTimeStudentAssistant/Command/BatchMoePartTimeStudentAssistantCommandHandler.cs) | [MOE_PART_TIME_STUDENT_ASSISTANT](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/MOE_PART_TIME_STUDENT_ASSISTANT.md) | `SRC-HEDB-ASSISTANT-17` / `學17`; `SRC-TVEDB-ASSISTANT-17-19` / `學17` | `CLI_DONE`; slice packet [`student-moe-part-time-student-assistant/`](student-moe-part-time-student-assistant/) 已完成 dual-source normalization、single-table JSON replay、container MSSQL acceptance、assistant-type / numeric-sum parity 與 legacy equivalence review。 |
| `MoePartTimeStudentAssistantImplementation` / [`FrmMoePartTimeStudentAssistantImplementation`](../../../../../ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistantImplementation.cs) | [MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION.md) | `SRC-HEDB-ASSISTANT-18-19` / `學18`; `SRC-TVEDB-ASSISTANT-17-19` / `學18` | `CLI_DONE`; slice packet [`student-moe-part-time-student-assistant-implementation/`](student-moe-part-time-student-assistant-implementation/) 已完成 dual-source normalization、five-row JSON replay、container MSSQL acceptance、category/type numeric-sum parity 與 legacy equivalence review。 |
| `MoePartTimeStudentAssistantAvgSalary` / [`FrmMoePartTimeStudentAssistantAvgSalary`](../../../../../ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistantAvgSalary.cs) | [MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY.md) | `SRC-HEDB-ASSISTANT-18-19` / `學19`; `SRC-TVEDB-ASSISTANT-17-19` / `學19` | `CLI_DONE`; slice packet [`student-moe-part-time-student-assistant-avg-salary/`](student-moe-part-time-student-assistant-avg-salary/) 已完成 dual-source normalization、twelve-row JSON replay、container MSSQL acceptance、assistant/salary/month parity 與 legacy equivalence review。 |
| `StudentInternshipInstitution` / [`FrmStudentInternshipInstitution`](../../../../../ImportExcel/OpenData/Student/FrmStudentInternshipInstitution.cs), [`BatchInsertStudentInternshipInstitutionCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/SirdStudentIntershipInstitution/Command/BatchInsertStudentInternshipInstitutionCommand.cs) | [sird_student_internship_institution](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/sird_student_internship_institution.md), [sird_student_internship_equity](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/sird_student_internship_equity.md) | `SRC-HEDB-INTERNSHIP-20-21` / `學21`; `SRC-TVEDB-INTERNSHIP-20-21` / `學21` | `CLI_DONE`; slice packet [`student-internship-institution/`](student-internship-institution/) 已完成 dual-source normalization、JSON replay、container MSSQL acceptance、numeric-sum parity 與 legacy equivalence review。 |
| `StudentInternshipSituation` / [`FrmStudentInternshipSituation`](../../../../../ImportExcel/OpenData/Student/FrmStudentInternshipSituation.cs), [`BatchInsertStudentInternshipSituationCommand`](../../../../../ImportExcel/OpenDataInputModel/Student/SirdStudentInternshipSituation/Command/BatchInsertStudentInternshipSituationCommand.cs) | [sird_student_internship_situation](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/sird_student_internship_situation.md), [sird_student_internship_period_stats](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/sird_student_internship_period_stats.md), [sird_student_internship_period_hours](../../../../../Docs/ERD/HEIP_114_PRODUCTION/tables/sird_student_internship_period_hours.md) | `SRC-HEDB-INTERNSHIP-20-21` / `學20`; `SRC-TVEDB-INTERNSHIP-20-21` / `學20` | `CLI_DONE`; slice packet [`student-internship-situation/`](student-internship-situation/) 已完成 dual-source normalization、three-table JSON replay、container MSSQL acceptance、numeric-sum parity 與 legacy equivalence review。 |

## Migration Gates

Before marking any row `CLI_DONE`, complete these gates:

1. Reverse legacy input pipeline, including header rows, hidden flattening, `DataSource`, `RPT_MST_KEY`, `UNIVERSITY_KEY`, `SYS_SEQ` and identity behavior.
2. Create a slice contract that lists every reference resolver and target table DDL path.
3. After implementation filling and before full green / acceptance, complete the [shared SOP Roslyn architecture conformance gate](../../shared-workbook-normalization/migration-sop.md#實作後架構掃描與設計符合性-gate); save diagrams, findings and verdict, and resolve boundary-affecting drift or review necessary design changes.
4. Generate acceptance DB schema from repo ERD `CREATE TABLE` DDL, not from ad hoc hand-written table definitions.
5. Preserve or document any legacy quirks, including misspellings (`Graudated`, `PROGRAMING`, `DROP_UP`) and trailing whitespace table names.
6. Run source JSON / normalized-output acceptance, then container MSSQL write acceptance with `ACTIVE` and row-count verification.

## Current completion and follow-up

本次來源與範圍釐清後的學生入口已依序完整遷移，in-scope CLI_PENDING=0。四SIRD OUT_OF_SCOPE；SIRD住宿SUPERSEDED_BY_STAT；broken退學SUPERSEDED_BY_CANONICAL_DROPOUT。住宿CITY與休退學SYS_HEIPdegree授權模擬，正式reference NOT_RUN，正式SQL新DB重播另列待辦。在學生八code固定legacy常數，無學位reference依賴。

收尾發現休退學JSONartifact schema字串誤用住宿標識，獨立修正批次已修正並補regression／重播，commit `54c186f7118e58114a549cf0414948ddd3e7df37` 已完成；既有已完成報表全域stage職責補審另列follow-up，不將37Seed接線PASS當所有業務role驗收。

在學生實作commit `a2afc643d0a9535bdc4ffbc2c216b739d2868daa`；四排除與兩取代維持使用者決策，in-scope pending0。

休退學artifact identity與oracle原空白保留收尾：[修正packet](studb-artifact-identity/)，完整CLI708／Python84／source重播PASS，正式reference NOT_RUN。

artifact身份／lexical oracle修正commit `54c186f7118e58114a549cf0414948ddd3e7df37`，全review PASS；僅保留正式reference／SQL新庫重播與既有全域role補審follow-up。

## 2026-10-01 StatStudent Normal／Graduate角色與實作修正

contract1.2.2：Rules sourcegrain＋typed男女pairs、Shape2／6target、stageprivateparser、readonlyperiodQueryDTO且SQLexact；原先Normal後Graduate主鍵0撞錯已真實red，Commit沿SEQ_RPT keychecked−1修復，JSONlocalindex不變。DataModel STATUS/COUNT nullable與21schema一致，上游numeric不變。正式role5red、SEQ5red、schema2red後fill，每次freshRoslyn0err26/182／reviewPASS，再fullCLI756／Python84／build0error。149來源衍生reference覆盖147／148source校；真實9642→19284及8606→51636、independent完整source/JSONbeforeafter；DB两輪141840、21欄/6+2numeric桶／continuouskeysSEQ、实际failedBulkjointrollback与duplicateperiodfailstop无writePASS。正式reference／HEDBdeferred不升格。其他25pipeline本輪role/helper仍待核，勿以本批或舊CLI_DONE聲稱全體架構已完成。[packet](stage-role-audit-2026-10-01/stat-student/)／[auditboard](stage-role-audit-2026-10-01/audit-board.md)。

## 2026-10-01 學16就學穩定率角色與實作修正

contract0.3.0／QA先review、formal14red＋controls後fill；Rules accepted school＋typedmetrics，Shape擁有五system codes／STUDB targets，report-only parser private，period readonly QueryService exactSQL，Prepare technicalonly。修正重複匯入RPT_SEQ碰非identityPK（同transaction SEQ_RPT allocatedcheckedkey−1）與超Int32 count漏UnexpectedImportError。FreshRoslyn26/182 semantic0errors／architecturegate獨立PASS才fullCLI786／Python84／build0。真實147×18rawtokens保持、same before/after完整JSONexact301；149fixture覆盖147source，two-runDB602／17欄／5numeric桶／SEQcontinuous、actualBulkjointrollback、duplicateperiodfailstop零writePASS。formalreferenceNOT_RUN。Finalcloseout review PASS，scope外與historicalCLI_DONE不升格全體架構PASS。[packet](stage-role-audit-2026-10-01/retention/)；其餘24pipeline仍依SOP，下一STAT休學／退學family。

## 2026-10-01 統計處休學／退學職責與完整驗收

實作 commit `097a2ca1a9dfcf8556970e3f2b053125bb7fd042`。兩 contract 0.2.0／QA／獨立設計先通過，55 compiled red（32 assertion failures／23 controls）後填充；Rules 保留來源系所與性別粒度，Shape 擁有17／13明細與校級彙總，Prepare 僅技術投影，report-only parser 收回 private，period lookup 沿 readonly QueryService／DTO 保持原 SQL。修正重複匯入主鍵與數值溢位、四表 nullable；既有七階段編排不變。Fresh Roslyn 26／182、semantic 0 errors，獨立架構 gate 後完整 CLI844／Python90／build0。

真實休學18,986→每輪348,092、退學38,989→每輪545,896；raw／normalized28欄及修正前後完整 write plan exact。四表DDL／model／DataTables／actualDB逐欄一致；兩輪DB696,184／1,091,792、全部欄位／keys／SEQ通過。實際第二Bulk失敗共同回滾、duplicate period零寫入，負向前後完整表快照與SEQ hash相同。最終獨立review PASS、無未解 finding。150校來源衍生fixture，正式reference NOT_RUN。

[packet](stage-role-audit-2026-10-01/stat-status/)；目前4個pipeline角色審查完成、其餘22待逐項；wrapper候選12待審，不以舊CLI_DONE升格全體PASS。下一批MOE兼任助理學17／18／19，兩來源依相同SOP。

## 2026-10-02 既有四份SIRD職責與全來源驗收

實作commit `f10f9a83634808e6d443ae4b6b845e9e1013dc36`：進修交換／雙聯／就學 contract0.1.2、延畢0.2.2，保留Rules來源粒度與Shape2／2／4／10、原Seed七階段及泛型介面。四public parser收回Apply private，八resolvers經report readonly QueryService／DTO保持原SQL及TOP1/code-first/sameconnection/key-only語意；前三目標欄位映射移Shape，Prepare僅projection。四offset checked，StudyCOUNT model nullable、DelayCOUNT DataTable NOTNULL對齊schema；唯一Study DEPARTMENT_NAME44筆相容字形target NFKC，raw／normalized不變。

133 compiled正式red26assertfails／107controls→fill→必要build/fresh Roslyn37/259、學生26/182、會計11/77 control不變、3compilation0errors→獨立architecture PASS→CLI1191／Python138／build0w0e→八source完整lexical／wholeJSON／24/26/19/21 schema及兩輪四DB46816/17788/128088/255620，共448312，所有欄位／numeric／keys／SEQ448312→16actualBulk或missingreference failstop／九完整snapshot hash unchanged／45systems（union44＋baseline1）與150schools/3masters exactrestore→獨立final review PASS。Linux完整legacy未跑，沿COE CLI範圍；正式references NOT_RUN。

[本批證據](stage-role-audit-2026-10-01/sird-existing/)；本輪17 pipeline PASS、9 PENDING：registration三份、助學、住宿、境外生、STUDB休學／退學／在學生。下一registration三份，其Shape1:1須按實際grain核，不因wrapper候選造DTOcopy。四排除與兩取代、CITY／HEIP正式SQL及助學HEDB deferred不變。

## 2026-10-02 註冊率三份角色驗收

實作commit `39b829983feceedf250170bbc3d60c4095b11e28`。保留泛型Seed七階段與合法1:1 Shape；三private parser／readonly Period QueryDTO，原single-or-default SQL／publication／skip及fail政策不變。修正數值容量、numeric-only HTML與escaped UTF16容量、System nullable及原交易allocated key−1 checked序號。133 compiled正式red53assertfails／80controls→必要build/freshRoslyn學生26/182、會計11/77、3compilation0errors→獨立architecture→CLI1324/Python146/build0→同source全JSON及22/20/17欄schema、兩輪16010/1440/292（17742）與SEQ→九actualBulk/missing/duplicatePeriod failstop、七完整hash不變與fullperiod還原→獨立finalreview PASS。150校／3期間fixture；正式reference NOT_RUN，Linux完整legacy沿COE未跑。

[本批證據](stage-role-audit-2026-10-01/registration/)；本輪20 pipeline PASS、6 PENDING：助學、住宿、境外生、STUDB休學／退學／在學生。四wrapper均合法College＋registration已核PASS，不以掃描數字造DTOcopy。下一助學逐SOP；CITY／HEIP正式SQL及助學HEDB deferred不變。

## 2026-10-02 助學角色驗收

實作commit `26152588882b85489f860b6408ce506caf4ecb08`：contract0.2.0，原期間業務pre-scan移Apply第一private方法，Validate只結構；structural-clean保period集合，混錯structural-first差異明載。保原numeric signedInt32逐欄fallback0/negative、kind exact/raw、Shape男major／Prepare單plan及readonly主檔query。序號widekey−1 checked/nonnegative，先全materialize才Bulk，沒有新helper／query／engine。19compiled13Assertred6controls→必要build/freshRoslyn3compile0err/26student182/accounting11/77→獨立architecture→CLI1343/Python151/fullbuild0w0e→同303源13lexical/JSON606及before/after各兩輪1212，全16schema/allfields/3metrics/sourceC606/keys/SEQ1212→7actualnegative完整hash／full150schools/master1restore/CHECK0→獨立finalreview PASS。Essential首次build62既有warning0error如實留證；formalreferences NOT_RUN、HEDB真實來源DEFERRED、Linuxlegacy沿COE未跑。

[本批證據](stage-role-audit-2026-10-01/assistance/)；本輪21 pipeline PASS、5 PENDING：住宿、境外生、STUDB休學／退學／在學生。下一住宿STAT校8/9，CITY／HEIP正式SQL與助學HEDB後續資料待補維持。

## 2026-10-02 STAT住宿角色驗收

實作commit `8ca4b59f62d8e68acf56a681ea5e20797f2b0edd`：contract0.3.0，年度與跨profile原period業務pre-scan移Apply第一private方法，Validate保結構及profile metadata；structural-clean保原periodissues，混錯Validate-first明載。Rules保CurrentCulture/NumberStyles/fallback0/negative，Shape才round4/signeddecimal10,4容量、Prepare纯projection，adapter widekey−1 checked/nonnegative/allDataTable beforeBulk。原CITY查无空值／readonlyquery／TOP1noORDER/noCountyACTIVE／profileorder/campusduplicate/單plantransaction保持，無新Seedengine或publichelper。36compiled27Assertred9controls→必要build/freshRoslyn3compile0err/學生26/182/會計11/77→獨立architecture/toolPASS→CLI1380/Python157/build0w0e→校8/9同329源17lexical/wholeJSON329/before-after各2輪658全21schema/allfields/8sums/43buckets/SEQ658→8actualnegative完整3hash／全school150/master1/combo27CITY22restore/CHECK0→独立finalPASS。NumericoracleP2 actual.NET18tokens與6adversarial關閉，固定來源Invariant/en-USscope明載、runtime en/fr保持。FormalCITYNOT_RUN、Linux完整legacy沿COE未跑。

[本批證據](stage-role-audit-2026-10-01/accommodation/)；本輪22 pipeline PASS、4 PENDING：境外生、STUDB退學／在學生／休學。下一境外生多profile逐SOP。正式CITY／HEIPSQL與助學HEDB真實來源仍待補；四排除／兩取代決策不變。

## 2026-10-02 境外生角色驗收

實作commit `d4264e80c3da12b6a23599b9d9974503a5fbaf7b`：contract0.5.0，public businessparser收Apply private、原兩sourcecaller HeaderMapBuilder保internal immutable grammar；六required positions在Validate，Reader原padding保留。Rules只source原grain／signedcounts/rawpercent/rawgrade，Shape15/8/10、optional省列、G/DataType與round2/容量，Prepare技術projection；原readonlymaster query去新增ORDER復原legacyTOP1/noORDER，adapter wide−1checked/noMAXrepair。不擴Seed／ports／DTOcopy／编排入口。64compiled46Assertred18controls→freshRoslyn3compile0err／26/182student／11/77accounting→獨立architecture/toolPASS→CLI1447／Python162／fullbuild0w0e→全45378source/488766wholeJSON/before-after各兩輪977532全25schema/allfields／113COUNT+PERCENT分組／SEQ977532→8actualnegative完整三hash／school150/master1restore/CHECK0→獨立finalPASS。三normalizedsheet的lexical-identicalbundle為明示驗收fixture，原ReadAll承接；production單profilerequest仍独立transaction，沒有捏造三命令atomic。現raw與歷史rawwholeSHA不同但三完整source矩陣直接EXACT，原hash雙版本保留。Oracle限pin來源tokenprofile，formalrefs NOT_RUN/Linuxlegacy沿COE。

[本批證據](stage-role-audit-2026-10-01/foreign/)；本輪23pipeline PASS、3PENDING：STUDB退學／在學生／休學；逐項SOP下一退學。正式CITY／HEIPSQL與助學HEDB來源仍待補，四排除／兩取代不變。

## 2026-10-02 學基庫退學角色驗收

實作commit `a6377a6531a33dee23284a29e0c51126cf7cfc3f`：contract0.3，兩檔最小修正typed Year invariant移Apply首private、原CLI positive input grammar保持；Shape真1:1flatten八counts、三keys12字capacity，原signed parser/sharedreadonlyHEIP/noACTIVE/noORDER/unknownempty政策不改；adapter widehex−1checked/nonnegative/preBulk原transaction，不擴Seed/helper/port/DTOcopy/engine。22compiled11Assertred11controls→必要build/freshRoslyn3compile0err/26student182bindings/11accounting77→獨立architecture/toolPASS→CLI1473/Python166/fullbuild0w0e→before/after633wholeJSON／two-run1266全17schema/probe/allfields/8numeric buckets/1899sourceonly小計/SEQ1266→7actualnegative完整三hash rollback/149schools8HEIP完整rows+DDL restore/CHECK0，另missingdegree633emptyID JSON成功零DB效果→獨立finalPASS。原Year113/使用者採認休學表頭誤植為退學/壞alternate由canonical取代保持；正式HEIPSQL NOT_RUN、Linuxlegacy沿既有COE。

[本批證據](stage-role-audit-2026-10-01/studb-dropout/)；本輪24pipeline PASS、2PENDING：STUDB在學生／休學，下一在學生統計，逐項完整SOP再提交。正式CITY／HEIPSQL與助學HEDB來源待补，四排除／兩取代不變。

## 2026-10-02 學基庫在學生角色驗收

實作commit `022ff348197284f7e73f664530739ed2515e332e`：contract0.2，三既有檔最小修正Year invariant歸Apply首private、originalCLIpositiveinputgrammar保持；ProgramCount改SourceHeader保原school八count grain，由Shape原固定學制code對應/8列/zeros/12字capacity；原TypeDescriptor signed/hex/quotes/optionaldefault0/lookupfirst優先序與readonlySchool query不改；adapterwidehex−1checked/preBulk/noMAXrepair原交易，不新Seed/helper/port/DTOcopy/學位mock。25compiled19Assertred6controls→必要build/freshRoslyn3compile0err/student26-182/accounting11-77→獨立architecture/toolPASS→CLI1501/Python170/fullbuild0w0e→before/after147×12完整lexical/1176wholeJSON/two2352全13schema/probe/allfields/8buckets/1062zeros/SEQ2352→7actualnegative完整三hash rollback/149schools及nvarchar12DDL及原clustered雙欄PKrestore/CHECK0→獨立finalPASS。Year114保、degreelegacyfixed無查詢、不需HEIP／GIVE_GEGREE模擬；正式SchoolSQL NOT_RUN與LinuxlegacyCOE保持。

[本批證據](stage-role-audit-2026-10-01/studb-student/)；本輪25pipeline PASS、1PENDING：STUDB休學，下一完整SOP逐項再提交。正式CITY／HEIPSQL與助學HEDB來源仍待補，四排除／兩取代不變。
