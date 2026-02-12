# OPENDATA_T_SIRD_UNIVERSITY_RESEARCH_BONUSES_AND_TEACHER_SALARIES_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_RESEARCH_BONUSES_AND_TEACHER_SALARIES_REPORT_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_2 Adjustment
    varchar_4 Vocational
    varchar_10 Agreement
    varchar_2 Back_pay
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    int SORTING_CODE
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_RESEARCH_BONUSES_AND_TEACHER_SALARIES_REPORT_VIEW]
AS

/*=========表==========================================================
教18.私立學校調整學術研究加給及積欠教師薪資情形-以「校」統計(每年10月)(111.12首次公布)

=========來源===========================================================
select * from sird_part_time_teacher_fired_reasons

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME


--調整學術研究加給情形--
, Adjustment--是否調整
, payment as Vocational--調整情形
, Agreement--經教師協議同意調整
, Back_pay--是否有積欠專任教師薪資情形

, UNIVERSITY_KEY
, 'N' AS ACTIVE
, seq as SORTING_CODE
FROM
(
	SELECT
	YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME

	,CASE WHEN adjustment = 'Y' THEN '是' ELSE '否' END AS Adjustment
	,CASE WHEN payment = 'h' THEN '調高' ELSE '調低' END AS payment
	,CASE WHEN agreement = 'all' THEN '全部同意' 
		  when agreement = 'part' THEN '部分同意' 
		  when agreement = 'denied' THEN '全部不同意' 
	 	  ELSE '-' END AS Agreement
	,CASE WHEN back_pay = 'Y' THEN '是' ELSE '否' END AS Back_pay		 

	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE
	,rpt_seq as seq
	FROM sird_payment_of_academic_research_and_back_pay source
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	source.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	

	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE,source.rpt_seq
	,adjustment,payment,agreement,back_pay

)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
, UNIVERSITY_KEY
, ACTIVE
,adjustment,agreement,back_pay,payment
, seq

--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



