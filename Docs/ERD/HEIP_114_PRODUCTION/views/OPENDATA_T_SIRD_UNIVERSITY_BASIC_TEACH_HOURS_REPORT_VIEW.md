# OPENDATA_T_SIRD_UNIVERSITY_BASIC_TEACH_HOURS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_BASIC_TEACH_HOURS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    decimal_38_2 Prof
    decimal_38_2 Associate_Prof
    decimal_38_2 Assistant_Prof
    decimal_38_2 Lecturer
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_BASIC_TEACH_HOURS_REPORT_VIEW]
AS

/*=========表==========================================================
教18.專任教師基本授課時數-以「校」統計(每年3月、10月)(111.12首次公布)

=========來源===========================================================
select * from sird_regular_teacher_teaching_hours

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, SEMESTER--學期
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

--編制內專任教師每週基本規定授課時數--
, sum(Prof) as Prof--教授
, sum(Associate_Prof) as Associate_Prof--副教授
, sum(Assistant_Prof) as Assistant_Prof--助理教授
, sum(Lecturer) as Lecturer--講師
, UNIVERSITY_KEY
,ACTIVE
FROM
(
	SELECT
	rm.YEAR,rm.SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME
	
	,CASE WHEN class = 'Prof' THEN SUM(hours) ELSE 0 END AS Prof
	,CASE WHEN class = 'Associate Prof' THEN SUM(hours) ELSE 0 END AS Associate_Prof
	,CASE WHEN class = 'Assistant Prof' THEN SUM(hours) ELSE 0 END AS Assistant_Prof
	,CASE WHEN class = 'Lecturer' THEN SUM(hours) ELSE 0 END AS Lecturer

	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE
	FROM sird_regular_teacher_teaching_hours source
	INNER JOIN  dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = source.period_key
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	RM.YEAR,rm.SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	,class
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE


)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
,SEMESTER
, UNIVERSITY_KEY
, ACTIVE


```



