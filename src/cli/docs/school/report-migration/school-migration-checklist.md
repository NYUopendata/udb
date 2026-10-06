# School Migration Checklist

Version: 1.30.0 · Last updated: 2026-10-06

依 [新版 SOP](../../shared-workbook-normalization/migration-sop.md)，**完整 migration 為8項完成、10項待補齊**。校1-1、校1-2、校2、校4、校5、校6、校7與校8已完成核准原件的共用Python、固定CLI及原始Excel對JSON／隔離SQL逐欄驗收；[校2本批證據](compulsory-course-credits/physical-projection/README.md)。校3亦已補齊共用Python、固定CLI與原件8817列離線驗收，但正式相容性Issue #327未解，仍列pending；[校3本批證據](graduate-credit-structure/physical-projection/README.md)。校8本批待覆核提交，提交後下一項校9。其餘缺口依[逐表重查](sop-reaudit-2026-10-06.md)，機器狀態以[YAML](school-migration-checklist.yaml)為準。

`MIGRATION_DONE` 只涵蓋各表已驗來源與離線環境；`MIGRATION_PENDING` 表示仍有新版SOP關卡未完成。既有歷史CLI／SQL證據保留；正式schema、identity、reference及部署狀態依各表限制。本次只連隔離school驗收庫，未連正式資料庫。校3正式匯入維持舊程式。

## 目前範圍及限制

