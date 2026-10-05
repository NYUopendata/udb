# School Migration Checklist

Document metadata:
- Version: 1.19.0
- Status: active
- Last updated: 2026-10-06
- Changelog:
  - 1.3.0 / 2026-05-21: Moved the school rollout board to `school/report-migration/`.
  - 1.2.0 / 2026-05-20: Added school17 acceptance DB dependency inventory and evidence tier closeout.
  - 1.1.0 / 2026-05-20: Recorded school17 container MSSQL acceptance and promoted the pilot slice to `CLI_DONE`.
  - 1.0.0 / 2026-05-20: Established the school-series rollout board and recorded 校17 as the first shared-SOP pilot slice.

## Scope

目前以machine-readable清單1.19為權威：校16最新兩原件43/60完成，雙輪/2CHECK rollback retry/root獨立PASS，final310rows／identity413／SEQ0。identity1_1為synthetic overlay，正式metadata/reference未驗、nonidentity target不支援；rollbackgap如實保留不reseed。下一張校17先audit現source/SOP gaps，保existing importer。[驗收](member-of-the-board-relatives-by-blood/acceptance-2026-10-06.md)。

歷史校15：校15 HEDB268/TVEDB168完成，2JSON/6SQL/2CHECK rollback retry與root獨立PASS，final1309/SEQ1309。HEDB row139兩字CP950不可逆SQL投影明示，source/JSON/DataTable原字保留、不稱Unicode全等價；正式Framework runtime/schema/reference未驗，nonidentity技術差異保留。下一張校16。[驗收](foreign-language-teacher-and-student/acceptance-2026-10-06.md)。

校14資料匯入已完成但HTTP/問題xlsx deferred，不稱UI全等價，[驗收](sird-opendata-website-list/acceptance-2026-10-06.md)。

校13董事／監察人兩來源已完成，[驗收](sird-director-and-supervisor-list/acceptance-2026-10-06.md)。

校12學雜費減免人數兩個113跨期原件已完成，[驗收](tuition-and-miscellaneous-fees-exemption/acceptance-2026-10-06.md)。

校10／11三核准flat來源已完成，兩技專校10缺期或grain不同來源排除；[驗收](sird-assistances-for-student/acceptance-2026-10-06.md)。

校8／9已完成指定114兩profile共329列新版SOP補验，[验收](stat-accommodation-status/acceptance-2026-10-06.md)。以下为历史進度。

2026-10-05：校7指定114原件217列×6＝1302列，147校22縣市；有效RED／真Roslyn／JSON／雙輪／真CHECK回滾重試與root独立14欄及六sum重算PASS，final3907含sentinel／SEQ3907。identity overlay及synthetic refs，下一張校8由root派發。[驗收](stat-university-area-of-land/acceptance-2026-10-05.md)。

2026-10-05：校6指定114原件147列完成動態年度、7decimal/3int、21欄JSON／雙輪／真CHECK回滾重試及root獨立原件重算；final442含sentinel／SEQ442。identity overlay及synthetic refs，下一張校7。[校6驗收](stat-university-libeary-avg-fee/acceptance-2026-10-05.md)。

2026-10-05：校5指定114原件147×23＝3,381列，有效RED、真Roslyn、JSON／雙輪／真CHECK回滾重試及root獨立原件逐欄重算PASS；final10,144含sentinel／SEQ10,144。identity overlay及synthetic refs，下一張校6。見[校5驗收](stat-university-libeary/acceptance-2026-10-05.md)。

2026-10-05：校4四個113/2、114/1平面原件完成有效RED、真Roslyn、4JSON／雙輪／各rollback/retry及root獨立重算；final4,912含sentinel／SEQ4,912。限定CP950與identity離線overlay、synthetic references，下一張校5。見[校4驗收](moe-lecture-info/acceptance-2026-10-05.md)。以下為歷史slice狀態。

2026-10-05：校3完成114高教5,713→57,130／技專3,104→31,010，兩JSON／雙輪／各來源回滾重試／root獨立重算PASS；final264,421含sentinel、SEQ290,872。限定YEAR離線overlay、有限numeric display與synthetic reference，正式schema衝突未解；下一張校4。見[校3驗收](graduate-credit-structure/acceptance-2026-10-05.md)。

2026-10-05：校2已在school worktree完成113高教11,496列／技專7,061列的離線遷移；兩JSON、連續雙輪37,114筆、各自rollback/retry與root獨立重算PASS。正式schema/reference未驗，當時下一張校3。見[校2驗收](compulsory-course-credits/acceptance-2026-10-05.md)。

