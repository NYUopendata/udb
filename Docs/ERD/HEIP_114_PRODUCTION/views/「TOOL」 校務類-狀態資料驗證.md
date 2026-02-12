# 「TOOL」 校務類-狀態資料驗證

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」 校務類-狀態資料驗證 {
    varchar_5 U2_1_count
    varchar_5 U2_1_check
    varchar_5 U2_count
    varchar_5 U2_check
    varchar_5 U3_count
    varchar_5 U3_check
    varchar_5 U5_count
    varchar_5 U5_check
    varchar_5 U6_count
    varchar_5 U6_check
    varchar_5 U7_count
    varchar_5 U7_check
    varchar_5 U8_count
    varchar_5 U8_check
    varchar_5 U9_count
    varchar_5 U9_check
    varchar_5 U10_count
    varchar_5 U10_check
    varchar_5 U11_count
    varchar_5 U11_check
    varchar_5 U12_count
    varchar_5 U12_check
    }
```


## CREATE VIEW


```sql





CREATE view [dbo].[「Tool」 校務類-狀態資料驗證]as 
select top(1)
--校1-2.日間學士班以下學費、雜費收費基準-以「學院」統計
--select * from OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW
--SirdTuitionTollCollege
case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U2_1_count' 
,case when 
(select Sum(CONVERT(int,CONVERT(money,D_6_COUNT))) from  HEIP.dbo.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW where ACTIVE='N' )=
(select Sum(CONVERT(int,CONVERT(money,D_6_COUNT))) from  HEIP_TEST.dbo.OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U2_1_check' 

--校2. 日間學士以下專業必、選修實際開設學分數-「以系(所)」統計
--select *from OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW
--SirdRequiredElectiveSubjectEarn
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U2_count' 
,case when 
(select Sum(EARN_01) from  HEIP.dbo.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW where ACTIVE='N' )=
(select Sum(EARN_01) from  HEIP_TEST.dbo.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U2_check'

--校3.日間學士以下畢業學分結構-以「系(所)」統計
--select *from OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW
--SirdGraduateEarn
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U3_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_U_GRADUATE_EARN_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U3_check'

--校5.圖書館統計-以「校」統計
--select *from OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW
--StatLibary
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U5_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U5_check'


-- 校6.近3年學校購買圖書資料費及其每生平均經費-以「校」統計
--select * from OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW
--StatLibaryBookInforMationFunding
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U6_count' 
,case when 
(select Sum(CONVERT(bigint,D_5_COUNT)) from  HEIP.dbo.OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW where ACTIVE='N' )=
(select Sum(CONVERT(bigint,D_5_COUNT)) from  HEIP_TEST.dbo.OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U6_check'

-- 校7.校舍及校地面積-以「校」統計
--select *from OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW
--StatSchoolBuildingsAndArea
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U7_count' 
,case when 
(select Sum(CONVERT(bigint,D_5_COUNT)) from  HEIP.dbo.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW where ACTIVE='N' )=
(select Sum(CONVERT(bigint,D_5_COUNT)) from  HEIP_TEST.dbo.OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U7_check'

--校8.學生宿舍床位數及其比率-以「校」統計
--select * from OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW
--StatStudentDormitory
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U8_count' 
,case when 
(select Sum(CONVERT(bigint,NUMBER_OF_APPLICANTS)) from  HEIP.dbo.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW where ACTIVE='N' )=
(select Sum(CONVERT(bigint,NUMBER_OF_APPLICANTS)) from  HEIP_TEST.dbo.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U8_check'

--校9.提供一年級學生住宿人數及其比率-以「校」統計
--select * from OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW
--StatAccommodationStatus
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U9_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U9_check'

--校10.獲弱勢學生助學計畫補助之受惠學生人數及其比率-以「校」統計
--select * from OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW
--SirdAssistancesForStudent 
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U10_count' 
,case when 
(select Sum(Total_Count) from  HEIP.dbo.OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW where ACTIVE='N' )=
(select Sum(Total_Count) from  HEIP_TEST.dbo.OPENDATA_SIRD_U_ASSISTANCES_FOR_STUDENT_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U10_check'

--校11.學校以「自籌經費」提供學生之助學金額-以「校」統計
--select * from OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW
--SirdAssistancesForStudentResource
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U11_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U11_check'


--校12.學雜費減免人數-以「校」統計
--select *from OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW
--MoeTuitionsFeesWavier
,case when 
(select count(*) from HEIP.dbo.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'U12_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'U12_check'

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



