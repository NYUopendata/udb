# Student Report Migration Worklog

Document metadata:
- Version: 1.44.0
- Status: active
- Last updated: 2026-10-02
- Owner: Student report CLI migration
- Branch: `migration/student-report-migration`
- Worktree: `/home/cys/mnt/e/work/repos/IP_Web.Git-student-report-migration`
- Base: `github1/master` at `ea9334d91`
- Changelog:
  - 1.44.0 / 2026-10-02: All twenty-six student role/helper audits closed; suspension implementation 2f2e44c73; formal references remain deferred.
  - 1.43.0 / 2026-10-02: STUDB student statistics role closeout; twenty-five reviewed, one pending; implementation 022ff3481.
  - 1.42.0 / 2026-10-02: STUDB dropout role closeout; twenty-four reviewed, two pending; implementation a6377a653.
  - 1.41.0 / 2026-10-02: STAT foreign role closeout; twenty-three reviewed, three pending; implementation d4264e80c.
  - 1.40.0 / 2026-10-02: STAT accommodation role closeout; twenty-two reviewed, four pending; implementation 8ca4b59f6.
  - 1.39.0 / 2026-10-02: Assistance role closeout; twenty-one reviewed, five pending; implementation 261525888.
  - 1.38.0 / 2026-10-02: Registration three-pipeline role closeout; twenty reviewed, six pending; implementation 39b829983.
  - 1.37.0 / 2026-10-02: Four existing SIRD role closeout; seventeen reviewed, nine pending; implementation f10f9a836.
  - 1.36.0 / 2026-10-02: Internship two-pipeline role closeout; thirteen reviewed, thirteen pending; implementation b79782099.
  - 1.35.0 / 2026-10-02: Thesis role closeout; eleven reviewed, fifteen pending; implementation 2efed104a.
  - 1.34.0 / 2026-10-02: SIRD three-pipeline role closeout; ten reviewed, sixteen pending; implementation 9c28cd398.
  - 1.33.0 / 2026-10-01: MOE assistant three-pipeline role closeout; seven reviewed, nineteen pending; implementation 97897847b.
  - 1.32.0 / 2026-10-01: STAT suspension/dropout role closeout; four pipelines reviewed, twenty-two pending; next MOE assistant family.
  - 1.28.0 / 2026-10-01: In-student seven-role migration and 147-to-2352 full source acceptance; no pending in-scope student importer remains.
  - 1.27.0 / 2026-10-01: Canonical dropout migration accepts user-approved header typo and supersedes broken alternate; full source/DB parity with simulated HEIP reference.
  - 1.26.0 / 2026-10-01: STUDB suspension true-source/two-run/failed-Bulk rollback acceptance with simulated HEIP degree reference.
  - 1.25.0 / 2026-10-01: STAT accommodation source acceptance with authorized simulated CITY, formal reference replay gate and next STUDB suspension.
  - 1.24.0 / 2026-10-01: Closed assistance TVEDB113/1 and applied user migration scope decision; next target STAT accommodation.
  - 1.22.0 / 2026-06-05: Closed `STAT_STUDENT_RETENTION_RATE_STATISTICS` with shared bootstrap acceptance, container run-dir override, and ordered write-plan / DB parity; returned the next work to accommodation source revalidation.
  - 1.21.0 / 2026-06-05: Landed the in-flight `STAT_STUDENT_RETENTION_RATE_STATISTICS` implementation for `學16`, added normalization / tests / contract coverage, and changed the next work to lookup-auth repair plus acceptance closeout.
  - 1.20.0 / 2026-06-04: Closed the graduate shared slice with shared bootstrap acceptance, corrected `113/2` period seeding, and exact `學2-2` derived parity.
  - 1.19.0 / 2026-06-04: Landed the in-flight graduate shared-slice CLI implementation for `學2-1`, added normalization / unit / integration / functional coverage plus the graduate contract, and changed the next work from planning to acceptance closeout.
  - 1.18.0 / 2026-06-04: Added graduate statistics `學2-1` / derived `學2-2` to the checklist, recorded the shared `FrmStatStudentStatistics` legacy importer analysis, and promoted the graduate shared slice to the next actionable work.
  - 1.17.0 / 2026-06-03: Revalidated `SIRD_ACCOMMODATION_STATUS` source ownership, downgraded the first-pass `校8/校9` mapping, and changed the next work from direct implementation to source revalidation.
  - 1.16.0 / 2026-06-03: Promoted five reusable STAT guardrails into the shared SOP and student STAT gates with explicit apply/skip conditions for future `/new` sessions.
  - 1.15.0 / 2026-06-03: Closed `STAT_DROP_OUT_STUDENT_STATISTICS` with shared bootstrap acceptance, dual-period subtotal parity, and next-slice handoff back to `SIRD_ACCOMMODATION_STATUS`.
  - 1.14.0 / 2026-06-03: Closed `STAT_SUSPEND_STUDENT_STATISTICS` with shared bootstrap acceptance, extra-school-list coverage for `1148/1195/1R04`, and next-slice handoff back to `SIRD_ACCOMMODATION_STATUS`.
  - 1.13.0 / 2026-06-02: Closed `STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, school-level no-website parity, and next-slice handoff back to `SIRD_ACCOMMODATION_STATUS`.
  - 1.12.0 / 2026-06-02: Closed `STAT_SYSTEM_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, `WEB_SITE='-'` parity, and next-slice handoff back to `SIRD_ACCOMMODATION_STATUS`.
  - 1.11.0 / 2026-06-02: Closed `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` with shared bootstrap acceptance, `UNI-1085` row restoration, and next-slice handoff back to `SIRD_ACCOMMODATION_STATUS`.
  - 1.10.0 / 2026-06-02: Added the in-flight `STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS` implementation, real-workbook JSON replay, local scratch MSSQL acceptance, exact `學12-1` merged-width normalization fix, and next-step handoff to shared-bootstrap closeout.
  - 1.9.0 / 2026-05-30: Closed `STAT_FOREIGN_STUDENT_STATISTICS` with normalized-workbook shared bootstrap acceptance, sequential `RPT_SEQ` continuity fix, and next-slice handoff back to `SIRD_ACCOMMODATION_STATUS`.
  - 1.8.1 / 2026-05-30: Added the in-flight `STAT_FOREIGN_STUDENT_STATISTICS` implementation, scientific-notation parser fix, real-workbook JSON replay, and local scratch MSSQL acceptance evidence.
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

