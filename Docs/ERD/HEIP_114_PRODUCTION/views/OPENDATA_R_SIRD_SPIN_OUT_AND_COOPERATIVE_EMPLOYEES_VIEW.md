# OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    int Count
    decimal_38_2 Investment
    decimal_38_2 Feedback_Fund
    int category
    int Part_Time
    int Secondment
    int Undergraduate
    int Graduate
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

Create VIEW [dbo].[OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW]
AS

/*=========表==========================================================
研 6.學校衍生企業-以「校」統計(每年 3 月)(111.12 首次公布) 


=========來源===========================================================
--select * from sird_spin_out_and_cooperative_info

=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

, sum(Count)Count--衍生/合作企業數
, sum(Investment)Investment--衍生企業學校資源投入總金額
, sum(Feedback_Fund)Feedback_Fund--衍生/合作企業回饋學校之總金額
,category
,sum(Part_Time)Part_Time--專任教師兼職
,sum(Secondment)Secondment--專任教師借調
,sum(Undergraduate)Undergraduate--在學學生
,sum(Graduate)Graduate--近5年畢業學生


, UNIVERSITY_KEY
,ACTIVE

FROM
(
	SELECT
	source_info.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME
	,SUM(count) AS count
	,category
	,investment
	,feedback_fund
	--,employees

	-- ,CASE WHEN  employees = 'part-time' THEN SUM(source.count) ELSE 0 END AS part_time
	-- ,CASE WHEN  employees = 'secondment' THEN SUM(source.count) ELSE 0 END AS secondment
	-- ,CASE WHEN  employees = 'undergraduate' THEN SUM(source.count) ELSE 0 END AS undergraduate
	-- ,CASE WHEN  employees = 'graduate' THEN SUM(source.count) ELSE 0 END AS graduate
	,sum(part_time)part_time
	,sum(secondment)secondment
	,sum(undergraduate)undergraduate
	,sum(graduate)graduate
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source_info.ACTIVE

	--select *
	FROM sird_spin_out_and_cooperative_info source_info
	inner join (
			select info_id
			,sum(part_time) as part_time
			,sum(secondment) as secondment
			,sum(undergraduate) as undergraduate
			,sum(graduate) as graduate		
			from (
			select info_id
				,CASE WHEN  employees = 'part-time' THEN SUM(source.count) ELSE 0 END AS part_time
				,CASE WHEN  employees = 'secondment' THEN SUM(source.count) ELSE 0 END AS secondment
				,CASE WHEN  employees = 'undergraduate' THEN SUM(source.count) ELSE 0 END AS undergraduate
				,CASE WHEN  employees = 'graduate' THEN SUM(source.count) ELSE 0 END AS graduate
			--select *
			from sird_spin_out_and_cooperative_employees source
			group by info_id,employees)a
			group by info_id
	) h on source_info.id=h.info_id
       
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source_info.university_key = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	source_info.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source_info.ACTIVE
	,category
	,investment
	,feedback_fund

)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
,category
, UNIVERSITY_KEY
, ACTIVE
--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



