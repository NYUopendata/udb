# OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 AREA
    int D_3_COUNT
    int D_4_COUNT
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql





















CREATE VIEW [dbo].[OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW]
AS

/*=========表=============================================================
--研6-2. 學校及專任教師學術交流活動情形表-以「校」統計(10月)
--SirdUniversityFullTeacherAndForeignExpertAcadExchange
正式機未使用
=========來源=============================================================
--select * from SIRD_TEACHER_AND_FOREIGNEXPORT_ACADEXCHANGE

=========欄位數：7========================================================
--學年度	設立別	學校類別	學校名稱	
--	國家(地區)區域別
--境外學者來訪人次	專任教師參與人次

=========修改記錄：=======================================================
2018/11/21 宇傑
修改SBRD_UNIVERSITY_MTL來源取本地端sqlview OPENDATA_B_SBRD_UNIVERSITY_MTL
OPENDATA_B_SBRD_UNIVERSITY_MTL=>[IP].dbo.SBRD_UNIVERSITY_MTL 

2018/12/07 宇傑
註解 'Y' AS ACTIVE => ACTIVE

2018/12/10 淙
學校類別：新增宗教研修學院

=========View=============================================================*/
SELECT
YEAR, UNIVERSITY_ID
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME, UNIVERSITY_NAME

,AREA

,SUM(F1) AS D_3_COUNT
,SUM(T1) AS D_4_COUNT

--,cast(0 as int) as D_5_COUNT
--,cast(0 as int) as D_6_COUNT
--,cast(0 as int) as D_7_COUNT
--,cast(0 as int) as D_8_COUNT
--,cast(0 as int) as D_9_COUNT

--,cast(0 as int) as D_10_COUNT
--,cast(0 as int) as D_11_COUNT
--,cast(0 as int) as D_12_COUNT
--,cast(0 as int) as D_13_COUNT
--,cast(0 as int) as D_14_COUNT
--,'Y' as ACTIVE
, ACTIVE
, UNIVERSITY_KEY
FROM
(
	SELECT
	RM.YEAR
	,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME
		
	, AREA_ID
	, AREA_CHT_NAME AS AREA
	
	,CASE WHEN OBJECT = 'ForeignVisit' THEN SUM(COUNT) ELSE 0 END F1
	,CASE WHEN OBJECT = 'TeacherParticipate' THEN SUM(COUNT) ELSE 0 END T1
	
	, AC.ACTIVE
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	--SELECT *
	FROM [HEIP].dbo.SIRD_TEACHER_AND_FOREIGNEXPORT_ACADEXCHANGE AC	 
	INNER JOIN  dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	JOIN OPENDATA_AREA_NATION__REPORT_VIEW AS AREA ON dbo.Padleft(AC.NATION, N'0', 3) = dbo.Padleft(AREA.NATION_ID, N'0', 3)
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
--) AS AREA ON dbo.Padleft(AC.NATION, N'0', 3) = dbo.Padleft(AREA.NATION_ID, N'0', 3)

	
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, SL.DATA_NAME, SL1.DATA_NAME
	, U.UNIVERSITY_NAME
	--, ISCED_ID
	--, DEPARTMENT_NAME
	, OBJECT
	, AREA_ID, AREA_CHT_NAME
	, AC.ACTIVE	
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
)TOP1
GROUP BY
YEAR
, UNIVERSITY_ID
, BUILD_TYPE_ID		
, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME		
, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

, AREA_ID
, AREA
, ACTIVE
, UNIVERSITY_KEY








```



