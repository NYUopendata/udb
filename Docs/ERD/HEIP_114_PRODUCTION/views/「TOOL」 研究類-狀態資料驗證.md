# 「TOOL」 研究類-狀態資料驗證

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」 研究類-狀態資料驗證 {
    varchar_5 R1_count
    varchar_5 R1_check
    varchar_5 R2_count
    varchar_5 R2_check
    varchar_5 R3_count
    varchar_5 R3_check
    varchar_5 R4_count
    varchar_5 R4_check
    varchar_5 R5_count
    varchar_5 R5_check
    }
```


## CREATE VIEW


```sql




create view [dbo].[「Tool」 研究類-狀態資料驗證]as 
select top(1)
--研1.學校承接各單位資助「各類計畫經費」及其每師平均承接金額-以「校」統計
--select * from OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW
--SirdIndustryCooperativeResearchProjectRatio
case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'R1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_R_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'R1_check'

--研2.學校承接各單位資助「產學合作」計畫經費及其每師平均承接金額-以「校」統計
--select *from OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW
--SirdIndustryCooperativeResearchProject
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'R2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'R2_check'

--研3.學校申請專利、新品種及授權件數-以「校」統計
--select *from OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW
--SirdPatentAndAuthorizedCountRatio
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'R3_count' 
,case when 
(select Sum(Roc_Total) from  HEIP.dbo.OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW where ACTIVE='N' )=
(select Sum(Roc_Total) from  HEIP_TEST.dbo.OPENDATA_SIRD_R_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'R3_check'

-- 研4.學校各種智慧財產權衍生運用總金額-以「校」統計
--select * from OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW
--SirdIntellectualPropertyUse
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'R4_count' 
,case when 
(select Sum(Tech_Dollar) from  HEIP.dbo.OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW where ACTIVE='N' )=
(select Sum(Tech_Dollar) from  HEIP_TEST.dbo.OPENDATA_SIRD_R_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'R4_check'

--研5.專任教師獲資助「學術研究」計畫經費及其每師平均承接金額-以「校」統計
--select * from OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW
--SirdRegularTeacherSurveyProjectFunds
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'R5_count' 
,case when 
(select Sum(Teacher_Count) from  HEIP.dbo.OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(Teacher_Count) from  HEIP_TEST.dbo.OPENDATA_SIRD_R_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'R5_check'

/*--------------------------------------------------------------------------*/
from 
HEIP.[dbo].OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW




/*
有更動到view的部分
OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW
OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW
OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW
變動部分：select - Active 
日期：20180724
*/


```