EF01 commit：`5dbdc7fa2ccb7f04e9ba1bd9297960f93ea0b919`；獨立closeout review PASS，CLI734／Python84／build0，SH/HP仍待依SOP逐批。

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

## 2026-10-01 STUDB休學

- 真實631schooldegree、113YEAR追蹤至114semester；source13cells保持、yearmetadata明示113。實際學位lookup為SYS_HEIP_EDU_SYSTEM，不是GIVE_GEGREE；8name fixture僅验收seed，QueryService無mock分支、正式referenceNOT_RUN。
- 七stage直接Seed委派、readonly ruledcounts→flattarget，一plan／port transaction。Legacy本批RptSeq0每輪碰PK，依contract/QA明示改用既有SEQ_RPT維持跨runcontinuity，無新allocator／engine/helper。
- Red17unit／3integration／4functional後fill，先Roslyn9checks→完整CLI642/642、Python73/73、build0error。原始source631→normalized631→JSON631→兩轮DB1262／17schema（NVARCHAR12=24bytes）／8numericbuckets／1893subtotal／SEQ1262皆PASS；強制Bulk CHECK失敗，target與SEQ一起rollbackPASS。
- Finalreview PASS；本批commit `d04b43c3108469bdef91ca187e1b5786288dd703` 已完成，下一張退學兩入口reverse，之後在學生。Realreference待正式SQL新庫same source replayactualkeys／coverage，不能把本simscope標正式碼驗收DONE。[完整證據](studb-suspension-status/acceptance-evidence.md)。

## 2026-10-01 STAT住宿：授權模擬reference驗收

- 校8/校9真實329來源、GradeN/1、114/1 profile有提供flat全cellproof；一個Seed七stage／combinedplan／一次commit。原SIRD住宿不遷移。
- architecture fresh10checksPASS、build0error、CLI618/618、Python70/70；normalized／JSON／MSSQL329、第二次658／21欄／43桶／987小計／329比例formula0異常、JSON無DB副作用／Seq連續全PASS。
- CITY使用者明示授權simulated22namefixture，runtimeQueryService無mock分支、既有bootstrapsharedcontract即可配置。正式CITY/GIVE_GEGREE／建置SQL尚未提供，realReferenceAcceptance NOT_RUN。正式資料到位須新庫SQL／相同source重播／actuallookup snapshotkeys，coverage缺項INCOMPLETE不誤簽PASS。[替換流程](stat-accommodation-status/real-reference-replay.md)。
- 第二人finalreview P2 formalcoverage誤簽已修；review結果見plan/reviews。完整收尾commit `f36f38effa134d572fead830c4515945a8a73e36` 已完成；localDB IPWEB_ACCOMMODATION_SOP_20261001保留，temp/raw/credentials不提交。rootlegacyhookLinux限制保留COE，獨立SQL／secret／本批測試通過，不宣稱legacyfullsolution／remoteCI。
- 本批commit後下一張STUDB休學，依序退學雙入口釐清、在學生；四legacyentries待辦。每批completeSOP再commit，不並行開新實作。

## 2026-10-01 最新closeout與範圍決策

- 助學金TVEDB113/1scope已完成完整SOP與第二人finalreview PASS；303來源→606 target，two runs1212、10桶COUNT/兩money sums、16欄schema/fullorderedparity、keyscontinuous。CLI594／Python64與build／Roslyn全通過。
- Query主檔新增排序P2已移除並重跑驗收，保留legacy無排序first key。HEDB未真实source驗收；不宣稱雙方校庫完整closeout。
- 初次治理步驟未齐已空stage26red重跑；過程與guard記錄[助學金packet](student-sird-assistances-for-student/review-process.md)，[第二人review](../../../../../plan/reviews/migration-batch-closeout/2026-10-01-sird-assistances-for-student-second-agent-review.md)。Linux legacy hook限制在[COE](../../../../../Docs/COE/2026-10-01-cli-closeout-linux-legacy-hook-scope.md)，本批未變更legacy，無remoteCI聲稱。
- 使用者決策：新生來源／校外實習／輔導／程式設計學程不用migration；原SIRD住宿退出，新增STAT_ACCOMMODATION_STATUS採統計處校8/校9。
- commit reference：`2edd04f8985b53e5c9c0f48bf6e9695973357cd4`（助學金完整SOP實作與驗收、user scope decision）。
- 下一批STAT住宿，然後STUDB休學→退學／alternative路徑→在學生；[序列](migration-sequence-2026-10-01.md)。剩5待辦legacy entries，逐一完整SOP，沒有同時開多批。
- 本地驗收database IPWEB_ASSISTANCE_SOP_20261001與foreign DB保留，source/secrets/tmp不提交。以下舊closeout內容為歷史紀錄，最新建議以上述與activeboard為準。

