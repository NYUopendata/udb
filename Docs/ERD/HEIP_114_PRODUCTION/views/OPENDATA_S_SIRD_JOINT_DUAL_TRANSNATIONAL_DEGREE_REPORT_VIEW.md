# OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_3 AREA_ID
    varchar_12 AREA
    varchar_12 NATION_ID
    varchar_100 NATION_CHT_NAME
    varchar_30 PartnerUiveristyCount
    int JointDualDegreeCount
    varchar_30 AcademicExchangeCount
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql


Create  VIEW [dbo].[OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW]
AS


/*=========表名=============================================
學11.學校建立跨國學位合作（雙聯學制）之校數-以「校」統計

=========來源===============================================
select * from SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION WHERE ACTIVE='N'

=========View===============================================*/
select
YEAR
	,UNIVERSITY_ID, BUILD_TYPE_ID		
	,UNIVERSITY_TYPE_ID
	,BUILD_TYPE_NAME		
	,UNIVERSITY_TYPE_NAME
	,UNIVERSITY_NAME

	, AREA_ID
	, AREA
	,NATION_ID
	,NATION_CHT_NAME
	--, JointDualDegreeCount as COOPERATION_SCHOOL
	--,COLLABORATION_ITEM
	,case when  year >106 then  cast (PartnerUiveristyCount as varchar) else '...' end as PartnerUiveristyCount
	,JointDualDegreeCount
	,case when  year >106 then  cast (AcademicExchangeCount as varchar) else '...' end as AcademicExchangeCount
	,ACTIVE
	,UNIVERSITY_KEY
from
(
select YEAR,UNIVERSITY_ID, BUILD_TYPE_ID		
	,UNIVERSITY_TYPE_ID
	,BUILD_TYPE_NAME		
	,UNIVERSITY_TYPE_NAME
	,UNIVERSITY_NAME

	, AREA_ID
	, AREA
	,NATION_ID
	,NATION_CHT_NAME
	,sum(PartnerUiveristyCount) as PartnerUiveristyCount
	,sum(JointDualDegreeCount) as JointDualDegreeCount
	,sum(AcademicExchangeCount) as AcademicExchangeCount
	,ACTIVE
	,UNIVERSITY_KEY
from (

	SELECT
	YEAR
	,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME  AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME

	, AREA_ID
	, AREA_CHT_NAME AS AREA
	,area.NATION_ID
	,NATION_CHT_NAME
	, SUM(COUNT) AS COOPERATION_SCHOOL
--	,COLLABORATION_ITEM
	,case when COLLABORATION_ITEM='PartnerUiveristy' and NT='-' then  cast (sum(count) as varchar) else 0 end as PartnerUiveristyCount
	,case when COLLABORATION_ITEM='JointDualDegree'  then sum(count) else 0 end as JointDualDegreeCount
	,case when COLLABORATION_ITEM='AcademicExchange'  then  cast (sum(count) as varchar) else 0 end as AcademicExchangeCount
	, AC.ACTIVE
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	--select *
	FROM SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION AC	 
	JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	JOIN OPENDATA_AREA_NATION__REPORT_VIEW AS AREA ON dbo.Padleft(AC.NATION_ID, N'0', 3) = dbo.Padleft(AREA.NATION_ID, N'0', 3)
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR')  
	--and NT='-'
	--and UNIVERSITY_NAME like '%朝陽%' and AREA_CHT_NAME like'%大陸%'

	--and COLLABORATION_ITEM='JointDualDegree'
	 
	GROUP BY
	YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, SL.DATA_NAME, SL1.DATA_NAME
	, U.UNIVERSITY_NAME
	, AREA_ID, AREA_CHT_NAME
	,area.NATION_ID
	,NATION_CHT_NAME
	,COLLABORATION_ITEM
	,NT
	, AC.ACTIVE
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	)A

group by 
YEAR,UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
	, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
	, UNIVERSITY_NAME
	, AREA_ID, AREA
	,NATION_ID
	,NATION_CHT_NAME
	, ACTIVE
	,UNIVERSITY_KEY

	
)top1
--where COOPERATION_SCHOOL <> 0




```



