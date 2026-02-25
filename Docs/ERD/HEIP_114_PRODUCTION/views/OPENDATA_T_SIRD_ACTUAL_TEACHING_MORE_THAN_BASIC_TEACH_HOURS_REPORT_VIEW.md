# OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 ISCED_ID
    varchar_150 ISCED_NAME
    varchar_8 Class
    int Student_Num
    int Course
    int Guide
    int Other
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW]
AS

/*=========表==========================================================
★教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計(每年3月、10月)(111.12首次公布)

=========來源===========================================================
select * from sird_regular_teacher_teaching_hours_greater_then_rules

=========欄位數：-======================================================



=========View===========================================================*/
SELECT top 100 PERCENT
YEAR
,SEMESTER
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

,ISCED_ID
,DEPARTMENT_NAME AS ISCED_NAME


, Class--職級
, SUM(Student_Num)Student_Num--因課程修讀學生人數較多
, SUM(Course)Course--因帶領學生校外實習或課程安排
, SUM(Guide)Guide--因帶領學生畢業專題或論文指導
, SUM(Other)Other--其他


, UNIVERSITY_KEY
,ACTIVE

FROM
(
	SELECT
	RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME

	,isced_id
	,DEPARTMENT_NAME
	,case when class ='Prof' then '教授' 
	 	  when class ='Associate Prof' then '副教授' 
		  when class ='assistant Prof' then '助理教授' 
		  when class ='lecturer' then '講師' else '-' end as class
	,CASE WHEN reasons = '1' THEN SUM(COUNT) ELSE 0 END AS Student_Num
	,CASE WHEN reasons = '2' THEN SUM(COUNT) ELSE 0 END AS Course
	,CASE WHEN reasons = '3' THEN SUM(COUNT) ELSE 0 END AS Guide
	,CASE WHEN reasons = '4' THEN SUM(COUNT) ELSE 0 END AS Other
	
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE

	FROM sird_regular_teacher_teaching_hours_greater_then_rules source
	INNER JOIN  dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = source.period_key
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')  and  class!='Teaching Assistant'
	GROUP BY
	RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	,ISCED_ID,DEPARTMENT_NAME	

	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.reasons
	,source.class
	,source.ACTIVE

	
)TOP1
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

,ISCED_ID
,DEPARTMENT_NAME
,class
, UNIVERSITY_KEY
, ACTIVE

ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME





```



