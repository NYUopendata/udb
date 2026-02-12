# OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 AREA
    int D_5_COUNT
    int D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql

















CREATE VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_REGULAR_RESEARCHERS_REPORT_VIEW]
AS
/*=========表名=============================================
教14. 專任研究人員及博士後研究人員表-以「校」統計(每年3月、10月)(新增整合教26)
=========來源===============================================
select * from SIRD_REGULAR_RESEARCHERS_STATISTICS 

=========欄位數：14==========================================
-學年度	學期	設立別	學校類別	學校名稱	國家(地區)區域別
--	各等級 專任研究人員數	博士後研究人員數 
--						研究員	副研究員	助理研究員	研究助理	

=========修改記錄：=========================================
2018/11/22 宇傑
修改SBRD_UNIVERSITY_MTL來源取本地端sqlview OPENDATA_B_SBRD_UNIVERSITY_MTL
OPENDATA_B_SBRD_UNIVERSITY_MTL=>[IP].dbo.SBRD_UNIVERSITY_MTL 

--2018/12/10 嘉揚
--學校類別新增宗教研修學院

=========View===============================================*/	

SELECT
YEAR, SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
--,ISCED_ID
,BUILD_TYPE_NAME
,UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
--,ISCED_NAME
--,'test' as D_5_COUNT
,AREA
, sum(STAT1_RESEARCH_LEVEL) as D_5_COUNT
, sum(STAT2_RESEARCH_LEVEL) as D_6_COUNT
, sum(STAT3_RESEARCH_LEVEL) as D_7_COUNT
, sum(STAT4_RESEARCH_LEVEL) as D_8_COUNT
, sum(STAT5_RESEARCH_LEVEL) as D_9_COUNT
--,'Y' as ACTIVE
, ACTIVE
,UNIVERSITY_KEY

--select *
FROM
(
		SELECT
		year
		,SEMESTER
		,U.UNIVERSITY_ID
		, U.UNIVERSITY_KIND AS BUILD_TYPE_ID	
		, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
		,SL.DATA_NAME AS BUILD_TYPE_NAME	
		, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
		, U.UNIVERSITY_NAME
		,AREA.AREA_CHT_NAME as AREA
		,case when ac.RESEARCH_LEVEL ='1' then SUM(COUNT)ELSE 0   END AS STAT1_RESEARCH_LEVEL
		,case when ac.RESEARCH_LEVEL ='2' then SUM(COUNT)ELSE 0   END AS STAT2_RESEARCH_LEVEL
		,case when ac.RESEARCH_LEVEL ='3' then SUM(COUNT)ELSE 0   END AS STAT3_RESEARCH_LEVEL
		,case when ac.RESEARCH_LEVEL ='4' then SUM(COUNT)ELSE 0   END AS STAT4_RESEARCH_LEVEL
		,case when ac.RESEARCH_LEVEL ='5' then SUM(COUNT)ELSE 0   END AS STAT5_RESEARCH_LEVEL		
			--when ac.RESEARCH_LEVEL ='2' then '副研究員'
			--when ac.RESEARCH_LEVEL ='3' then '助理研究員'
			--when ac.RESEARCH_LEVEL ='4' then '研究助理'
			--when ac.RESEARCH_LEVEL ='5' then '博士後研究'
		,ac.ACTIVE	
		, CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY

		--select *
		FROM [heip].dbo.SIRD_REGULAR_RESEARCHERS_STATISTICS AC	
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.RPT_MST_KEY 
		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
		JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UM ON um.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
		JOIN OPENDATA_AREA_NATION__REPORT_VIEW AS AREA ON dbo.Padleft(AC.NATION, N'0', 3) = dbo.Padleft(AREA.NATION_ID, N'0', 3)
	--	join
	--(
	--	select * 
	--	from OPENDATA_AREA_NATION__REPORT_VIEW
	--	union all
	--	select
	--	'000' as area_id
	--	,'中華民國' as area_cht_name
	--	,'' as area_eng_name
	--	,NATION_ID as area_id
	--	,name as nation_cht_name
	--	, ENGLISH_NAME as nation_eng_name
	--	from SYS_NATION
	--	where name = '中華民國'	
	--)  AS AREA ON dbo.Padleft(AC.NATION, N'0', 3) = dbo.Padleft(AREA.NATION_ID, N'0', 3)
		--select * from OPENDATA_AREA_NATION__REPORT_VIEW
		WHERE  U.UNIVERSITY_TYPE not in ('Air') 
		--and ac.ACTIVE ='N' 
		--and DATA_SOURCE = 'HEDB'
	
		
		GROUP BY
		YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SEMESTER
		,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
		, um.UNIVERSITY_STATE, um.UNIVERSITY_GROUP_KEY, um.UNIVERSITY_KEY
		,AREA_CHT_NAME
		,RESEARCH_LEVEL
				
		,ac.ACTIVE
		
		
		)top1		
		group by 
		YEAR, UNIVERSITY_ID, UNIVERSITY_NAME
		, SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
		,BUILD_TYPE_NAME
		,UNIVERSITY_TYPE_NAME
		, UNIVERSITY_NAME
		,AREA
		,ACTIVE
		,UNIVERSITY_KEY


```



