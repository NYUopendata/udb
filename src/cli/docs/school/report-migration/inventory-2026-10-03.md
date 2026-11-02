# 校務 migration 盤點與執行順序

版本：1.0.0；日期：2026-10-03；分支：`refactor/school`；起點：`00bbda94f3c83bd6f77f4770cbfe08fec296f20f`。

## 範圍與證據

依 `../../report-migration/report-registry.yaml` 校務類 18 個暫定表冊身分排序。它們不是 18 個獨立 importer 的承諾：同表／同 grain 應先核對後共用 persistence boundary。

完整來源候選、工作表、實存檢查、抽樣 SHA-256、第一列表頭、legacy／DDL 路徑見 [盤點事實](inventory-2026-10-03.json)。來源根目錄為 `/home/cys/external/plan-work/匯入資料`，唯讀。樣本排序優先 11410、第三次及獨立表冊，但這只是盤點採樣，不代表 owner 核准版本。max_row 含表頭及可能空列，不是驗收筆數；第一列 preview 不是完整表頭鎖定。

| 順序 | 表冊 | Legacy form | Target 候選 | 候選檔數（跨年度／單位） | 狀態 |
| --- | --- | --- | --- | --- | --- |
| 校1-1 | 校1-1.本國籍日間學士班以下學費、雜費收費基準-以「系(所)」統計 | `FrmSirdSchoolFeesChargesStandards.cs` | `SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS` | 42 | CLI_PENDING |
| 校1-2 | 校1-2.日間學士班以下學費、雜費收費基準-以「學院」統計 (111學年度起) | `FrmMoeTuitionFeeStandard.cs` | `MOE_TUITION_FEE_STANDARD` | 15 | CLI_PENDING |
| 校2 | 校2.日間學士班以下專業必、選修實際開設學分數-以「系(所)」統計 | `FrmSirdCompulsoryCourseCredits.cs` | `SIRD_COMPULSORY_COURSE_CREDITS` | 42 | CLI_PENDING |
| 校3 | 校3.日間學士班以下畢業學分結構-以「系(所)」統計 | `FrmSirdGraduateCreditStructure.cs` | `SIRD_GRADUATE_CREDIT_STRUCTURE` | 42 | CLI_PENDING |
| 校4 | 校4.日間學士班以下學校課程授課人數及其比率-以「校(含學制班別)」統計 | `FrmMoeLectureInfo.cs` | `MOE_LECTURE_INFO` | 29 | CLI_PENDING |
| 校5 | 校5.圖書館統計-以「校」統計 | `FrmStatUniversityLibeary.cs` | `STAT_UNIVERSITY_LIBEARY` | 7 | CLI_PENDING |
| 校6 | 校6.近3學年度學校購買圖書資料費及其每生平均經費-以「校」統計 | `FrmStatUniversityLibearyAvgFee.cs` | `STAT_UNIVERSITY_LIBEARY_AVG_FEE` | 7 | CLI_PENDING |
| 校7 | 校7.校舍及校地面積-以「校」統計 | `FrmStatUniversityAreaOfLand.cs` | `STAT_UNIVERSITY_AREA_OF_LAND` | 7 | CLI_PENDING |
| 校8 | 校8.提供學生住宿人數及其比率-以「校」統計 | `FrmStatAccommodationStatus.cs`（已核准 STAT override） | `STAT_ACCOMMODATION_STATUS` | 7 | 既有 CLI；source profile／新版 SOP 待核 |
| 校9 | 校9.提供一年級學生住宿人數及其比率-以「校」統計 | `FrmStatAccommodationStatus.cs` | `STAT_ACCOMMODATION_STATUS` | 7 | 既有 CLI；source profile／新版 SOP 待核 |
| 校10 | 校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計 | `FrmSirdAssistancesForStudent.cs` | `SIRD_ASSISTANCES_FOR_STUDENT` | 23 | 既有 CLI；source grain 待核 |
| 校11 | 校11.學校以「自籌經費」提供學生之助學金額-以「校」統計 | `FrmSirdAssistancesForStudent.cs` | `SIRD_ASSISTANCES_FOR_STUDENT` | 44 | 既有 CLI；source grain 待核 |
| 校12 | 校12.學雜費減免人數-以「校」統計 | `FrmTuitionAndMiscellaneousFeesExemption.cs` | `MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION` | 22 | CLI_PENDING |
| 校13 | 校13.私立學校法人董事、監察人名單及其任期資訊-以「校」統計 | `FrmSirdDirectorAndSupervisorList.cs` | `SIRD_DIRECTOR_AND_SUPERVISOR_LIST` | 47 | CLI_PENDING |
| 校14 | 校14.學校課程、採購及校務資訊公開網址-以「校」統計 | `FrmSirdOpenDataWebSiteList.cs` | `SIRD_OPENDATA_WEBSITE_LIST` | 42 | CLI_PENDING |
| 校15 | 校15.學校開設全外語授課之院、系所、學位學程-以「系(所)」統計 | `FrmForeignLanguageTeacherAndStudent.cs` | `SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC` | 42 | CLI_PENDING |
| 校16 | 校16.私立學校校長、董事會成員之配偶及三親等任職學校人數-以「校」統計 | `FrmMemberOfTheBoardRelativeByBlood.cs` | `sird_member_of_the_board_relatives_by_blood` | 10 | CLI_PENDING |
| 校17 | 校17.學校課程數由專兼任教師授課數及其比率-以「校」統計 | `FrmStatTeacherTeachingRatio.cs` | `sird_regular_adjunct_teacher_ratio`, `sird_regular_course_teaching_allocation` | 26 | 歷史 CLI_DONE／Tier B；新版未重驗 |

