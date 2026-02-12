# OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_2 adjustment
    varchar_4 payment
    varchar_25 agreement
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    int seq
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW]
AS

/*=========表==========================================================
教17.私立學校調整學術研究加給情形-以「校」統計(每年3、10月)

=========來源===========================================================
select * from sird_payment_of_academic_research

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR,SEMESTER
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME
,case when adjustment ='y' then '是'
when adjustment='n' then '否' else adjustment end as   adjustment
,case when payment ='h' then '調高'
when payment='l' then '調低' else payment end as   payment
,case when agreement ='all' then '全部同意'
when agreement='part' then '部分同意' 
when agreement='denied' then '全部不同意' 
when agreement='finished' then '全部完成'
when agreement='partially_finished' then '部分完成'
else agreement end as   agreement

, UNIVERSITY_KEY
,ACTIVE


, seq
FROM
(
	SELECT
	YEAR,SEMESTER,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME
    ,Adjustment
    ,Payment
    ,Agreement
    
	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE
	,source.rpt_seq seq
	--select *
	FROM sird_payment_of_academic_research source
	INNER JOIN  dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = source.period_key
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.university_key = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE,rpt_seq
	,Adjustment
    ,Payment
    ,Agreement
	,SEMESTER

)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
, UNIVERSITY_KEY
,Adjustment
,Payment
,Agreement
, ACTIVE
, seq
,SEMESTER
--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



