# OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 ISCED_ID
    varchar_200 ISCED_NAME
    varchar_800 D_5_COUNT
    varchar_800 D_6_COUNT
    varchar_12 D_7_COUNT
    varchar_19 D_8_COUNT
    varchar_19 D_9_COUNT
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql





















CREATE VIEW [dbo].[OPENDATA_R_SIRD_REGULAR_TEACHER_ACTIVITIES_REPORT_VIEW]
AS

/*=========表==============================================================
--研8-1.專任教師展演活動-以「系(所)」統計(每年3月)(新增整合研25)
正式機未使用
=========來源==============================================================
--select * from SIRD_REGULAR_TEACHER_ACTIVITIES_STAISTICS

=========欄位數：10=======================================================
--年度	設立別	學校類別	學校名稱	系所名稱	
--展演活動名稱	展演主辦單位	展演活動辦理國家(地區)區域別	
--展演活動起迄日
--								開始日期	結束日期

=========修改記錄：======================================================
2018/11/21 宇傑
修改SBRD_UNIVERSITY_MTL來源取本地端sqlview OPENDATA_B_SBRD_UNIVERSITY_MTL
OPENDATA_B_SBRD_UNIVERSITY_MTL=>[IP].dbo.SBRD_UNIVERSITY_MTL 

2018/12/07 宇傑
註解 'Y' AS ACTIVE => ACTIVE

2018/12/10 淙
學校類別：新增宗教研修學院

=========View============================================================*/
SELECT
YEAR, UNIVERSITY_ID
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME, UNIVERSITY_NAME
,ISCED_ID
,DEPARTMENT_NAME as ISCED_NAME


,DISPLAY_NAME as D_5_COUNT
,DISPLAY_UNIT as D_6_COUNT
,AREA_CHT_NAME as D_7_COUNT
,BEGIN_DATE as D_8_COUNT
,END_DATE as D_9_COUNT

--,cast(0 as decimal) as D_5_COUNT
--,cast(0 as decimal) as D_6_COUNT
--,cast(0 as decimal) as D_7_COUNT
--,cast(0 as decimal) as D_8_COUNT
--,cast(0 as decimal) as D_9_COUNT
--,cast(0 as decimal) as D_10_COUNT
,UNIVERSITY_KEY
--,'Y' as ACTIVE
, ACTIVE

	FROM(
		SELECT
		AC.YEAR, U.UNIVERSITY_ID
		, U.UNIVERSITY_KIND AS BUILD_TYPE_ID
		, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID		
		, SL.DATA_NAME AS BUILD_TYPE_NAME        
		, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
		, U.UNIVERSITY_NAME
		,ISCED_ID
		,DEPARTMENT_NAME 
		,DISPLAY_NAME
		,DISPLAY_UNIT
		,AREA_CHT_NAME
		,BEGIN_DATE,END_DATE
		, CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY
		,AC.ACTIVE
		--select *
		FROM  [heip].dbo.SIRD_REGULAR_TEACHER_ACTIVITIES_STAISTICS AS AC 
		--JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.RPT_MST_KEY 
		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
		JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UM ON um.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
		JOIN OPENDATA_AREA_NATION__REPORT_VIEW AS AREA ON dbo.Padleft(AC.DISPLAY_NATION, N'0', 3) = dbo.Padleft(AREA.NATION_ID, N'0', 3)
--		join
--(
--select * 
--from OPENDATA_AREA_NATION__REPORT_VIEW
--union all
--select
--'000' as area_id
--,'中華民國' as area_cht_name
--,'' as area_eng_name
--,NATION_ID as area_id
--,name as nation_cht_name
--, ENGLISH_NAME as nation_eng_name
--from SYS_NATION
--where name = '中華民國'	
--) AS AREA ON dbo.Padleft(AC.DISPLAY_NATION, N'0', 3) = dbo.Padleft(AREA.NATION_ID, N'0', 3)

		WHERE  U.UNIVERSITY_TYPE not in ('Air')
		--and ac.ACTIVE ='N' 
		--and DATA_SOURCE = 'HEDB'
		--select *from OPENDATA_AREA_NATION__REPORT_VIEW

		--2018/11/9臨時註解 因重復筆數數劇不一樣
	--	GROUP BY
	--YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	--,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
	--,ISCED_ID,DEPARTMENT_NAME
	--, UM.UNIVERSITY_STATE, UM.UNIVERSITY_GROUP_KEY, UM.UNIVERSITY_KEY
	--,DISPLAY_NAME,DISPLAY_UNIT,AREA_CHT_NAME,BEGIN_DATE,END_DATE
		
	--,ac.ACTIVE
	)top1

```