2026-10-05 更新：校1-1已依契約0.6完成指定真來源、隔離庫與synthetic reference驗收，為CLI_DONE；2JSON／雙輪6038列／兩profile各自回滾及retry均PASS，最終9057業務列＋1sentinel、SEQ9057。NBSP轉一般空白，CLI保留相容字、SQL沿用既有轉換。正式schema／reference未驗；校1-2亦已完成離線驗收，當時下一張為校3。詳見[驗收紀錄](school11-acceptance-2026-10-05.md)。

完整校務類18個暫定表冊身分及排序見[2026-10-03盤點](inventory-2026-10-03.md)。初版RED缺口及補救證據保留；校17歷史DONE不能當本輪新版SOP通過。

這份 checklist 是目前 school / 課程網 CLI migration 的 active rollout board，位於 school report-family root。

Shared SOP：`../../shared-workbook-normalization/migration-sop.md`

Machine-readable checklist：`school-migration-checklist.yaml`

## Status Legend

- `DISCOVERED`：已完成盤點，確認這張表在 migration 範圍內。
- `CLI_PENDING`：contract、實作或 acceptance gate 尚未全部關閉，不能標記完成。
- `CLI_DONE`：shared SOP 所需 gate 已完成，包含 row/value/numeric MSSQL acceptance。

## Slice Checklist

| Report | Legacy source | Target tables | State | Evidence state | Next action |
| --- | --- | --- | --- | --- | --- |
| `school_1_1` / `校1-1` | `FrmSirdSchoolFeesChargesStandards.cs` | `SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS` | `DISCOVERED`, `CLI_DONE` | 契約0.6／RED→GREEN／架構review／2JSON／真來源雙輪SQL／兩profile回滾重試／獨立review PASS；限定隔離schema及模擬reference | 本slice完成；正式metadata/reference不在本離線作業範圍，禁止正式DB連線；校1-2已完成，當時下一張為校3。 |
| `school_1_2` / `校1-2` | `FrmMoeTuitionFeeStandard.cs` | `MOE_TUITION_FEE_STANDARD` | `DISCOVERED`, `CLI_DONE` | 114高教74→1184、技專73→285；雙輪、各自rollback/retry；模擬參照的離線SQL驗收完成 | [驗收紀錄](moe-tuition-fee-standard/acceptance-2026-10-05.md)，正式schema/identity未驗。 |
| `school_2` / `校2` | `FrmSirdCompulsoryCourseCredits.cs` | `SIRD_COMPULSORY_COURSE_CREDITS` | `DISCOVERED`, `CLI_DONE` | 113兩真來源；有效RED、Roslyn、2JSON、雙輪、兩來源各rollback/retry、root獨立重算PASS；synthetic reference | [驗收](compulsory-course-credits/acceptance-2026-10-05.md)，正式schema/identity/reference未驗；當時下一張校3。 |
| `school_3` / `校3` | `FrmSirdGraduateCreditStructure.cs` | `SIRD_GRADUATE_CREDIT_STRUCTURE` | `DISCOVERED`, `CLI_DONE` | 114兩原件；有效RED＋numeric增量RED、雙段SEQ/AREA gaps、2JSON、雙輪、各rollback/retry、root獨立PASS | [驗收](graduate-credit-structure/acceptance-2026-10-05.md)；YEAR overlay／正式schema未解，下一張校4。 |
| `school_4` / `校4` | `FrmMoeLectureInfo.cs` | `MOE_LECTURE_INFO` | `DISCOVERED`, `CLI_DONE` | 四原件113/2及114/1；有效RED、29types真Roslyn、4JSON、雙輪、各rollback/retry、root獨立PASS；CP950/identity與synthetic refs | [驗收](moe-lecture-info/acceptance-2026-10-05.md)；正式schema/reference未驗，下一張校5。 |
| `school_5` / `校5` | `FrmStatUniversityLibeary.cs` | `STAT_UNIVERSITY_LIBEARY` | `DISCOVERED`, `CLI_DONE` | 114原件147×23項；82.NET/14Python RED、30types真Roslyn、JSON/雙輪/rollback/retry/root獨立PASS | [驗收](stat-university-libeary/acceptance-2026-10-05.md)；正式schema/identity/reference未驗，下一張校6。 |
| `school_6` / `校6` | `FrmStatUniversityLibearyAvgFee.cs` | `STAT_UNIVERSITY_LIBEARY_AVG_FEE` | `DISCOVERED`, `CLI_DONE` | 114原件147列；163.NET/14Python RED、29types真Roslyn、JSON/雙輪/rollback/retry/root獨立PASS | [驗收](stat-university-libeary-avg-fee/acceptance-2026-10-05.md)；正式schema/identity/reference未驗，下一張校7。 |
| `school_10`／`school_11` | `FrmSirdAssistancesForStudent.cs` | `SIRD_ASSISTANCES_FOR_STUDENT` | `DISCOVERED`, `CLI_DONE` | 三核准flat profiles；3JSON、雙輪、各回滾重試、root獨立PASS；歷史RED補救分列 | [驗收與排除來源](sird-assistances-for-student/acceptance-2026-10-06.md)；下一張校12。 |
| `school_12` | `FrmTuitionAndMiscellaneousFeesExemption.cs` | `MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION` | `DISCOVERED`, `CLI_DONE` | 兩flat113跨期整本；2JSON、雙輪、各回滾重試、root獨立PASS | [驗收](tuition-and-miscellaneous-fees-exemption/acceptance-2026-10-06.md)；下一張校13。 |
| `school_13` | `FrmSirdDirectorAndSupervisorList.cs` | `SIRD_DIRECTOR_AND_SUPERVISOR_LIST` | `DISCOVERED`, `CLI_DONE` | 兩flat114來源；CURRENT/原日期/四role、雙輪及各回滾重試、root獨立PASS | [驗收](sird-director-and-supervisor-list/acceptance-2026-10-06.md)；下一張校14。 |
| `school_14` | `FrmSirdOpenDataWebSiteList.cs` | `SIRD_OPENDATA_WEBSITE_LIST` | `DISCOVERED`, `CLI_DONE` | 資料匯入完成；HTTP/問題xlsx deferred，不宣稱UI全等價；雙輪回滾重試/root PASS | [驗收](sird-opendata-website-list/acceptance-2026-10-06.md)；下一張校15。 |
| `school_15` | `FrmForeignLanguageTeacherAndStudent.cs` | `SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC` | `DISCOVERED`, `CLI_DONE` | HEDB268/TVEDB168；兩字CP950有損SQL投影明示、Framework未驗；雙輪回滾/root PASS | [驗收](foreign-language-teacher-and-student/acceptance-2026-10-06.md)；下一張校16。 |
| `school_16` | `FrmMemberOfTheBoardRelativeByBlood.cs` | `sird_member_of_the_board_relatives_by_blood` | `DISCOVERED`, `CLI_DONE` | 43/60、JSON9/SQL10、identity synthetic、SEQ0/gap明示、root PASS | [驗收](member-of-the-board-relatives-by-blood/acceptance-2026-10-06.md)；正式metadata未驗、nonidentity不支援。 |
| `school_17` / `校17` | `FrmStatTeacherTeachingRatio.cs` | `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`, `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION` | `DISCOVERED`, `CLI_DONE` | contract、reverse analysis、schema guard、functional/unit tests、156 JSON acceptance、container MSSQL acceptance、verifier output 已記錄 | 作為後續 school slice 的 shared-SOP reference slice。 |

