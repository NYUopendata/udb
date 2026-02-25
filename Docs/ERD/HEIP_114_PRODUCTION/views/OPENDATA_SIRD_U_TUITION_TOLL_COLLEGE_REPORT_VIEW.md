# OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_8000 D_5_COUNT
    varchar_8000 D_6_COUNT
    varchar_8000 D_7_COUNT
    varchar_8000 D_8_COUNT
    varchar_8000 D_9_COUNT
    varchar_8000 D_10_COUNT
    varchar_8000 D_11_COUNT
    varchar_8000 D_12_COUNT
    varchar_8000 D_13_COUNT
    varchar_8000 D_14_COUNT
    varchar_8000 D_15_COUNT
    varchar_8000 D_16_COUNT
    varchar_8000 D_17_COUNT
    varchar_8000 D_18_COUNT
    varchar_8000 D_19_COUNT
    varchar_8000 D_20_COUNT
    varchar_8000 D_21_COUNT
    varchar_8000 D_22_COUNT
    varchar_8000 D_23_COUNT
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql


Create  VIEW [dbo].[OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW]
AS
/*=========表名=============================================
日間學士班以下學費、雜費收費基準-以「學院」統計

=========來源===============================================
select * from MOE_TUITION_FEE_STANDARD 

=========View===============================================*/
SELECT
YEAR,UNIVERSITY_ID, BUILD_TYPE_ID		
,UNIVERSITY_TYPE_ID
,BUILD_TYPE_NAME		
,UNIVERSITY_TYPE_NAME
,UNIVERSITY_NAME

,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB1),1),'.00',''),0) AS D_5_COUNT  	   
,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB2),1),'.00',''),0) AS D_6_COUNT  	   
,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB3),1),'.00',''),0) AS D_7_COUNT  	   
,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB4),1),'.00',''),0) AS D_8_COUNT  	   
,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB5),1),'.00',''),0) AS D_9_COUNT  	   
,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB6),1),'.00',''),0) AS D_10_COUNT  	   
,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB7),1),'.00',''),0) AS D_11_COUNT  	   
,ISNULL(Replace(Convert(Varchar(12),CONVERT(money,DB8),1),'.00',''),0) AS D_12_COUNT  	   
--,Replace(Convert(Varchar(12),CONVERT(money,D21),1),'.00','') AS D_13_COUNT  	   
--,Replace(Convert(Varchar(12),CONVERT(money,D22),1),'.00','') AS D_14_COUNT  	   
--,Replace(Convert(Varchar(12),CONVERT(money,D23),1),'.00','') AS D_15_COUNT  	   
--,Replace(Convert(Varchar(12),CONVERT(money,D24),1),'.00','') AS D_16_COUNT  	   
--,case when len(D21)
,case when len(D21)<8 then Replace(Convert(Varchar(12),CONVERT(money,D21),1),'.00','') when  d21 is null then '0' else D21 end as D_13_COUNT
,case when len(D22)<8 then Replace(Convert(Varchar(12),CONVERT(money,D22),1),'.00','') when  D22 is null then '0' else D22 end as D_14_COUNT
,case when len(D23)<8 then Replace(Convert(Varchar(12),CONVERT(money,D23),1),'.00','') when  D23 is null then '0' else D23 end as D_15_COUNT
,case when len(D24)<8 then Replace(Convert(Varchar(12),CONVERT(money,D24),1),'.00','') when  D24 is null then '0' else D24 end as D_16_COUNT

--校1-3新欄位
,case when len(D25)<8 then Replace(Convert(Varchar(12),CONVERT(money,D25),1),'.00','') when  D25 is null then '0' else D25 end as D_17_COUNT
,case when len(D26)<8 then Replace(Convert(Varchar(12),CONVERT(money,D26),1),'.00','') when  D26 is null then '0' else D26 end as D_18_COUNT
,case when len(D27)<8 then Replace(Convert(Varchar(12),CONVERT(money,D27),1),'.00','') when  D27 is null then '0' else D27 end as D_19_COUNT
,case when len(D28)<8 then Replace(Convert(Varchar(12),CONVERT(money,D28),1),'.00','') when  D28 is null then '0' else D28 end as D_20_COUNT
,case when len(D29)<8 then Replace(Convert(Varchar(12),CONVERT(money,D29),1),'.00','') when  D29 is null then '0' else D29 end as D_21_COUNT
,case when len(D30)<8 then Replace(Convert(Varchar(12),CONVERT(money,D30),1),'.00','') when  D30 is null then '0' else D30 end as D_22_COUNT
,case when len(D31)<8 then Replace(Convert(Varchar(12),CONVERT(money,D31),1),'.00','') when  D31 is null then '0' else D31 end as D_23_COUNT
--,DB1 AS D_5_COUNT
--,DB2 AS D_6_COUNT
--,DB3 AS D_7_COUNT
--,DB4 AS D_8_COUNT
--,DB5 AS D_9_COUNT
--,DB6 AS D_10_COUNT
--,DB7 AS D_11_COUNT
--,DB8 AS D_12_COUNT
--,D21 AS D_13_COUNT
--,D22 AS D_14_COUNT
--,D23 AS D_15_COUNT
--,D24 AS D_16_COUNT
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
	, AC.CLASSIFICATION
	, FEE

	--, CASE WHEN AC.CLASSIFICATION = 'DB1' then FEE ELSE '' end AS D_5_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'DB2' then FEE ELSE '' end AS D_6_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'DB3' then FEE ELSE '' end AS D_7_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'DB4' then FEE ELSE '' end AS D_8_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'DB5' then FEE ELSE '' end AS D_9_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'DB6' then FEE ELSE '' end AS D_10_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'DB7' then FEE ELSE '' end AS D_11_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'DB8' then FEE ELSE '' end AS D_12_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'D21' then FEE ELSE '' end AS D_13_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'D22' then FEE ELSE '' end AS D_14_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'D23' then FEE ELSE '' end AS D_15_COUNT
	--, CASE WHEN AC.CLASSIFICATION = 'D24' then FEE ELSE '' end AS D_16_COUNT
	, AC.ACTIVE
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	from MOE_TUITION_FEE_STANDARD AC	 
	JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR')
)TOP1
PIVOT
(
	MAX(FEE)
	FOR CLASSIFICATION IN (DB1, DB2, DB3, DB4, DB5, DB6, DB7, DB8, D21, D22, D23, D24,D25,D26,D27,D28,D29,D30,D31)	
) PivotTable



```



