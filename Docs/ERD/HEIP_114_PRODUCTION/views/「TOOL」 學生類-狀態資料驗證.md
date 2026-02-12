# 「TOOL」 學生類-狀態資料驗證

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」 學生類-狀態資料驗證 {
    varchar_5 S1_1_count
    varchar_5 S1_1_check
    varchar_5 S1_2_count
    varchar_5 S1_2_check
    varchar_5 S2_1_count
    varchar_5 S2_1_check
    varchar_5 S2_2_count
    varchar_5 S2_2_check
    varchar_5 S3_1_count
    varchar_5 S3_1_check
    varchar_5 S3_2_count
    varchar_5 S3_2_check
    varchar_5 S3_3_count
    varchar_5 S3_3_check
    varchar_5 S3_4_count
    varchar_5 S3_4_check
    varchar_5 S4_count
    varchar_5 S4_check
    varchar_5 S5_count
    varchar_5 S5_check
    varchar_5 S6_count
    varchar_5 S6_check
    varchar_5 S7_count
    varchar_5 S7_check
    varchar_5 S8_count
    varchar_5 S8_check
    varchar_5 S9_count
    varchar_5 S9_check
    varchar_5 S10_count
    varchar_5 S10_check
    varchar_5 S11_count
    varchar_5 S11_check
    varchar_5 S12_1_count
    varchar_5 S12_1_check
    varchar_5 S12_2_count
    varchar_5 S12_2_check
    varchar_5 S12_3_count
    varchar_5 S12_3_check
    varchar_5 S13_1_count
    varchar_5 S13_1_check
    varchar_5 S13_2_count
    varchar_5 S13_2_check
    varchar_5 S14_1_count
    varchar_5 S14_1_check
    varchar_5 S14_2_count
    varchar_5 S14_2_check
    }
```


## CREATE VIEW


```sql


create view [dbo].[「Tool」 學生類-狀態資料驗證]as 
select top(1)
--學1-1.正式學籍在學學生人數-以「系(所)」統計
--select * from OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW
--StatStudent
case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S1_1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'S1_1_check'

--學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計
--select * from OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW
--StatUniversityStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S1_2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW  where ACTIVE='Y')
then 'ok' else 'false' end as 'S1_2_check'

--學2-1.畢業生-以「系(所)」統計
--select * from OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
--StatGraduateStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S2_1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S2_1_check'

--學2-2.畢業生數-以「校(含學制班別)」統計
--select * from OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW
--StatUniversityGraduateStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S2_2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S2_2_check'

--學3-1.境外學位生數及其在學比率-以「系(所)」統計
--select * from OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW
--StatForeignStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S3_1_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S3_1_check'

--學3-2.外國學生數及其在學比率-以「系(所)」統計
--select * from OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW
--StatStudentForeign
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S3_2_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S3_2_check'

--學3-3.僑生、港澳生數及其在學比率-以「系(所)」統計
--select * from OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW
--StatStudentOverseasHK
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S3_3_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S3_3_check'

--學3-4.大陸學位生數及其在學比率-以「系(所)」統計
--select * from OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW
--StatStudentChina
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S3_4_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S3_4_check'

--學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計
--select * from OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW
--SirdProlongedStudyStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S4_count' 
,case when 
(select Sum(factor1) from  HEIP.dbo.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(factor1) from  HEIP_TEST.dbo.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S4_check'

--學5.日間學制本國學生出國進修交流人數-以「系(所)」統計
--select * from OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW
--SirdContinuingEducationAndExchangeStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S5_count' 
,case when 
(select Sum(D_7_COUNT) from  HEIP.dbo.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_7_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S5_check'

--學6.修讀校際選課人次-以「系(所)」統計
--select *from OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW
--SirdStudySituationInterscholastic
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S6_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S6_check'

-- 學7.修讀輔系人次-以「系(所)」統計
--select * from OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW
--SirdStudySituationMinor
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S7_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S7_check'

--學8.修讀雙主修人次-以「系(所)」統計
--select *from OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW
--SirdStudySituationDoubleMajor
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S8_count' 
,case when 
(select Sum(D_6_COUNT) from  HEIP.dbo.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_6_COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S8_check'


--學9.學校雙聯合作案件數-以「系(所)」統計
--select * from OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW
--SirdJointDualDegreeCase
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S9_count' 
,case when 
(select Sum(COUNT) from  HEIP.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW where ACTIVE='N' )=
(select Sum(COUNT) from  HEIP_TEST.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S9_check'


--學10.日間學制修讀雙聯學制學生數-以「系(所)」統計
--select * from OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW
--SirdJointDualDegreeStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S10_count' 
,case when 
(select Sum(L_SubTotal) from  HEIP.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(L_SubTotal) from  HEIP_TEST.dbo.OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S10_check'

--學11.學校建立跨國學位合作（雙聯學制）之校數-以「校」統計
--select *from OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW
--SirdJointDualTransnationalDegree
,case when 
(select count(*) from HEIP.dbo.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S11_count' 
,case when 
(select Sum(COOPERATION_SCHOOL) from  HEIP.dbo.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW where ACTIVE='N' )=
(select Sum(COOPERATION_SCHOOL) from  HEIP_TEST.dbo.OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S11_check'

-- 學12-1.新生註冊率-以「系(所)」統計
--select *from OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
--StatDepartmentRegistrationRate
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S12_1_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S12_1_check'

--學12-2.新生註冊率-以「校、學制」統計
--select * from OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
--StatSystemRegistrationRate
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S12_2_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S12_2_check'

--學12-3.新生註冊率-以「校」統計
--select *from OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW
--StatUniversityRegistrationRate
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S12_3_count' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S12_3_check'

--學13-1.休學人數-以「系(所)」統計
--select *from OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
--StatSuspendStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S13_1_count' 
,case when 
(select Sum(D_7_COUNT) from  HEIP.dbo.OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_7_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S13_1_check'

--學13-2.休學人數-以「校」統計
--select *from OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW
--StatUniversitySuspendStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S13_2_count' 
,case when 
(select Sum(D_7_COUNT) from  HEIP.dbo.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_7_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S13_2_check'

--學14-1.退學人數-以「系(所)」統計
--select * from OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
--StatDropOutStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S14_1_count' 
,case when 
(select Sum(D_7_COUNT) from  HEIP.dbo.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_7_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S14_1_check'

--學14-2.退學人數-以「校」統計
--select * from OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW
--StatUniversityDropOutStudent
,case when 
(select count(*) from HEIP.dbo.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'S14_2_count' 
,case when 
(select Sum(D_7_COUNT) from  HEIP.dbo.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_7_COUNT) from  HEIP_TEST.dbo.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'S14_2_check'

/*--------------------------------------------------------------------------*/
from 
HEIP.[dbo].OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW




/*
有更動到view的部分
OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW
變動部分：select - Active 
日期：20180724
*/


```