- 校3正式表已確認用 `RPT_MST_KEY` 存學年度，新CLI仍要求 `YEAR`；正式匯入維持舊程式，相容性由 [Issue #327](https://github.com/NYUopendata/udb/issues/327) 追蹤。校10／11已依使用者確認納入技職 A73 與技專明細7329，以明示113/1補學期、runtime按校及類別加總；正式identity／unique shape離線驗收，參照仍synthetic。
- 校14已補HTTP檢查及完整原列／原因雙sheet報表，受控localhost與真CLI已驗；外部147校實測及正式schema／reference仍未驗。
- 校15依決議維持既有資料匯入；U+F9E4／U+F969兩字在SQL CP950的轉換列為已接受相容性限制，不再列為待修正項目。source/JSON原字保留，正式Framework runtime未驗，不稱Unicode全等價。
- 校16／17要求synthetic identity(1,1)，nonidentity target不支援，rollback identity gaps保留；SEQ0。校17已完成3原表與4平面表的JSON mapping→共用Python→CLI離線驗收；兩核准問題列隔離並保留完整原列／原因，原校碼1195保留。7profiles各自append，不合併成最新dataset。
- 校1-1、校8/9、校10/11、校17保historical_sequence_gap及隔離remediation，不能倒填原先testfirst。本輪新增行為有獨立有效assertionRED。

## 表冊清單

| 身分 | Legacy source | Target tables | 新SOP完整狀態 | 既有已驗範圍／證據 | Commit |
| --- | --- | --- | --- | --- | --- |
| `school_1_1` / 校1-1 | `FrmSirdSchoolFeesChargesStandards.cs` | `SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS` | `MIGRATION_DONE` | 114原件1846+1173；共用Python追溯、固定CLI、獨立原件全欄及2輪/rollback；[驗收](school1-1-normalization/README.md) | `28a986969003` |
| `school_1_2` / 校1-2 | `FrmMoeTuitionFeeStandard.cs` | `MOE_TUITION_FEE_STANDARD` | `MIGRATION_DONE` | 共用Python純結構unpivot；147原列／1469原格獨立JSON、SQL雙輪／rollback；[驗收](moe-tuition-fee-standard/shared-unpivot/README.md) | `4ab221a4bd13`（歷史 `1127776564fb`） |
| `school_2` / 校2 | `FrmSirdCompulsoryCourseCredits.cs` | `SIRD_COMPULSORY_COURSE_CREDITS` | `MIGRATION_DONE` | 共用Python固定13欄／presence；18557原列JSON／SQL雙輪、回滾及原件逐欄覆核；[驗收](compulsory-course-credits/physical-projection/README.md) | `ac0a9cdf137a`（歷史 `aad907788e4c`） |
| `school_3` / 校3 | `FrmSirdGraduateCreditStructure.cs` | `SIRD_GRADUATE_CREDIT_STRUCTURE` | `MIGRATION_PENDING` | 共用physicalProjection／固定21欄，8817原列獨立JSON／SQL雙輪／rollback PASS；YEAR overlay限定，正式相容性未完成；維持舊匯入；[Issue #327](https://github.com/NYUopendata/udb/issues/327)；[驗收](graduate-credit-structure/physical-projection/README.md) | `d6b92af8d694`（歷史 `28f9e9d148d7`） |
| `school_4` / 校4 | `FrmMoeLectureInfo.cs` | `MOE_LECTURE_INFO` | `MIGRATION_DONE` | 共用physicalProjection／固定13欄；1676原列獨立JSON／SQL雙輪／4rollback通過；[驗收](moe-lecture-info/physical-projection/README.md) | `db810fe947a4`（歷史 `03cb6c935456`） |
| `school_5` / 校5 | `FrmStatUniversityLibeary.cs` | `STAT_UNIVERSITY_LIBEARY` | `MIGRATION_DONE` | 共用JSON／固定28欄，147原列×23項→3381；JSON／SQL雙輪／回滾重試PASS；[驗收](stat-university-libeary/physical-projection/README.md) | `03a7c8f8fe87`（歷史 `c84689327015`） |
| `school_6` / 校6 | `FrmStatUniversityLibearyAvgFee.cs` | `STAT_UNIVERSITY_LIBEARY_AVG_FEE` | `MIGRATION_DONE` | 共用JSON年度映射／固定15欄，147原列独立JSON／SQL雙輪／rollback PASS；[驗收](stat-university-libeary-avg-fee/physical-projection/README.md) | `d63f955294ca`（歷史 `48c26c13b8af`） |
| `school_7` / 校7 | `FrmStatUniversityAreaOfLand.cs` | `STAT_UNIVERSITY_AREA_OF_LAND` | `MIGRATION_DONE` | 共用JSON／固定12欄；217原列／小計ledger；1302筆獨立JSON／SQL雙輪／rollback PASS；[驗收](stat-university-area-of-land/physical-projection/README.md) | `ab8c68ec7752`（歷史 `c02c920d7a15`） |
| `school_8` / 校8 | `FrmStatAccommodationStatus.cs` | `STAT_ACCOMMODATION_STATUS` | `MIGRATION_DONE` | 114 Grade=N，固定20欄、原件166列全格／JSON／SQL；校9仍pending；[證據](stat-accommodation-status/school8-normalization/README.md) | `b2c1695ff136` |
| `school_9` / 校9 | `FrmStatAccommodationStatus.cs` | `STAT_ACCOMMODATION_STATUS` | `MIGRATION_PENDING` | 114一年級住宿profile；共用STAT importer與歷史RED補救；[驗收](stat-accommodation-status/acceptance-2026-10-06.md) | `624c8803fbe0` |
| `school_10` / 校10 | `FrmSirdAssistancesForStudent.cs` | `SIRD_ASSISTANCES_FOR_STUDENT` | `MIGRATION_PENDING` | 與校11共四來源；A高教司67／技職司73，HEDB／TVEDB分流；identity＋UK重複拒絕；[驗收](sird-assistances-for-student/correction-acceptance-2026-10-06.md) | `0ba7341a3654` |
| `school_11` / 校11 | `FrmSirdAssistancesForStudent.cs` | `SIRD_ASSISTANCES_FOR_STUDENT` | `MIGRATION_PENDING` | 非A高教374／技專7329排A後5453→336組；四來源合計1700；[驗收](sird-assistances-for-student/correction-acceptance-2026-10-06.md) | `0ba7341a3654` |
| `school_12` / 校12 | `FrmTuitionAndMiscellaneousFeesExemption.cs` | `MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION` | `MIGRATION_PENDING` | 113跨兩學期：高教144→720、技專146→730；複合PK；[驗收](tuition-and-miscellaneous-fees-exemption/acceptance-2026-10-06.md) | `282c5f97e5bd` |
| `school_13` / 校13 | `FrmSirdDirectorAndSupervisorList.cs` | `SIRD_DIRECTOR_AND_SUPERVISOR_LIST` | `MIGRATION_PENDING` | 高教623/技專727→623/689；CURRENT首筆與原日期/四role；[驗收](sird-director-and-supervisor-list/acceptance-2026-10-06.md) | `8e948bfb3d72` |
| `school_14` / 校14 | `FrmSirdOpenDataWebSiteList.cs` | `SIRD_OPENDATA_WEBSITE_LIST` | `MIGRATION_PENDING` | 高教74/技專73→222/219；HTTP＋完整原列報表已驗；[驗收](sird-opendata-website-list/http-report-acceptance-2026-10-06.md) | `74a6563f7736` |
| `school_15` / 校15 | `FrmForeignLanguageTeacherAndStudent.cs` | `SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC` | `MIGRATION_PENDING` | 高教268/技專168；兩字CP950不可逆SQL投影、Framework未驗；[驗收](foreign-language-teacher-and-student/acceptance-2026-10-06.md) | `99d2132f183e` |
| `school_16` / 校16 | `FrmMemberOfTheBoardRelativeByBlood.cs` | `sird_member_of_the_board_relatives_by_blood` | `MIGRATION_PENDING` | 高教43/混合60；synthetic identity/noSEQ、nonidentity不支援；[驗收](member-of-the-board-relatives-by-blood/acceptance-2026-10-06.md) | `077f39f3cd89` |
| `school_17` / 校17 | `FrmStatTeacherTeachingRatio.cs` | `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO`, `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION` | `MIGRATION_PENDING` | 7profiles共596→596主列+2384明細；JSON mapping共用Python、兩列隔離、原碼1195；[驗收](teacher-teaching-ratio/flatten-acceptance-2026-10-06.md) | `7e836ed3a244` |

## Python 前處理範圍

18個表冊身分皆有Python路徑；其中11個共用JSON mapping、2個專用實質轉換、5個只複製既有平面檔並建立manifest。詳見[逐表盤點](python-layer-inventory-2026-10-06.md)，不可視為全校務已完成JSON flatten。校9另缺mapping雜湊追溯；校17仍保留CLI原表相容入口，各自待辦見逐表重查。

## 校17先前批次與歷史證據

先前平面表批次原XML→NPOI→target2dp精度、四份bytecopy、JSON11/9／SQL12/10全欄與12success／4second-tableCHECK回滾重試由root獨立覆核。final907/3625、identity1209/4833、SEQ0。兩技職來源因原fullpath `技.*專` 跨目錄／檔名命中而為TVEDB；首次MOE oracle mismatch保留，root核更正鎖鏈與同庫sentinelverified resume，runtime/Expected未改。

2026-05歷史TierB以156-row JSON anchor形成fixture，舊mounted path當時不可得、曾用`accounting-import-mssql`／`IPWEB_SCHOOL17_ACCEPTANCE_IT`；此為歷史記錄，不能替代先前四flat直接原件與14381驗收。詳細historical fields保留於YAML，原course-network source在該批次的row81/formula/cache曾列deferred，已由本輪JSON mapping／共用Python驗收解決。

[校17驗收](teacher-teaching-ratio/acceptance-2026-10-06.md)、[交接](handoff-2026-10-06-school17.md)、[工作紀錄](worklog-2026-10-06-school17.md)、[共用SOP](../../shared-workbook-normalization/migration-sop.md)。