## 2026-10-01 境外生架構修正與 SOP closeout

- 本輪完成 AR01～03 修正：移除跨角色公開 helper、Apply 產出 typed ruled rows、Shape 承擔展開、QueryService／唯讀 DTO 分離報表主檔 SQL。
- SOP architecture gate 放在實作填充後、完整 green／acceptance 前；既有泛型／介面內可行解直接實作，必要設計變更才提出 review，沒有 blanket static/private 規則。
- CLI 561／561、Python 39／39、build／Roslyn 通過。
- 真實 normalized corpus sequential JSON／本地隔離 MSSQL 重播：45378 source → 488766 rows；RPT_SEQ 0..488765，SEQ_RPT 488766；113 grouped buckets 的三方數值與完整逐列 parity 通過。
- production DDL／DB／DataTable／model 25 欄 type、length、nullable、order、audit shape 通過。驗收 DB IPWEB_FOREIGN_SOP_20261001；bootstrap 本地學校來源147，非舊輪149；sources/config/secrets不提交。
- reviewer 第一輪 P2 為預期數字混同歷史實績；以本輪 facts 刷新，舊430518／95保留為歷史。第二輪 review 與精確 commit reference 見 plan/reviews/migration-batch-closeout/。
- commit reference：`392ab8e8b7debefb44f0cf9ba3912a56593f196f`（實作／完整驗收）；共用 SOP 更新由本輪後續 docs commit 收尾。
- 不開始下一張 sheet；後續建議仍為 SIRD_ACCOMMODATION_STATUS 的校8／校9 source revalidation。


## 2026-06-05 STUDB Slice `學16`

- 新增 `student-stat-student-retention-rate-statistics import`，對應 legacy `FrmStatStudentRetentionRateStatistics`。
- 完成 `學16` reverse analysis 與 implementation 定案：
  - authoritative source 是 `SRC-STUDB-1141205 / 【學基庫】學生類_學16_1141205.xlsx`，不是統計處多 sheet workbook；
  - command family 保留 `student-stat-*` 以對齊 checklist / legacy form naming，但 persisted `DATA_SOURCE` 固定為 `STUDB`，明確修補 legacy `FileName.Contains("學生資料庫")` 推斷 bug；
  - raw workbook 是 `row1 title + row2~4 grouped headers + row5 data` 的 4-row grouped-header shape，CLI reader 不直接吃 raw，而是要求先經 Python normalization canonicalize；
  - 每筆來源列只對有 retention-rate 值的系統展開 row，對應：
    - `4R = 學士班(日間)`
    - `4T = 學士班(進修)`
    - `2R = 二專(日間)`
    - `2T = 二專(進修)`
    - `5 = 五專(含7)`
  - `SEMESTER` 固定 `"1"`，`UniversityCode.FromText` 保留 `1R04` 這類 alphanumeric school ids。
- 補上的 coverage：
  - unit tests：header map、fraction-scale percent scaling、system expansion、write-plan / persistence projection；
  - integration tests：normalized workbook reader、footer stop row；
  - functional tests：importer end-to-end 與 command structured failures；
  - python normalization test：`學16` grouped-header flatten。
- 真實 workbook normalization 已通過：
  - data rows `147`
  - distinct universities `147`
  - candidate persisted system rows `301`
  - data checksum `a4e465ae91b95f985c4ca69fe27283ee5d4430aa58e940bfb85c26b76717c51c`
  - normalized workbook SHA-256 `7a737bf8ba64b401434471cab6619ba7e99b095ca5c8ec6c107bb02fff37a6c2`
- shared bootstrap acceptance closeout：
  - database `IPWEB_STAT_STUDENT_RETENTION_RATE_IT`
  - bootstrap run dir `/tmp/ipweb-x16-bootstrap/run`
  - school seed selected `150` active rows with `UNI-` prefix
  - real-workbook JSON replay `147 -> 301`，`issues = 0`
  - MSSQL committed rows `301`
  - `139` distinct `UNIVERSITY_KEY`
  - `RPT_SEQ = 0..300`
  - `SEQ_RPT.NOW_VALUE = 301`
  - ordered write-plan / DB parity：passed
- 結論：
  - `學16 / StatStudentRetentionRateStatistics` 已正式升為 `CLI_DONE`
  - next work 回到 `SIRD_ACCOMMODATION_STATUS` source revalidation backlog

## 2026-06-04 Graduate Statistics Checklist Inventory

- 將統計處 graduate family 正式補回 `student-migration-checklist.md`：
  - `StatGraduateStudent` / `學2-1`
  - `StatUniversityGraduateStudent` / derived `學2-2`
- reverse analysis 重點：
  - legacy 沒有獨立 `FrmStatGraduateStudent` 或 `FrmStatUniversityGraduateStudent` importer；`學1-1` 與 `學2-1` 共用 `ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs`。
  - `Procedure.OpenData.Student.Stat.STAT_STUDENT_STATISTICS` 與 AgentMain UI 都明示這個 WinForms 入口是「統計處大專校院學生人數資料(含畢業生)」。
  - `FrmStatStudentStatistics.Initial()` 依檔名 `學生人數` / `畢業生` 決定 `StudentStatus=Normal/Graduate`；同一支 importer 也會在 header parsing 中額外展開 `MinorGraduate` / `DoubleMajorGraduate` rows，全部寫進 `STAT_STUDENT_STATISTICS`。
  - 目前 CLI packet `stat-student-statistics/` 只關閉 `學1-1` 的 Normal path；contract 也明寫 `report.code=學1-1`，並註記七年一貫 graduate exclusion 不適用於這張 slice。這表示 graduate mode 還沒有被 CLI closeout。
  - raw `SRC-STAT-P3` workbook 只有 `學2-1`，沒有 `學2-2` worksheet；`學2-2` 對應的是 `OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW`，由同一批 `STAT_STUDENT_STATISTICS` graduate rows 聚合而成，不是獨立 importer / raw source。
