# OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW {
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
    varchar_8 Rank
    decimal_38_2 total
    decimal_38_2 Exe_Plan
    decimal_38_2 Advisor
    decimal_38_2 Lecturer
    decimal_38_2 Teaching
    decimal_38_2 Class
    decimal_38_2 Apply
    decimal_38_2 Seconded
    decimal_38_2 Other
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW]
AS

/*=========表==========================================================
教21-1.專任教師減授授課時數情形-以「校」統計(每年3月、10月)(111.12首次公布)

=========來源===========================================================
select * from sird_regular_teacher_reducing_teaching_hours

=========欄位數：-======================================================



=========View===========================================================*/
SELECT top  100 percent 
YEAR
, SEMESTER
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

,ISCED_ID
,DEPARTMENT_NAME AS ISCED_NAME


, Rank--職級
, SUM(total)total --小計
, SUM(Exe_Plan)Exe_Plan--兼任行政職或執行專案計畫
, SUM(Advisor)Advisor--論文指導教授
, SUM(Lecturer)Lecturer--教學、研究、服務績效桌著者
, SUM(Teaching)Teaching--新進或擔任客、講座
, SUM(Class)Class--課程安排因素
, SUM(Apply)Apply--申請休假、進修或研究等
, SUM(Seconded)Seconded--借調或合聘教師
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

	,ISCED_ID
	,DEPARTMENT_NAME
	,case when class ='Prof' then '教授' 
	 	  when class ='Associate Prof' then '副教授' 
		  when class ='assistant Prof' then '助理教授' 
		  when class ='lecturer' then '講師' else '-' end as rank
	, SUM(hours)as total 
	,CASE WHEN reasons = '1' THEN SUM(hours) ELSE 0 END AS Exe_Plan
	,CASE WHEN reasons = '2' THEN SUM(hours) ELSE 0 END AS Advisor
	,CASE WHEN reasons = '3' THEN SUM(hours) ELSE 0 END AS Lecturer
	,CASE WHEN reasons = '4' THEN SUM(hours) ELSE 0 END AS Teaching
	,CASE WHEN reasons = '5' THEN SUM(hours) ELSE 0 END AS Class
	,CASE WHEN reasons = '6' THEN SUM(hours) ELSE 0 END AS Apply
	,CASE WHEN reasons = '7' THEN SUM(hours) ELSE 0 END AS Seconded
	,CASE WHEN reasons = '8' THEN SUM(hours) ELSE 0 END AS Other
	

	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE

	FROM sird_regular_teacher_reducing_teaching_hours source
	INNER JOIN  dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = source.period_key
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	,ISCED_ID,DEPARTMENT_NAME
	,source.reasons
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE
	,class



)TOP1
GROUP BY
YEAR,SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

,ISCED_ID
,DEPARTMENT_NAME
,rank

, UNIVERSITY_KEY
, ACTIVE

ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME





```



