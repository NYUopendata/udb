# _SQLVIEW_OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    _SQLVIEW_OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 ISCED_ID
    nvarchar_150 ISCED_NAME
    nvarchar_12 HEIP_SYSTEM_ID
    nvarchar_12 HEIP_SYSTEM_NAME
    int winder_internship_male
    int winder_internship_female
    decimal_38_2 winder_internship_hours
    int summber_internship_male
    int summber_internship_female
    decimal_38_2 summber_internship_hours
    int semester_internship_male
    int semester_internship_female
    decimal_38_2 semester_internship_hours
    int in_semester_internship_male
    int in_semester_internship_female
    decimal_38_2 in_semester_internship_hours
    int year_internship_male
    int year_internship_female
    decimal_38_2 year_internship_hours
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

Create VIEW [dbo].[_SQLVIEW_OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW]
AS

/*=========表==========================================================
學 20.學生實習情形-以「系(所)」統計(每年 10 月)(111.12 首次公布) 

=========來源===========================================================
select * from sird_student_internship_situation
select * from sird_student_internship_period_stats
select * from sird_student_internship_period_hours

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME


,ISCED_ID
,DEPARTMENT_NAME AS ISCED_NAME

, HEIP_SYSTEM_ID
, HEIP_SYSTEM_NAME

, sum(winder_internship_male   )    winder_internship_male  
, sum(winder_internship_female)  winder_internship_female
, sum(winder_internship_hours)  winder_internship_hours
, sum(summber_internship_male)  summber_internship_male
, sum(summber_internship_female)  summber_internship_female
, sum(summber_internship_hours)  summber_internship_hours
, sum(semester_internship_male)  semester_internship_male
, sum(semester_internship_female)  semester_internship_female
, sum(semester_internship_hours)  semester_internship_hours
, sum(in_semester_internship_male)  in_semester_internship_male
, sum(in_semester_internship_female)  in_semester_internship_female
, sum(in_semester_internship_hours)  in_semester_internship_hours
, sum(year_internship_male)  year_internship_male
, sum(year_internship_female)  year_internship_female
, sum(year_internship_hours)  year_internship_hours

, UNIVERSITY_KEY
,ACTIVE

FROM
(
	SELECT
	source.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME

	,ISCED_ID
	,DEPARTMENT_NAME 

	,hes.HEIP_EDU_SYSTEM as HEIP_SYSTEM_ID
	,hes.HEIP_EDU_SYSTEM_NAME as HEIP_SYSTEM_NAME
	,case when source_stats.internship='winter' and gender='m' then sum(count) else 0 end as winder_internship_male
	,case when source_stats.internship='winter' and gender='f' then sum(count) else 0 end as winder_internship_female
	,case when source_stats.internship='winter' then sum(total_hour) else 0 end as winder_internship_hours
	,case when source_stats.internship='summer' and gender='m' then sum(count) else 0 end as summber_internship_male
	,case when source_stats.internship='summer' and gender='f' then sum(count) else 0 end as summber_internship_female
	,case when source_stats.internship='summer' then sum(total_hour) else 0 end as summber_internship_hours
	,case when source_stats.internship='semester' and gender='m' then sum(count) else 0 end as semester_internship_male
	,case when source_stats.internship='semester' and gender='f' then sum(count) else 0 end as semester_internship_female
	,case when source_stats.internship='semester' then sum(total_hour) else 0 end as semester_internship_hours
	,case when source_stats.internship='in_semester' and gender='m' then sum(count) else 0 end as in_semester_internship_male
	,case when source_stats.internship='in_semester' and gender='f' then sum(count) else 0 end as in_semester_internship_female
	,case when source_stats.internship='in_semester' then sum(total_hour) else 0 end as in_semester_internship_hours
	,case when source_stats.internship='year' and gender='m' then sum(count) else 0 end as year_internship_male
	,case when source_stats.internship='year' and gender='f' then sum(count) else 0 end as year_internship_female
	,case when source_stats.internship='year' then sum(total_hour) else 0 end as year_internship_hours

	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source_stats.ACTIVE
	,HES.SORTING_CODE
	--select *
	FROM sird_student_internship_situation source
	inner join sird_student_internship_period_stats source_stats on source.id =source_stats.situation_id
	inner join sird_student_internship_period_hours source_hours  on source.id =source_stats.situation_id


	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN  dbo.OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4 AS SD ON source.school_system_id = SD.SYSTEM_DET_KEY
	INNER JOIN  dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	source.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	,ISCED_ID,DEPARTMENT_NAME

	,hes.HEIP_EDU_SYSTEM
	,hes.HEIP_EDU_SYSTEM_NAME
	,source_stats.internship
	,source_stats.gender	
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source_stats.ACTIVE,HES.SORTING_CODE


)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

,ISCED_ID
,DEPARTMENT_NAME

, HEIP_SYSTEM_ID
, HEIP_SYSTEM_NAME

, UNIVERSITY_KEY
, ACTIVE
, SORTING_CODE

--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



