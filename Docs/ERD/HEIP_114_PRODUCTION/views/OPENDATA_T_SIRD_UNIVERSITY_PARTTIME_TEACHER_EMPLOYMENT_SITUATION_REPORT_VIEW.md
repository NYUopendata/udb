# OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    int Fired_Major_Total
    int Fired_Major_Y
    int Fired_Major_N
    int Rehired_Major_Total
    int Rehired_Major_Y
    int Rehired_Major_N
    int New_Major_Total
    int New_Major_Y
    int New_Major_N
    int HireTotal
    int HireTotal_Y
    int HireTotal_N
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW]
AS

/*=========表==========================================================
教15.兼任教師聘任情形-以「校」統計(每年10月) (111.12首次公布)

=========來源===========================================================
select * from sird_part_time_teacher_recruitment

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

, sum(Fired_Major_Total)Fired_Major_Total
, sum(Fired_Major_Y)Fired_Major_Y--不予再聘人數Y
, sum(Fired_Major_N)Fired_Major_N--不予再聘人數N

, sum(Rehired_Major_Total)Rehired_Major_Total
, sum(Rehired_Major_Y)Rehired_Major_Y--再聘人數_本職Y
, sum(Rehired_Major_N)Rehired_Major_N--再聘人數_本職N

, sum(New_Major_Total) New_Major_Total
, sum(New_Major_Y) New_Major_Y--新聘人數_本職Y
, sum(New_Major_N) New_Major_N--新聘人數_本職N

,sum(Rehired_Major_Total+New_Major_Total)as HireTotal
,sum(Rehired_Major_Y+New_Major_Y)AS HireTotal_Y
,sum(Rehired_Major_N+New_Major_N) AS HireTotal_N

, UNIVERSITY_KEY
,ACTIVE

FROM
(
	SELECT
	source.year,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME
	,CASE WHEN situation = 'fired' THEN SUM(COUNT) ELSE 0 END AS Fired_Major_Total
	,CASE WHEN situation = 'fired' and major_job='y' THEN SUM(COUNT) ELSE 0 END AS Fired_Major_Y
	,CASE WHEN situation = 'fired' and major_job='n' THEN SUM(COUNT) ELSE 0 END AS Fired_Major_N
	,CASE WHEN situation = 'rehired' THEN SUM(COUNT) ELSE 0 END AS Rehired_Major_Total
	,CASE WHEN situation = 'rehired' and major_job='y' THEN SUM(COUNT) ELSE 0 END AS Rehired_Major_Y
	,CASE WHEN situation = 'rehired' and major_job='n' THEN SUM(COUNT) ELSE 0 END AS Rehired_Major_N
	,CASE WHEN situation = 'new' THEN SUM(COUNT) ELSE 0 END AS New_Major_Total
	,CASE WHEN situation = 'new' and major_job='y' THEN SUM(COUNT) ELSE 0 END AS New_Major_Y
	,CASE WHEN situation = 'new' and major_job='n' THEN SUM(COUNT) ELSE 0 END AS New_Major_N


	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE

	FROM sird_part_time_teacher_recruitment source
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	source.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME

	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE
	,situation,major_job

)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

, UNIVERSITY_KEY
, ACTIVE
--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