## 不可跳過的未決事項

- 全 18 張已逐一以 target table 大小寫不敏感反查起點的 src/cli 實際 .cs。校8/9已存在 `student-stat-accommodation-status import`；校10/11已存在 `student-sird-assistances-for-student import` 的同表 writer，均為「既有 CLI 的 source profile／grain 待核」。校17已有 `teacher-teaching-ratio import`；其餘 13 張 target 在起點尚未找到 CLI 引用。細節路徑見 JSON 的 current_target_references。

- 校1-1 為第一張：已有 11410 高教／技專 flat workbook；contract／red／fill 已進行，最新進度與 review findings 見 [校1-1 review](school11-review-2026-10-03.md)。尚未 schema acceptance 或 DB side effect，不能列為完成。
- 校8 最初候選是 SIRD 住宿，但既有 `student-stat-accommodation-status.contract.yaml` 及 changelog 已明載「使用者改採 STAT 住宿、校8／校9 profiles」。現行 target 應承接 STAT，不另搬 SIRD；保留原候選只供歷史追溯。因此校8/9/10/11及校17共5個表冊身分已有 target CLI，其他13個未找到目標表CS引用，不能以command的student前綴誤認校務沒有進度。
- 校10 有「校10」檔名卻題名為「自籌經費」的來源；與校11共用助學資料候選，需查明是否同一資料集的不同投影，不預先多建 importer。
- 校16 本次高教代表樣本是 11210，不能因存在 11410 類目便宣稱當期高教資料已提供。
- 校17 保留既有 checklist 的歷史 CLI_DONE 與 Tier B，不重做已存在 command；新的直接來源 Tier A／SOP 1.20 gate 尚未執行。
- 校務評鑑的既有 command 屬獨立治理流程，不納入上述 18 張新搬移序列。其來源／正式寫入／發布皆受 `core/operations/institutional-evaluation-import/README.md` 人工 gate 管制；本次不操作該流程。

## SOP 版本

Worktree 主線為 1.19.0；本批已閱讀會計 worktree 的 SOP 1.20.0，僅差 identity 守則：DB IDENTITY 與 SYS_SEQ business key 是獨立序號，禁止由 business key 反算 RPT_SEQ；驗收須兩輪且回滾允許 identity gap。離線 overlay 不等於正式 schema metadata。本批不 merge／cherry-pick 會計，也不覆寫共用 SOP。

各張依序：baseline → root-cause matrix → contract/narrative/version → guardrails／QA → red → 七階段 fill → Roslyn → green → schema/bootstrap → 真來源雙輪／回滾 → review → scoped commit → worklog/handoff。前張未關閉前不得開始下一張實作。
