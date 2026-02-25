# OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW {
    nvarchar_12 YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_100 D_5_COUNT
    varchar_10 D_6_COUNT
    varchar_2 D_7_COUNT
    nvarchar_100 D_8_COUNT
    nvarchar_3 D_9_COUNT
    nvarchar_201 D_10_COUNT
    nvarchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql


Create VIEW [dbo].[OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW] as
/*=========表名=============================================
校13.私立學校董事、監察人名單及其任期資訊-以「校」統計(每年10月)(108.01公布)

=========來源===============================================
select * from SIRD_DIRECTOR_AND_SUPERVISOR_LIST 

=========View===============================================*/	
SELECT
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME, UNIVERSITY_NAME

,CORPORATE_NAME as D_5_COUNT
,STATUS as D_6_COUNT
,GENDER as D_7_COUNT
,NAME as D_8_COUNT
,case when PERIOD='-' then '' else PERIOD end as D_9_COUNT
--,PERIOD as D_9_COUNT
,BEGIN_DATE+'~'+END_DATE  as D_10_COUNT
--,'Y'as ACTIVE
, ACTIVE
, UNIVERSITY_KEY
FROM
(
	select
		YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
		, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
		
		, SL.DATA_NAME AS BUILD_TYPE_NAME		
		, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
		, U.UNIVERSITY_NAME
		,CORPORATE_NAME
	 
--	 ,STATUS
	 ,case  when STATUS='Director' then '董事'
			when STATUS='Controller'then '監察人'
			when STATUS='PublicController'then '公益監察人'
			when STATUS='Chairman' then '董事長'
			--else STATUS
			end as STATUS
	,case when GENDER='Male' then '男'when GENDER='FeMale' then '女' else ' ' end as GENDER
	,NAME,PERIOD

	,BEGIN_DATE
	--,format(datetime,'dd/mm/yyyy')as BEGIN_DATE
	--,convert (datetime,BEGIN_DATE ,100 ) as BEGIN_DATE
	,END_DATE
	, AC.ACTIVE
	
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	
			 
--select * 
		FROM  SIRD_DIRECTOR_AND_SUPERVISOR_LIST  AC --where status ='Chairman'
	--	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
		JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
		--join SSYS_COMBOBOX_LIST as sl2 on AC.MEASURES_KIND =sl2.DATA_ID and sl2.DATA_TYPE='SCHOOL9' 
		--where AC.MEASURES_KIND='A'
		where STATUS  in ('Director','Controller','PublicController','Chairman')
		GROUP BY
		YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND
		,U.UNIVERSITY_TYPE
		,SL.DATA_NAME	,SL1.DATA_NAME	,U.UNIVERSITY_NAME	
		,CORPORATE_NAME,STATUS,NAME,PERIOD,GENDER,BEGIN_DATE,END_DATE
		,AC.ACTIVE
		,UNIVERSITY_MTL.UNIVERSITY_STATE
		,UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY
		,UNIVERSITY_MTL.UNIVERSITY_KEY
	)TOP1
	


```



