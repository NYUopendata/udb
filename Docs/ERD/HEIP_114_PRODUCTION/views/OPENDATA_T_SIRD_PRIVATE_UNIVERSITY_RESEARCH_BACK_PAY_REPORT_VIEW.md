# OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_RESEARCH_BACK_PAY_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_RESEARCH_BACK_PAY_REPORT_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_2 Back_pay
    varchar_19 start_date
    varchar_19 last_date
    varchar_19 improvement_date
    varchar_400 reason
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    int seq
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_RESEARCH_BACK_PAY_REPORT_VIEW]
AS

/*=========表==========================================================
教18.私立學校積欠教師薪資情形-以「校」統計(每年10月)

=========來源===========================================================
select * from sird_private_university_back_pay

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

,Back_pay
,start_date
,last_date
,improvement_date
,reason
, UNIVERSITY_KEY
, ACTIVE
, seq 
FROM
(
	SELECT
	YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME

	,CASE WHEN back_pay = 'Y' THEN '是' ELSE '否' END AS Back_pay		 
    ,start_date,last_date
    ,improvement_date
	,reason
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE
	,rpt_seq as seq
	FROM sird_private_university_back_pay source
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	source.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	

	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE,source.rpt_seq,
    back_pay,start_date,last_date
    ,improvement_date
	,reason

)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
, UNIVERSITY_KEY
, ACTIVE
, seq
,Back_pay
,start_date
,last_date
,improvement_date
,reason
--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



