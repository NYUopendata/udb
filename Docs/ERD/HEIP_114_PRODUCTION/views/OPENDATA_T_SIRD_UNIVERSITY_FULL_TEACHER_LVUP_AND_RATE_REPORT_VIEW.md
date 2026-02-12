# OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_2 D_5_COUNT
    nvarchar_50 PROMOTION_TYPE_ID
    varchar_24 D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    decimal_10_2 D_12_COUNT
    varchar_12 UNIVERSITY_KEY
    nvarchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql


Create  VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW]
AS
/*=========表名=============================================
教7.專任教師升等通過人數及其通過比率-以「校」統計(每年10月) (108.01公布)
SirdUniversityFullTeacherLvUpAndRate
=========來源===============================================
select * from SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS WHERE ACTIVE='N'


=========View===============================================*/	
select
	top1.YEAR, UNIVERSITY_ID, UKIND AS BUILD_TYPE_ID, UTYPE AS UNIVERSITY_TYPE_ID
	,UNIVERSITY_KIND AS BUILD_TYPE_NAME
	, UNIVERSITY_TYPE AS UNIVERSITY_TYPE_NAME
	, UNIVERSITY_NAME

	--是否為教育部全部授權自審學校
	,MOE_AUTHORIZE as D_5_COUNT
	,PROMOTION_TYPE_ID AS PROMOTION_TYPE_ID
	--專任教師升等方式
	,PROMOTION_TYPE as D_6_COUNT

	--專任教師申請升等之人數
	,sum(STATE1_PROMOTION_RANK_COUNT) as D_7_COUNT 

	--專任教師通過升等之各職級人數
	--升等教授人數(B) 升等副教授人數(C)	升等助理教授人數(D)	小計((E)=B+C+D)
	,sum(STATE2_PROMOTION_RANK_COUNT) as D_8_COUNT
	,sum(STATE3_PROMOTION_RANK_COUNT) as D_9_COUNT
	,sum(STATE4_PROMOTION_RANK_COUNT) as D_10_COUNT
	,sum(STATE5_PROMOTION_RANK_COUNT) as D_11_COUNT	

--專任教師通過升等比率(F)=(E/A)X100%
--, sum(cast(ROUND(STATE5_PROMOTION_RANK_COUNT/STATE1_PROMOTION_RANK_COUNT,2)as decimal)*100) as D_12_COUNT
,CASE WHEN SUM(ISNULL(STATE5_PROMOTION_RANK_COUNT,0)) <= 0 OR SUM(ISNULL(STATE1_PROMOTION_RANK_COUNT,0)) <= 0 
THEN 0 
when cast(round(cast(SUM(ISNULL(STATE5_PROMOTION_RANK_COUNT,0)) as decimal(10,4))/cast(SUM(ISNULL(STATE1_PROMOTION_RANK_COUNT,0)) as decimal(10,4)),4)*100 as decimal(10,2))>100 then 100  
else
cast(round(cast(SUM(ISNULL(STATE5_PROMOTION_RANK_COUNT,0)) as decimal(10,4))/cast(SUM(ISNULL(STATE1_PROMOTION_RANK_COUNT,0)) as decimal(10,4)),4)*100 as decimal(10,2))
END
AS D_12_COUNT


,UNIVERSITY_KEY

, ACTIVE
--,'N' as ACTIVE
	from
	(
--高教
		SELECT
		ac.year
		,U.UNIVERSITY_ID
		, U.UNIVERSITY_KIND AS UKIND	
		, U.UNIVERSITY_TYPE AS UTYPE
		,SL.DATA_NAME AS UNIVERSITY_KIND	
		, SL1.DATA_NAME  AS UNIVERSITY_TYPE
		, U.UNIVERSITY_NAME
		,case when ac.MOE_AUTHORIZE ='Y' then '是' else '否'end as MOE_AUTHORIZE
		,ac.PROMOTION_TYPE as PROMOTION_TYPE_ID
		,case
			when ac.PROMOTION_TYPE= 'AcademicWork' then '專門著作' 
			when ac.PROMOTION_TYPE= 'AcademicWork-Academic' then '專門著作(學術)' 
			when ac.PROMOTION_TYPE= 'AcademicWork-PedagogicalPractice' then '專門著作(教學實踐研究)' 
			when ac.PROMOTION_TYPE='Pedagogical' then'教學實務(技術報告)'
			when ac.PROMOTION_TYPE='Thesis' then'學位論文(文憑送審)'
			when ac.PROMOTION_TYPE='AppliedTech' then '技術研發(技術報告)'
			when ac.PROMOTION_TYPE='ArtWork' then '文藝創作展演(作品及成就)'
			when ac.PROMOTION_TYPE='Sports' then '體育競賽(作品及成就)'
		 end as PROMOTION_TYPE
		 
		 ,case when RANK='-' then sum(COUNT) else 0  end as STATE1_PROMOTION_RANK_COUNT

		 ,case when RANK='Prof.' then  sum(COUNT)  else 0 end as STATE2_PROMOTION_RANK_COUNT
		 ,case when Rank='A.P.' then sum(COUNT)  else 0  end as STATE3_PROMOTION_RANK_COUNT
		 ,case when Rank='Asst.Prof.' then sum(COUNT)  else 0 end as STATE4_PROMOTION_RANK_COUNT
		 ,case when Rank in ('Prof.','A.P.','Asst.Prof.') then sum(COUNT)  else 0 end as STATE5_PROMOTION_RANK_COUNT

		, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
		,AC.ACTIVE

		--select *			
		FROM SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS AC
		--JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.RPT_MST_KEY 
		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
		JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID

		WHERE  U.UNIVERSITY_TYPE not in ('Air')
		--and ac.ACTIVE ='N' 
		--and DATA_SOURCE = 'HEDB'
		
		GROUP BY
		YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
		, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY

		,MOE_AUTHORIZE,PROMOTION_TYPE,PROMOTION_STATUS,RANK
		,ac.ACTIVE	
		)top1		

	GROUP BY
	YEAR, UNIVERSITY_ID, UKIND, UTYPE,
	UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME
	,MOE_AUTHORIZE
	,PROMOTION_TYPE_ID
	,PROMOTION_TYPE
	,PROMOTION_TYPE
	,ACTIVE
	,UNIVERSITY_KEY


```