- 因此後續實作策略應把 `學2-1` + derived `學2-2` 當成 shared-slice extension，不能因為 `STAT_STUDENT_STATISTICS / 學1-1` 已完成就把 graduate family 誤判為 done。

## 2026-06-04 Graduate Shared-Slice Implementation

- 已在 shared CLI `student-stat-student-statistics import` 補上 graduate mode：
  - reader 新增 `學2-1` raw grouped-header compatibility path；
  - normalization config 新增 `學2-1` mapping，輸出 graduate canonical flat headers；
  - business rules 會預設 `SEMESTER=2`，並把每列展成 `Graduate` / `MinorGraduate` / `DoubleMajorGraduate` × `Male/Female` 六列；
  - `學1-1` Normal 與 `學2-1` Graduate 現在靠 header-map mode selection 共用同一支 command。
- 補上的 automated coverage：
  - Python normalization test：`學2-1` grouped-header flatten；
  - unit tests：graduate header selection、六列展開、`SEMESTER=2`、total mismatch、七年一貫 exclusion；
  - integration tests：raw grouped 與 normalized flat graduate workbook reader；
  - functional test：raw `學2-1` 透過 shared importer end-to-end 產生六筆 write-plan rows。
- 真實 workbook revalidation：
  - `學2-1` materialized header matrix 必須鎖成 `row1=10 / row2=10 / row3=18 / row4=16`；如果把 title/unit 視覺上想成全寬 18 欄，Python normalizer 會直接 `HeaderRowNotFound`。
  - 修正 config 後，真實 `SRC-STAT-P3 / 學2-1` normalization 已成功，`dataRowCount = 8606`。
  - implementation 當下，後續 JSON replay 曾卡在環境層 `UniversityLookupUnavailable`（local lookup connection `sa` login failure），失敗點發生在 `Validate` 之後、`ApplyBusinessRules` 之前，尚未形成 graduate semantic mismatch evidence。
- 新增 contract / narrative：
  - `../../contracts/student-stat-graduate-student-statistics.contract.yaml`
  - `../../contracts/narratives/student-stat-graduate-student-statistics.md`
- implementation 當下尚未做 closeout 的部分：
  - 真實 workbook JSON replay；
  - local / shared bootstrap MSSQL acceptance；
  - `學2-2` derived university-view parity 驗證。

## 2026-06-04 Graduate Shared-Slice Closeout

- acceptance environment root cause 已釐清並關閉：
  - earlier `UniversityLookupUnavailable` 來自 repo-root stale `appsettings.local.json`，不是 graduate importer logic；
  - accepted path 改成 bootstrap run-dir `appsettings.local.json`；
  - workbook 雖然位於 114 年度 source folder，下游 period lookup 仍必須依 sheet data seed `113/2=PERIOD-113-2`。
- shared bootstrap acceptance DB `IPWEB_STAT_GRADUATE_STUDENT_IT` 已完成 smoke + replay：
  - school-list seed `150` active rows；
  - real-workbook JSON replay `8606 -> 51636`，`issues=0`；
  - MSSQL committed detail rows `51636`，`RPT_SEQ=0..51635`，`SEQ_RPT.NOW_VALUE=51636`；
  - `148` distinct `UNIVERSITY_KEY`；
  - `3757` distinct `(UNIVERSITY_KEY, DEPARTMENT_ID)`。
- exact `(STATUS, GENDER)` totals parity 已固定：
  - `Graduate / Male = 124182`
  - `Graduate / Female = 134498`
  - `MinorGraduate / Male = 985`
  - `MinorGraduate / Female = 2005`
  - `DoubleMajorGraduate / Male = 841`
  - `DoubleMajorGraduate / Female = 1430`
- derived `學2-2` university aggregation 也已同 slice closeout：
  - 以 committed `STAT_STUDENT_STATISTICS` raw rows 聚出 `D_6..D_14`
  - write-plan / DB grouped parity `0` mismatches across `148` universities
  - graduate family `學2-1` + derived `學2-2` 因此正式升為 `CLI_DONE`。

## 2026-06-03 Accommodation Source Revalidation

- 原本 student docs 把下一張直接排成 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。
- 重新比對 legacy form、raw workbook、split derivative 與 ERD view 後，確認這個對位不能直接進 implementation：
  - `FrmSirdAccommodationStatus` 需要 flat `學期`、`學生類別`、`申請學校宿舍人數(男/女)`，並把每筆來源列展開成 `DORMITORY_TYPE=A/B/C/D` × `GENDER=Male/Female` 的 8 筆 target rows。
  - 統計處 `TO平台PART3` 的 `校8 ` / `校9` raw sheets，以及 `樞紐/第一階段/4.校務類` split `資訊公開彙整` 檔，都只有 school-level aggregate shape，沒有 `學期`、`學生類別`、`申請學校宿舍人數(男/女)`。
  - accommodation 相關 derivative / QA workbook 目前也只找到 `校8` / `校9`；雙方校庫 `校務類.xlsx` 沒有 `校8` / `校9` sheets。
  - 這些已知 shape 與 legacy `FrmStatAccommodationStatus` / `STAT_ACCOMMODATION_STATUS` 完全對齊；repo 內 `STAT` accommodation views 也直接以 `校8` / `校9` 做說明。
