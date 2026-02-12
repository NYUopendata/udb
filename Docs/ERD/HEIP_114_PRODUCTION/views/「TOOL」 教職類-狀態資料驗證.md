# 「TOOL」 教職類-狀態資料驗證

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」 教職類-狀態資料驗證 {
    varchar_5 T1_1_count
    varchar_5 T1_1_check
    varchar_5 T1_2_count
    varchar_5 T1_2_check
    varchar_5 T2_1_count
    varchar_5 T2_1_check
    varchar_5 T2_2_count
    varchar_5 T2_2_check
    varchar_5 T3_1_count
    varchar_5 T3_1_check
    varchar_5 T3_2_count
    varchar_5 T3_2_check
    varchar_5 T4_1_count
    varchar_5 T4_1_check
    varchar_5 T4_2_count
    varchar_5 T4_2_check
    varchar_5 T5_count
    varchar_5 T5_check
    varchar_5 T6_count
    varchar_5 T6_check
    varchar_5 T8_count
    varchar_5 T8_check
    }
```


## CREATE VIEW


```sql




create view [dbo].[「Tool」 教職類-狀態資料驗證]as 
select top(1)
--教1-1.專任教師數-以「系(所)」統計
--select * from OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW
--StatRegularTeacher
case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T1_1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T1_1_check'

--教1-2.專任教師數-以「校」統計
--select *from OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW
--StatUniversityRegularTeacher
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T1_2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T1_2_check'

--教2-1.兼任教師數-以「系(所)」統計
--select * from OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW
--StatPartTimeTeacher
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T2_1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T2_1_check'

--教2-2.兼任教師數-以「校」統計
--select * from OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW
--StatUniversityPartTimeTeacher
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T2_2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T2_2_check'

-- 教3-1.外籍專任教師數-以「系(所)」統計
--select * from OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW
--StatForeignTeacher
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T3_1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T3_1_check'

--教3-2.外籍專任教師數-以「校」統計
--select *from OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW
--StatForeignTeacherUniversity
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T3_2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T3_2_check'

--教4-1.專任教師每週授課時數-以「系(所)」統計
--select * from OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW
--SirdRegularTeacherClassHour
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T4_1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T4_1_check'

--教4-2.專任教師每週授課時數-以「校」統計
--select * from OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW
--SirdUniversityRegularTeacherClassHour
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T4_2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T4_2_check'

--教5.日間學制生師比-以「校」統計
--select *from OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW
--StatUniversityTeacherStudentRatio
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T5_count' 
,case when 
(select Sum(TEACHER_COUNT) from  HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW where ACTIVE='N' )=
(select Sum(TEACHER_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T5_check'

--教6.近3年專任教師數增減比率-以「校」統計
--select * from OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW
--StatUniversityRegularTeacherYearRatio
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T6_count' 
,case when 
(select Sum(CURRENT_TEACHER_COUNT) from  HEIP.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW where ACTIVE='N' )=
(select Sum(CURRENT_TEACHER_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T6_check'

--教8.專、兼任輔導人員數-以「校」統計
--select *from OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW
--SirdEmplotmentCounselor
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'T8_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'T8_check'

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



