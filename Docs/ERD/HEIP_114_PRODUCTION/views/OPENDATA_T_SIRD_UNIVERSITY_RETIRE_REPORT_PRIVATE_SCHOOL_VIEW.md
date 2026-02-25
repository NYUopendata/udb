# OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    int Total
    int Regular
    int Vocational
    int Research
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

Create VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW]
AS

/*=========表==========================================================
教14.公立學校、政府機關(構)退休再任私立學校人數-以「校」統計(每年10月)(111.12首次公布)

=========來源===========================================================
select * from sird_working_after_retirement

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

, sum(Total)Total
, sum(Regular)Regular--專任教師
, sum(Vocational)Vocational--專任職技人員
, sum(Research)Research--研究人員

, UNIVERSITY_KEY
, ACTIVE


FROM
(
	SELECT
	source.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME

	,SUM(COUNT) as Total
	,CASE WHEN position = 'regular' THEN SUM(COUNT) ELSE 0 END AS Regular
	,CASE WHEN position = 'vocational' THEN SUM(COUNT) ELSE 0 END AS Vocational
	,CASE WHEN position = 'research'  THEN SUM(COUNT) ELSE 0 END AS Research
	

	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE

	FROM sird_working_after_retirement source

	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	source.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	
	,position
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE

)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

, UNIVERSITY_KEY
, ACTIVE

--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



