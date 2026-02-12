# OPENDATA_S_SIRD_UNIVERSITY_PARTTIME_STIPEND_SITUATION_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_UNIVERSITY_PARTTIME_STIPEND_SITUATION_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    int PART_TIME_LEARN_COUNT
    decimal_38_0 PART_TIME_LEARN_NT
    decimal_38_2 PART_TIME_LEARN_HOUR
    int PART_TIME_LABOR_COUNT
    decimal_38_0 PART_TIME_LABOR_NT
    decimal_38_2 PART_TIME_LABOR_HOUR
    int PART_TIME_APPEND_COUNT
    decimal_38_0 PART_TIME_APPEND_NT
    decimal_38_2 PART_TIME_APPEND_HOUR
    int LIFE_LEARN_COUNT
    decimal_38_0 LIFE_LEARN_NT
    decimal_38_2 LIFE_LEARN_HOUR
    int LIFE_APPEND_COUNT
    decimal_38_0 LIFE_APPEND_NT
    decimal_38_2 LIFE_APPEND_HOUR
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql


Create  view 
[dbo].[OPENDATA_S_SIRD_UNIVERSITY_PARTTIME_STIPEND_SITUATION_REPORT_VIEW]
as
/*=========表名=============================================
SirdUniversityPartTimeStipendSituation
學18.學校執行工讀及生活助學金情形-以「校」統計(每年10月)

=========來源===============================================
select * from MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION 


=========View===============================================*/
SELECT
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
,BUILD_TYPE_NAME
,UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
,sum(PART_TIME_LEARN_COUNT) as PART_TIME_LEARN_COUNT
,sum(PART_TIME_LEARN_NT      ) as PART_TIME_LEARN_NT
,sum(cast(PART_TIME_LEARN_HOUR as decimal(18,2))	 ) as PART_TIME_LEARN_HOUR
,sum(PART_TIME_LABOR_COUNT	 ) as PART_TIME_LABOR_COUNT
,sum(PART_TIME_LABOR_NT  ) as PART_TIME_LABOR_NT
,sum(cast(PART_TIME_LABOR_HOUR as decimal(18,2))	 ) as PART_TIME_LABOR_HOUR
,sum(PART_TIME_APPEND_COUNT	 ) as PART_TIME_APPEND_COUNT
,sum(PART_TIME_APPEND_NT  ) as PART_TIME_APPEND_NT
,sum(cast(PART_TIME_APPEND_HOUR as decimal(18,2))	 ) as PART_TIME_APPEND_HOUR
,sum(LIFE_LEARN_COUNT		 ) as LIFE_LEARN_COUNT
,sum(LIFE_LEARN_NT  ) as LIFE_LEARN_NT
,sum(cast(LIFE_LEARN_HOUR as decimal(18,2))		 ) as LIFE_LEARN_HOUR
,sum(LIFE_APPEND_COUNT		 ) as LIFE_APPEND_COUNT
,sum(LIFE_APPEND_NT  ) as LIFE_APPEND_NT
,sum(cast(LIFE_APPEND_HOUR as decimal(18,2)) ) as LIFE_APPEND_HOUR

--,CATEGORY as STIPENDS_CATEGORY
--,TYPE as STIPENDS_TYPE
--,COUNT as PARTICIPANTS
--,NT as AMOUNT_RECEIVED
--,cast(HOUR as decimal(18,2)) as HOUR 

,ACTIVE
,UNIVERSITY_KEY
FROM
(
		SELECT
		year
	
		,U.UNIVERSITY_ID
		, U.UNIVERSITY_KIND AS BUILD_TYPE_ID	
		, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
		,SL.DATA_NAME AS BUILD_TYPE_NAME	
		, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
		, U.UNIVERSITY_NAME
		,CATEGORY
		,TYPE		
		,case when Ac.CATEGORY='工讀助學金' and type='純助學型' then ac.COUNT else 0 end  as PART_TIME_LEARN_COUNT
		,case when Ac.CATEGORY='工讀助學金' and type='純助學型' then ac.NT else 0 end    as PART_TIME_LEARN_NT
		,case when Ac.CATEGORY='工讀助學金' and type='純助學型' then ac.HOUR else 0 end  as PART_TIME_LEARN_HOUR
		,case when Ac.CATEGORY='工讀助學金' and type='勞僱型' then ac.COUNT else 0 end   as PART_TIME_LABOR_COUNT
		,case when Ac.CATEGORY='工讀助學金' and type='勞僱型' then ac.NT else 0 end      as PART_TIME_LABOR_NT
		,case when Ac.CATEGORY='工讀助學金' and type='勞僱型' then ac.HOUR else 0 end    as PART_TIME_LABOR_HOUR
		,case when Ac.CATEGORY='工讀助學金' and type='附服務負擔型' then ac.COUNT else 0 end  as PART_TIME_APPEND_COUNT
		,case when Ac.CATEGORY='工讀助學金' and type='附服務負擔型' then ac.NT else 0 end 	  as PART_TIME_APPEND_NT
		,case when Ac.CATEGORY='工讀助學金' and type='附服務負擔型' then ac.HOUR else 0 end   as PART_TIME_APPEND_HOUR
		,case when Ac.CATEGORY='生活助學金' and type='純助學型' then ac.COUNT else 0 end   LIFE_LEARN_COUNT
		,case when Ac.CATEGORY='生活助學金' and type='純助學型' then ac.NT else 0 end 	   LIFE_LEARN_NT
		,case when Ac.CATEGORY='生活助學金' and type='純助學型' then ac.HOUR else 0 end    LIFE_LEARN_HOUR
		,case when Ac.CATEGORY='生活助學金' and type='附服務負擔型' then ac.COUNT else 0 end  as LIFE_APPEND_COUNT
		,case when Ac.CATEGORY='生活助學金' and type='附服務負擔型' then ac.NT else 0 end 	  as LIFE_APPEND_NT
		,case when Ac.CATEGORY='生活助學金' and type='附服務負擔型' then ac.HOUR else 0 end   as LIFE_APPEND_HOUR
		,ac.ACTIVE	
		, CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY

		--select *
		FROM MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION AC	
	--	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.RPT_MST_KEY 
		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
		JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UM ON um.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	
		WHERE  U.UNIVERSITY_TYPE not in ('Air') 	
		
		GROUP BY
		YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		
		,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
		, um.UNIVERSITY_STATE, um.UNIVERSITY_GROUP_KEY, um.UNIVERSITY_KEY
		,CATEGORY
		,TYPE		
		,AC.COUNT
		,AC.NT
		,AC.HOUR				
		,ac.ACTIVE
				
		)top1		
		group by 
		YEAR, UNIVERSITY_ID, UNIVERSITY_NAME
		, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
		,BUILD_TYPE_NAME
		,UNIVERSITY_TYPE_NAME
		, UNIVERSITY_NAME
				
		,ACTIVE
		,UNIVERSITY_KEY


```