## Gate Snapshot: 校17

- [x] Contract entry exists and remains machine-readable.
- [x] Legacy form/table equivalence is reviewed.
- [x] Source headers are locked for legacy flat headers and 校17 course-network header block.
- [x] XLSX DTO、business row、write plan、persistence data model 已分層。
- [x] Persistence adapters cover JSON artifact provider 與 MSSQL dual-table bulk insert.
- [x] DataTable column order、non-nullability、string max length 與 ERD DDL 對齊，並有 unit guards。
- [x] Dry-run / JSON path 仍需做 DB reference lookup，但不寫 DB。
- [x] Acceptance DB dependency inventory 已記錄，區分 actual call-site dependencies 與 shared baseline readiness。
- [x] Source fixture governance 與 evidence tier 已記錄；目前為 Tier B，mounted source direct compare 不可得。
- [x] Container MSSQL acceptance 已完成；`full_time_teacher_teaching_ratio`、`part_time_teacher_teaching_ratio`、`allocation` numeric sums 均與 parity anchor 一致。

Acceptance closeout notes：
- Reused container：`accounting-import-mssql`；isolated DB：`IPWEB_SCHOOL17_ACCEPTANCE_IT`。
- 因原先記錄的 mounted 156 原始檔在本次 runtime 不可見，DB gate 以 `/tmp/ipweb-school17-acceptance/school17-artifact.json` materialize 的等價 legacy workbook 完成 closeout。
- Verifier：`src/cli/tools/verify_teacher_teaching_ratio_mssql_acceptance.py`，結果檔 `/tmp/ipweb-school17-mssql-acceptance/school17-mssql-verification.json`。
