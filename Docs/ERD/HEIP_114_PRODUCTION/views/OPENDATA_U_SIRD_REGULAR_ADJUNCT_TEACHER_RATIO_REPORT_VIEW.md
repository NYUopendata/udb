# OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    int Full_Teacher_Required
    int Full_Teacher_Elective
    int Part_Teacher_Required
    int Part_Teacher_Elective
    decimal_15_2 Full_Ratio
    decimal_15_2 Part_Ratio
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql



CREATE view [dbo].[OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW] as 
/*=========表========================================================
--校17.學校課程數由專兼任教師授課數及其比率-以「校」統計

=========來源=======================================================
select * from SIRD_REGULAR_ADJUNCT_TEACHER_RATIO 


=========View=======================================================*/
SELECT
YEAR, SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME
, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

, SUM(STAT1_COUNT) AS Full_Teacher_Required
, SUM(STAT2_COUNT) AS Full_Teacher_Elective
, SUM(STAT3_COUNT) AS Part_Teacher_Required
, SUM(STAT4_COUNT) AS Part_Teacher_Elective
, cast(full_time_teacher_teaching_ratio as decimal(15,2)) AS Full_Ratio
, cast(part_time_teacher_teaching_ratio as decimal(15,2)) AS Part_Ratio
, ACTIVE
, SORTING_CODE
, UNIVERSITY_KEY
FROM
(
	SELECT
	RM.YEAR, RM.SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME

	, CASE WHEN teacher_type = 'Full'  and course_type ='Required' then sum(allocation) else 0 end AS STAT1_COUNT
	, CASE WHEN teacher_type = 'Full'  and course_type ='Elective' then sum(allocation) else 0 end AS STAT2_COUNT
	, CASE WHEN teacher_type = 'Part'  and course_type ='Required' then sum(allocation)  else 0 end AS STAT3_COUNT
	, CASE WHEN teacher_type = 'Part'  and course_type ='Elective' then sum(allocation)  else 0 end AS STAT4_COUNT
	,full_time_teacher_teaching_ratio
	,part_time_teacher_teaching_ratio

	, data.ACTIVE
	, 0 as SORTING_CODE
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	
	
    from sird_regular_adjunct_teacher_ratio data
    inner join sird_regular_course_teaching_allocation ta on data.id=ta.teacher_course_id
    inner join SYS_B_UNIVERSITY u on data.university_key=u.UNIVERSITY_KEY
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = data.period_key
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') 
	GROUP BY
	RM.YEAR, RM.SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND
	, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME
	, U.UNIVERSITY_NAME, data.ACTIVE
	,allocation,teacher_type,course_type
	,full_time_teacher_teaching_ratio,part_time_teacher_teaching_ratio
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
)TOP1
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME
, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
, ACTIVE
, SORTING_CODE
, UNIVERSITY_KEY
,full_time_teacher_teaching_ratio,part_time_teacher_teaching_ratio




	

```



