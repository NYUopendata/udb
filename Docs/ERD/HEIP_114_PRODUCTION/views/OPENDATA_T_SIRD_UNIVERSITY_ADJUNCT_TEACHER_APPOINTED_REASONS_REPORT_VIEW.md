# OPENDATA_T_SIRD_UNIVERSITY_ADJUNCT_TEACHER_APPOINTED_REASONS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_ADJUNCT_TEACHER_APPOINTED_REASONS_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 TEACHER_TYPE_ID
    varchar_16 TEACHER_TYPE
    int ADJUNCT_TEACHER
    int RENEW
    int NEW
    int TOTAL
    int NOT_RENEW
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql












CREATE view 
[dbo].[OPENDATA_T_SIRD_UNIVERSITY_ADJUNCT_TEACHER_APPOINTED_REASONS_REPORT_VIEW]
as
/*=========表名=============================================
SirdUniversityAdjunctTeacherAppointedReasons
教14.兼任教師聘任情形-以「校」統計(每年10月)

=========來源===============================================
select * from MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION 

=========欄位數：-==========================================

=========修改記錄：=========================================
2021/11/08 宇傑
建表

兼任教師類別	前一學期兼任教師聘任人數(A)	當學期兼任教師聘任人數
		再聘(B)	新聘(C)	小計
(D=B+C)	不再續聘
(E=A-B)

2021/11/22 宇傑
串表

=========View===============================================*/
SELECT
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
,BUILD_TYPE_NAME
,UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

,HAS_MAIN_JOB as TEACHER_TYPE_ID
,case when HAS_MAIN_JOB  ='Y' then '具本職兼任教師' else '未具本職兼任教師' end as TEACHER_TYPE   
,sum(ADJUNCT_TEACHER) as ADJUNCT_TEACHER 
,sum(RENEW) as RENEW
,sum(NEW) as NEW
,sum(RENEW)+sum(NEW)as TOTAL  
,sum(NOT_RENEW) as NOT_RENEW  



, ACTIVE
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
		,HAS_MAIN_JOB 
		,case when EMPLOYMENT_TYPE ='ex' then count else 0 end as ADJUNCT_TEACHER
		,case when EMPLOYMENT_TYPE ='repeat' then count else 0 end as RENEW
		,case when EMPLOYMENT_TYPE ='new' then count else 0 end as NEW
		,case when EMPLOYMENT_TYPE ='no' then count else 0 end as NOT_RENEW
	
		,ac.ACTIVE	
		, CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY

		--select *
		FROM MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION	 AC	
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.PERIOD_KEY 
		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
		JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UM ON um.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
			
		WHERE  U.UNIVERSITY_TYPE not in ('Air') 
		and AC.PERIOD_KEY in (select RPT_MST_KEY  from SYS_RPT_MST  where YEAR='109' and SEMESTER ='2')

	
	
		
		--GROUP BY
		--YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		
		--,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
		--, um.UNIVERSITY_STATE, um.UNIVERSITY_GROUP_KEY, um.UNIVERSITY_KEY
		--,HAS_MAIN_JOB
				
		--,ac.ACTIVE
		
		
		)top1		
		group by 
		YEAR, UNIVERSITY_ID, UNIVERSITY_NAME
		, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
		,BUILD_TYPE_NAME
		,UNIVERSITY_TYPE_NAME
		, UNIVERSITY_NAME
	    ,HAS_MAIN_JOB
		,ACTIVE
		,UNIVERSITY_KEY


```