- 因此本輪沒有直接實作 CLI slice，而是先把 `SIRD_ACCOMMODATION_STATUS` 在 student shared docs 中降回 `SOURCE_NEEDS_CONFIRMATION`，避免後續 session 照著錯誤來源開工。
- 後續 follow-up：
  - 繼續找真正符合 `FrmSirdAccommodationStatus` flat schema 的權威 source；
  - 釐清 `STAT_ACCOMMODATION_STATUS` 是否需要在 school family rollout board 補追蹤。

## 2026-06-03 SOP / Gate Hardening

- 將近期 `學12-*`、`學13`、`學14` 反覆踩到的五類高風險規則，正式提升到：
  - `src/cli/docs/shared-workbook-normalization/migration-sop.md`
  - `src/cli/docs/student/report-migration/stat-implementation-gates.md`
- 五類規則都改成 **conditional guardrails**，要求每張 slice 明確標記 `apply` 或 `skip`，不可直接複製前一張 slice 的 fix：
  - materialized header matrix；
  - verification-only totals / subtotals；
  - same-pipeline derived summary；
  - identifier / text parity（如 `UniversityCode.FromText`、Unicode NFKC）；
  - bootstrap run-dir / config precedence。
- 補強目的：讓 `/new` 後的新 session 可以靠 shared SOP + student gates 正常續跑下一張 migration，不必只依賴最近 packet / handoff 的短期記憶。

## 2026-06-03 STAT Slice `學14`

