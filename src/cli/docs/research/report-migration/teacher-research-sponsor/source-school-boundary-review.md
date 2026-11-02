# 研5來源學校與呈現學校：職責核對及最小設計候選

日期：2026-10-05。使用者澄清：SYS_B_UNIVERSITY列出全部學校，OPENDATA_B_SBRD_UNIVERSITY_MTL在呈現階段關聯舊校與新校。本文件只核對證據、提出候選；未改runtime／共用介面，D01未鎖版。此澄清不是一次修改全部CLI行為的授權。

## 一、已確認的兩層身份

研5明細的UNIVERSITY_KEY指向HEIP的SYS_B_UNIVERSITY；不是SBRD key。兩者不應混用。

| 層次 | 表與欄位 | 證據 |
| --- | --- | --- |
| 匯入來源身份 | HEIP SYS_B_UNIVERSITY.UNIVERSITY_KEY，UNIVERSITY_ID非唯一 | HEIP表DDL第35–54行；PK是KEY+SERIAL，沒有ID唯一約束 |
| 呈現／沿革身份 | SBRD UNIVERSITY_KEY／UNIVERSITY_GROUP_KEY／STAT_UNIVERSITY_ID／UNIVERSITY_STATE | OPENDATA_B_SBRD_UNIVERSITY_MTL view第38–49行，直接投影IP SBRD表 |
| master IS_OLD | 同碼master的舊記錄標記 | 正式快照0007及1036均存在兩個master，舊記錄IS_OLD=Y |
| view IS_OLD | 非Current狀態計算為Y | OPENDATA_B_SBRD_UNIVERSITY_MTL view第48行；不等於master IS_OLD |

快照顯示master ACTIVE也不是「現在呈現是否Current」：1195仍ACTIVE=Y且IS_OLD空白，但SBRD已Reorganized。因此從state判斷匯入學校可用性會混合兩層職責。

## 二、研5實際SQL／呈現路徑

```text
研5Excel（年度、來源學校代碼／名稱、計畫）
  → SIRD_TEACHER_RESEARCH_SPONSOR（來源master key）
  → _SQLVIEW_OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW
      :147 以raw key join SYS_B_UNIVERSITY，取來源校ID、名稱及分類
      :150 只統計主持人A/B、排除Air（沒有Current學校條件）
      :230 以來源ID join OPENDATA_B_SBRD_UNIVERSITY_MTL
      :83 非Current輸出GROUP_KEY；Current輸出SBRD UNIVERSITY_KEY
  → [正式靜態表發布步驟：本次未找到可證實執行接線，不宣稱已驗證]
  → OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_TABLE
  → OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW（select * from靜態表）
  → SirdRegularTeacherSurveyProjectFunds repository/service/controller
```

研5Service第80–83行按輸出的UNIVERSITY_KEY篩選，92–98行統計卡依year/key分組。真正Web查詢的公開view讀靜態表，不是每次直接查_SQLVIEW；不能把已讀到計算SQL說成發布流程已完成驗收。

## 三、正式來源快照的具體例子

來源為2026-10-02既有正式快照；hash與投影資格核對見university-lookup-review.md。不是今天正式DB即時查詢。

| 來源碼 | 匯入master key／資格 | 呈現SBRD關係 |
| --- | --- | --- |
| 1195 馬偕醫學院 | 0000000BA6D2；ACTIVE=Y、IS_OLD空白 | SBRD key 000012CE61E1、Reorganized，GROUP_KEY=00002090C5F7，指向1085馬偕醫學大學(Current) |
| 0007 陽明交大 | 舊0000000A4983（ACTIVE=Y、IS_OLD=Y）與新00001820B2E6（ACTIVE=Y、IS_OLD空白）；同名 | SBRD Current key=000012CE61A3；不可把這個SBRD key拿去替代raw master key |
| 1036 健行 | 舊清雲0000000D0E24（ACTIVE空白、IS_OLD=Y）與健行0000000D4799（ACTIVE=Y、IS_OLD空白） | SBRD Current key=000012CE6238 |

125個来源學校全在master。若僅保留master ACTIVE=Y、IS_OLD非Y並移除state依賴，這批125校可各取得唯一來源key；這是本批快照推導，不證明該規則適用全部歷史檔案。全206 master/204碼，active/nonold只有168碼，仍不是「列出全部學校」。不把active/nonold當作已核准的全歷史解析規則。

## 四、現行共用方法衝突與影響範圍

GetUniversityKey加入CURRENT EXISTS，造成1195的55計畫／495明細無key；此限制與「先保留來源身份、呈現才關聯現校」衝突。先前依現行契約提出的整批拒絕只是安全暫停方案，不是對新業務澄清的最終設計。

不能直接刪除共用SQL条件而不review：目前研究worktree有37支command透過LegacyUniversityKeyResolver呼叫此方法（26學生、10會計、1校17），另3支研究直接使用（IndustryResearch、IntellectualProperty、未提交AcademicExchange），共40支；校務評鑑另用GetUniversityKeyByNormalizedId，需分開看，不能一起套新語意。

會計10支：CashFlows、BalanceSheet、BalanceOfPayments、PrivateAllIncomes、PrivateCurrentExpenditure、PrivateCapitalExpenditure、TuitionsFeesIncome、FinancialSituation、RelatedRatio、WebAddress。

學生26支：StatForeignStudentStatistics、StudbDropout、StatUniversityRegistrationRateStatistics、StatAccommodationStatus、SirdInternationalUniversityCooperation、StatDropOutStudentStatistics、MoePartTimeStudentAssistant、SirdContinuingEducationAndExchangeStudentsStatistics、SirdCollegeGrandPeopleStatisticsAndDegreeInfo、StatStudentRetentionRateStatistics、StatStudentStatistics、SirdJointDualDegreeStudentsStatistics、StudentInternshipInstitution、StatDepartmentRegistrationRateStatistics、StatSystemRegistrationRateStatistics、StudentInternshipSituation、SirdStudySituationStatistics、SirdParticipationStatistics、StudbSuspension、MoePartTimeStudentAssistantAvgSalary、SirdGraudatedMasterAndDoctorateThesis、StudbStudentStatistics、MoePartTimeStudentAssistantImplementation、SirdDelayGraduationStatistics、StatSuspendStudentStatistics、SirdAssistancesForStudent。

## 五、最小設計候選（未核准）

1. 保留既有GetUniversityKey及40支既有呼叫端行為，另列共用政策重新審查事項；本表不一次遷移所有CLI。
2. 同一UniversityQueryService新增「來源學校候選查詢」能力，僅查SYS_B_UNIVERSITY，以唯讀DTO傳出全部同碼候選及key/name/active/is_old，不JOIN或EXISTS SBRD，不回傳group key。
3. 研5Rules依經review的來源key政策挑選唯一候選；不得取第一列、不得自動改碼1195→1085。只要唯一規則仍不足就明確拒絕該批，不能補「-」或略過。
4. 候選唯一規則需要決定：本批113年度可採「master active且非old」選來源版本，125校均唯一，包括1195；但若要求涵蓋更舊年度的inactive／old master，須另有年度有效性或明示來源綁定，不把本批選擇規則泛化。
5. 另一較窄介面是直接新增GetSourceUniversityKey（固定active/nonold且不看state）。優點是只有一個key；缺點是查詢層隱含來源版本政策、不能列出全部歷史候選。因此建議候選查詢與研5Rules分工，而不是新增legacy第一筆方法或通用字典策略框架。

待review項目僅為這個共用唯讀能力與研5唯一規則；七stage不變、不新增pipeline入口。D02/D03核准維持，但D01尚未核准，不進入骨架／實作。