- 新增 `student-stat-drop-out-student-statistics import`，對應 legacy `FrmStatDropOutStudentStatistics`。
- 完成 `學14` reverse analysis：
  - `FrmStatDropOutStudentStatistics` 才是 SSOT，因為 legacy 先寫 detail table，再 group derive `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS`。
  - `FrmStatUniversityDropOutStudentStatistics` 缺 `DROPOUT_STATUS`，只保留 historical artifact / verification context。
  - after-111 summary view 直接從 detail table 聚合，進一步證明 summary 不能獨立成第二支 importer。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-stat-drop-out-student-statistics`：
  - 對齊 row 1 title / row 2 unit / row 3~5 grouped headers / row 6 data start 的 raw shape。
  - canonicalize `系所名稱 -> 科系名稱`、`學制名稱 -> 班次`、`日間/進修 -> 日夜別`、`學制 -> 等級別`、`學校代號 -> 學校代碼`、`科系代號(113版) -> 科系代碼`。
  - 保留 `學期間退學人數總計`、`學生自請退學小計`、`學校勒令退學小計` 供驗證使用，但不落表。
- 補上 CLI command、unit / integration / functional tests、Python normalization test、contract、narrative 與 packet docs。
- 這張 slice 額外鎖住六個高風險邊界：
  - `學期間退學人數總計` 必須等於 `學生自請退學小計 + 學校勒令退學小計`；
  - `學生自請退學小計` 必須等於 `L001..L007`，`學校勒令退學小計` 必須等於 `L008..L012`；
  - university summary rows 必須由 detail rows 在同一 pipeline group derive；
  - `DROPOUT_STATUS` 保留 legacy token `StudentInitiatedSuspend` / `UniversityOrderedSuspend`；
  - `NormalizeUniversityId()` 必須沿用 `UniversityCode.FromText`，保留 `1R04` 這類 alphanumeric school ids；
  - `DEPARTMENT_NAME` 必須做 Unicode NFKC，否則 JSON artifact 與 SQL `varchar(100)` persisted value 會失去 ordered parity。
- 真實 normalization 結果：
  - data rows `38989`
  - periods `113/1=19542`, `113/2=19447`
  - data checksum `0a2b4a6b8894b190fb5ef54fff86b92b838e34660853d83efe0959592be791a9`
  - normalized workbook SHA-256 `ef77c90e554c4ab8a39025ca1c4b86cb8f5e90d03a9ae4591c24ba2cd2f7a5a6`
- shared bootstrap acceptance 結果：
  - database `IPWEB_STAT_DROP_OUT_STUDENT_IT`
  - school seed selected `150` active rows
  - JSON / MSSQL replay `38989 -> 545896`
  - detail `506857` rows、summary `39039` rows
  - detail `RPT_SEQ=0..506856`、summary `RPT_SEQ=0..39038`
  - `148` distinct `UNIVERSITY_KEY`、`2913` distinct `DEPARTMENT_ID`
  - `SEQ_RPT.NOW_VALUE=545896`
  - `summary_parity=0`
  - semantic parity：`student_total=2149724`、`StudentInitiatedSuspend=29608`、`UniversityOrderedSuspend=53791`、`dropout_total=83399`
  - dual-table ordered parity hashes：detail `4a1a28de6263bc9ad1053f8dcea9350178443ee8479d08e0d8770d1e4db0d99d`、summary `dcbf0d906f783481a4288b9715eeea11ca6839dc7473f520da3a386c31102491`
- 下一張 handoff 改回 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。

## 2026-06-03 STAT Slice `學13`

- 新增 `student-stat-suspend-student-statistics import`，對應 legacy `FrmStatSuspendStudentStatistics`。
- 完成 `學13` reverse analysis：
  - `FrmStatSuspendStudentStatistics` 才是 SSOT，因為 legacy 先寫 detail table，再 group derive `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS`。
  - `FrmStatUniversitySuspendStudentStatistics` 與學基庫 `休學(全)` 都只保留 verification context，不新增第二支 importer。
  - raw workbook 路徑雖位於 `114年度`，但資料列實際全數落在 `113/2`。
- 在 `src/cli/config/student-normalization.headers.json` 新增 `student-stat-suspend-student-statistics`：
  - 對齊 row 1 title / row 2 unit / row 3~5 grouped headers / row 6 data start 的 raw shape。
  - canonicalize `系所名稱 -> 科系名稱`、`學校代號 -> 學校代碼`、`科系代號(113版) -> 科系代碼`。
- 補上 CLI command、unit / integration / functional tests、Python normalization test、contract、narrative 與 packet docs。
- 這張 slice 額外鎖住五個高風險邊界：
  - `SuspendTotal` 只能作 16 個原因欄位的 arithmetic verification，不能落成 pseudo-row；
  - university summary rows 必須由 detail rows 在同一 pipeline group derive；
  - `NormalizeUniversityId()` 必須沿用 `UniversityCode.FromText`，保留 `1R04` 這類 alphanumeric school ids；
  - `DEPARTMENT_NAME` 必須做 Unicode NFKC，否則 JSON artifact 與 SQL `varchar(100)` persisted value 會失去 ordered parity；
  - shared bootstrap school seed 需補最小 `extra-school-list.xlsx`，覆蓋 `1148` / `1195` / `1R04`。
- 真實 normalization 結果：
  - data rows `18986`
  - data checksum `4f140f0c3c84cb9becee773750995d13a249ae4f45cba5f51f1a8f516f2eb70e`
  - normalized workbook SHA-256 `85b022623c7c1dc13d79f32d419573ce63919b90e1a38a85f1bb021204aaf41f`
- shared bootstrap acceptance 結果：
  - database `IPWEB_STAT_SUSPEND_STUDENT_IT`
  - school seed selected `150` active rows
  - JSON / MSSQL replay `18986 -> 348092`
  - detail `322762` rows、summary `25330` rows
  - detail `RPT_SEQ=0..322761`、summary `RPT_SEQ=0..25329`
  - `148` distinct `UNIVERSITY_KEY`、`2902` distinct `DEPARTMENT_ID`
  - `SEQ_RPT.NOW_VALUE=348092`
  - `summary_parity=0`
  - `suspend_total_rows=0`
  - dual-table ordered parity passed
- 下一張 handoff 改回 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。

## 2026-06-02 STAT Slice `學12-3`

- 新增 `student-stat-university-registration-rate-statistics import`，對應 legacy `FrmStatUniversityRegistrationRateStatistics`。
- 完成 `學12-3` reverse analysis：
  - raw workbook 是 title row + unit row + flat header row；
  - source 沒有 `學期` / `是否公布註冊率` / `招生特色說明資訊網` 欄；
  - legacy 沒有 Published filter，且 target DDL 沒有 `WEB_SITE` / `DNS` / `LEVEL` 欄。
- 完成 normalization closeout：
  - `src/cli/config/student-normalization.headers.json` 新增 `student-stat-university-registration-rate-statistics` mapping；
  - 真實 `學12-3` title / unit merged range materialize 後是 `6` 欄；
  - raw header 第 6 欄真值是 `各學制招生特色說明`，normalized canonical header 為 `各校招生特色說明`。
- 完成 focused tests：
  - unit `8`
  - integration `2`
  - functional `5`
  - python normalization `1`
- 真實 normalization 結果：
  - `146` rows
  - data checksum `17dfacc4c97c6e97063e763c657f57ce534ea2074546c54b41ce6cdf0cb62425`
  - normalized workbook SHA-256 `63b89163b1741c1bfd904129016a2f99a5bf35f17f48ec4b06e024df6b5fa2ff`
- 真實 JSON replay 結果：
  - shared bootstrap lookup appsettings
  - `sourceRowCount=146`
  - `preparedRowCount=146`
  - `issues=0`
  - `146` distinct `UNIVERSITY_KEY`
- shared bootstrap closeout 結果：
  - DB `IPWEB_STAT_UNIVERSITY_REG_RATE_IT`
  - deterministic school seed `147` rows
  - JSON / MSSQL replay `146 -> 146`
  - `RPT_SEQ=0..145`
  - `SEQ_RPT.NOW_VALUE=146`
  - `146` distinct `UNIVERSITY_KEY`
  - `UNI-1085` rows `1`
  - `146` distinct `UNIVERSITY_REGISTRATION_KEY`，長度全為 `12`
  - write-plan / DB ordered parity 通過
- `學12-3` 已正式升為 `CLI_DONE`；student 線下一張新 slice 維持 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。

## 2026-06-02 STAT Slice `學12-1`

- 新增 `student-stat-department-registration-rate-statistics import`，對應 legacy `FrmStatDepartmentRegistrationRateStatistics`。
- 完成 `學12-1` reverse analysis：
  - raw workbook 是 title row + unit row + flat header row；
  - `註冊率調整規則` 是 upstream rule evidence，不進 importer runtime；
  - legacy 只在 `Published == "1"` 時寫 target table。
- 完成 normalization remediation：
  - `src/cli/config/student-normalization.headers.json` 新增 `student-stat-department-registration-rate-statistics` mapping；
  - 真實 `學12-1` title / unit merged range materialize 後只有 `11` 欄，不是先前假設的 `19` 欄；
  - canonical header `是否公布註冊率(1:公布2:不公布)` 需去掉中間空白，才能與 normalized output 對齊。
- 完成 focused tests：
  - unit `7`
  - integration `2`
  - functional `5`
  - python normalization `1`
- 真實 normalization 結果：
  - `8023` rows
  - data checksum `42e6c085184323452a85dd57d5050ab1a61bde61b979b62ca2c1679b574ca55e`
  - normalized workbook SHA-256 `ecb830189a69b3043516ecd363f0bf3d6c3fac5d0cf7ee8f05033b5444ec9680`
- 真實 JSON replay 結果：
  - temporary lookup DB `IPWEB_STAT_DEPT_REG_RATE_LOOKUP_IT`
  - `SYS_B_UNIVERSITY` 以 `UNI-<UNIVERSITY_ID>` 形式 seed
  - `SYS_B_PERIOD` 補 `114/1 -> PERIOD-114-1`
  - `sourceRowCount=8023`
  - `preparedRowCount=7991`
  - `issues=0`
  - `145` distinct `UNIVERSITY_KEY`
- row delta 說明：
  - `18` unpublished rows 依 legacy skip
  - `14` published rows 因 `UNIVERSITY_ID = 1085` 在 temp lookup DB 無 `ACTIVE='Y'` 對應而 skip
- local scratch MSSQL acceptance 結果：
  - DB `IPWEB_STAT_DEPT_REG_RATE_ACCEPTANCE_IT`
  - `7991` target rows
  - `RPT_SEQ=0..7990`
  - `SEQ_RPT.NOW_VALUE=7991`
  - `145` distinct `UNIVERSITY_KEY`
- shared bootstrap closeout 結果：
  - DB `IPWEB_STAT_DEPT_REG_RATE_IT`
  - deterministic school seed `147` rows，`UNI-1085` 已回復為有效 lookup
  - JSON / MSSQL replay `8023 -> 8005`
  - `RPT_SEQ=0..8004`
  - `SEQ_RPT.NOW_VALUE=8005`
  - `146` distinct `UNIVERSITY_KEY`
  - write-plan / DB ordered parity 通過
- `學12-1` 已正式升為 `CLI_DONE`；student 線下一張新 slice 回到 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。

## 2026-06-02 STAT Slice `學12-2`

- 新增 `student-stat-system-registration-rate-statistics import`，對應 legacy `FrmStatSystemRegistrationRateStatistics`。
- 完成 `學12-2` reverse analysis：
  - raw workbook 是 title row + unit row + flat header row；
  - source 沒有 `學期` / `是否公布註冊率` / `招生特色說明資訊網` 欄；
  - legacy 直接寫死 `WEB_SITE = "-"`，且 `REGISTER_PERCENT` round 到 `4` decimals。
- 完成 normalization closeout：
  - `src/cli/config/student-normalization.headers.json` 新增 `student-stat-system-registration-rate-statistics` mapping；
  - 真實 `學12-2` title / unit merged range materialize 後是 `8` 欄；
  - title 文字必須對齊 `...各學制新生註冊率 (含境外生)`，且 raw header 要保留 `境外新生實\n際註冊人數` wrapped token。
- 完成 focused tests：
  - unit `7`
  - integration `2`
  - functional `5`
  - python normalization `1`
- 真實 normalization 結果：
  - `720` rows
  - data checksum `08c425c2aceefc68dc7e28cc69eb82358c94cf94297ebd24ae7c071291495a73`
  - normalized workbook SHA-256 `198f5563710052b90d2a960baa06ea4d5b377a7767f05b4cf234c32d6ad509f6`
- 真實 JSON replay 結果：
  - shared bootstrap lookup appsettings
  - `sourceRowCount=720`
  - `preparedRowCount=720`
  - `issues=0`
  - `146` distinct `UNIVERSITY_KEY`
  - `WEB_SITE='-'` on every row
- shared bootstrap closeout 結果：
  - DB `IPWEB_STAT_SYSTEM_REG_RATE_IT`
  - deterministic school seed `147` rows
  - JSON / MSSQL replay `720 -> 720`
  - `RPT_SEQ=0..719`
  - `SEQ_RPT.NOW_VALUE=720`
  - `146` distinct `UNIVERSITY_KEY`
  - `UNI-1085` rows `5`
  - `720` distinct `SYSTEM_REGISTRATION_KEY`，長度全為 `12`
  - write-plan / DB ordered parity 通過
- `學12-2` 已正式升為 `CLI_DONE`；student 線下一張新 slice 維持 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。

## 2026-05-30 STAT Slice `學3-1~4` / `學3-5` / `學3-7` closeout

- 完成 `STAT_FOREIGN_STUDENT_STATISTICS` 的 shared bootstrap closeout，正式升為 `CLI_DONE`。
- 將 slice SOP 從 raw workbook compatibility path 收斂成 normalized-workbook primary path：
  - `src/cli/tools/normalize_student_excel.py`
  - `src/cli/config/student-normalization.headers.json`
  - 三份 normalized workbooks：current / graduate / by-grade
- 補齊真實 workbook shape 與 test coverage：
  - `學3-1~4` 真實 current identity headers 使用 `外生-計/男/女` 等 hyphenated aliases
  - `學3-5` / `學3-7` 真實為 4-row grouped-header sheets，資料自 row `5` 開始
  - focused tests：unit `13`、integration `5`、python normalization `2`
- 真實 normalization / JSON acceptance 結果：
  - `學3-1~4 = 9642` source rows -> `144630` prepared rows
  - `學3-5 = 6612` source rows -> `52896` prepared rows
  - `學3-7 = 29124` source rows -> `232992` prepared rows
  - total `45378 -> 430518`
- shared bootstrap acceptance DB：
  - DB `IPWEB_STAT_FOREIGN_STUDENT_IT`
  - deterministic school seed `149` rows，實際使用 `147` 所學校
  - `RPT_MST_KEY = RPTMST1141`
  - `SEQ_RPT.NOW_VALUE = 430518`
- 這次 closeout 揭露 production-only bug：
  - HEIP `STAT_FOREIGN_STUDENT_STATISTICS` 的 PK 是 `RPT_SEQ`
  - 三次 sequential imports 不能沿用每次 write plan 的零起點 `RptSeq`
  - `SqlStatForeignStudentStatisticsPersistence` 已改為從 allocated `SEQ_RPT` key range 回推 persisted `RPT_SEQ`
- 最終 acceptance：
  - `430518` committed rows
  - `RPT_SEQ=0..430517`
  - `DATA_TYPE` split `PERCENTAGE=144630`, `NATION=285888`
  - `(DATA_TYPE, IDENTITY_STATUS, GENDER, GRADE)` grouped parity `95/95` matched
- foreign closeout 完成後，student 線下一張新 slice 回到 `SIRD_ACCOMMODATION_STATUS` / `校8`, `校9`。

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

## 歷史啟動決策（各批契約已有裁定）

尚未收斂的決策：
- 各表冊的目標資料表、business key、upsert 規則與 LOG 規則。
- source workbook 的權威路徑與年度驗收樣本。
- 是否再補獨立的 student preprocessor contract YAML；目前先以 slice contract + normalization schema refs 管理。

## 歷史下一步（目前以本文首節為準）

1. 在學生fullreview PASS／commit `a2afc643d0a9535bdc4ffbc2c216b739d2868daa` 已完成，in-scope importer待辦0。
2. 休退學JSONartifact schema與oracle lexical保留已修正，四red→green／全CLI708、Python84與重播PASS，commit `54c186f7118e58114a549cf0414948ddd3e7df37` 已完成。
3. 正式CITY／SYS_HEIP reference與SQL到位，新DB同source全schema/numeric/coverage/rollback重播，当前正式NOT_RUN；已完成舊slice全域stage職責補審另follow-up。

在學生實作commit `a2afc643d0a9535bdc4ffbc2c216b739d2868daa`；四排除與兩取代維持使用者決策，in-scope pending0。

休退學artifact identity與oracle原空白保留收尾：[修正packet](studb-artifact-identity/)，完整CLI708／Python84／source重播PASS，正式reference NOT_RUN。

artifact身份／lexical oracle修正commit `54c186f7118e58114a549cf0414948ddd3e7df37`，全review PASS；僅保留正式reference／SQL新庫重播與既有全域role補審follow-up。

## 2026-10-01 StatStudent Normal／Graduate角色與實作修正

contract1.2.2：Rules sourcegrain＋typed男女pairs、Shape2／6target、stageprivateparser、readonlyperiodQueryDTO且SQLexact；原先Normal後Graduate主鍵0撞錯已真實red，Commit沿SEQ_RPT keychecked−1修復，JSONlocalindex不變。DataModel STATUS/COUNT nullable與21schema一致，上游numeric不變。正式role5red、SEQ5red、schema2red後fill，每次freshRoslyn0err26/182／reviewPASS，再fullCLI756／Python84／build0error。149來源衍生reference覆盖147／148source校；真實9642→19284及8606→51636、independent完整source/JSONbeforeafter；DB两輪141840、21欄/6+2numeric桶／continuouskeysSEQ、实际failedBulkjointrollback与duplicateperiodfailstop无writePASS。正式reference／HEDBdeferred不升格。其他25pipeline本輪role/helper仍待核，勿以本批或舊CLI_DONE聲稱全體架構已完成。[packet](stage-role-audit-2026-10-01/stat-student/)／[auditboard](stage-role-audit-2026-10-01/audit-board.md)。

StatStudent role／correctness完整SOP commit：`e0e051437a3435e9383ea4b5368e031dd3e578a1`；第二人finalreview PASS，下一Retention。

## 2026-10-01 學16就學穩定率角色與實作修正

contract0.3.0／QA先review、formal14red＋controls後fill；Rules accepted school＋typedmetrics，Shape擁有五system codes／STUDB targets，report-only parser private，period readonly QueryService exactSQL，Prepare technicalonly。修正重複匯入RPT_SEQ碰非identityPK（同transaction SEQ_RPT allocatedcheckedkey−1）與超Int32 count漏UnexpectedImportError。FreshRoslyn26/182 semantic0errors／architecturegate獨立PASS才fullCLI786／Python84／build0。真實147×18rawtokens保持、same before/after完整JSONexact301；149fixture覆盖147source，two-runDB602／17欄／5numeric桶／SEQcontinuous、actualBulkjointrollback、duplicateperiodfailstop零writePASS。formalreferenceNOT_RUN。Finalcloseout review PASS，scope外與historicalCLI_DONE不升格全體架構PASS。[packet](stage-role-audit-2026-10-01/retention/)；其餘24pipeline仍依SOP，下一STAT休學／退學family。

Retention role／correctness完整SOP commit：`19881dafe6f1cebe8f4defc0633b40ee25f8a088`；第二人finalreview PASS，下一STAT休學／退學family。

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
