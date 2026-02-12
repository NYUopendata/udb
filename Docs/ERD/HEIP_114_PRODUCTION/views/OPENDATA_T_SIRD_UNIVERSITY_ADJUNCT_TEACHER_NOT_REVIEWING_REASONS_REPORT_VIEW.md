# OPENDATA_T_SIRD_UNIVERSITY_ADJUNCT_TEACHER_NOT_REVIEWING_REASONS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_ADJUNCT_TEACHER_NOT_REVIEWING_REASONS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 TEACHER_TYPE_ID
    varchar_16 TEACHER_TYPE
    int SINGLE_SEMESTER
    int NO_CLASS
    int CLASS_NOT_MATCH
    int REGULAR_TEACHER_TEACH
    int ADJUNCT_TEACHER_TEACH
    int TRANSFER_REGULAR_TEACHER
    int TRANSFER_OTHER_POST
    int UNWILLING
    int POOR_SATISFACTION
    int NOT_ENOUGH
    int TRANSFER_OTHER_UNIT
    int NOT_AGREE_TEACH
    int NOT_ARRANGE_TIME
    int HEALTH
    int CAREER_PLANNING
    int NOT_RENEW
    int DEATH
    int OTHER
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql











CREATE view 
[dbo].[OPENDATA_T_SIRD_UNIVERSITY_ADJUNCT_TEACHER_NOT_REVIEWING_REASONS_REPORT_VIEW]
as
/*=========表名=============================================
SirdUniversityAdjunctTeacherNotRenewingReasons
教15.兼任教師不予續聘理由-以「校」統計(每年3月、10月)

=========來源===============================================
select * from MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION 

=========欄位數：-==========================================

=========修改記錄：=========================================
2021/11/08 宇傑
建表
2021/11/23 宇傑
串表

=========View===============================================*/

SELECT
YEAR,SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
,BUILD_TYPE_NAME
,UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

,HAS_MAIN_JOB as TEACHER_TYPE_ID
,case when HAS_MAIN_JOB  ='Y' then '具本職兼任教師' else '未具本職兼任教師' end as TEACHER_TYPE   
,sum(SINGLE_SEMESTER ) as SINGLE_SEMESTER 
,sum(NO_CLASS) as NO_CLASS
,sum(CLASS_NOT_MATCH) as CLASS_NOT_MATCH
,sum(REGULAR_TEACHER_TEACH) as REGULAR_TEACHER_TEACH
,sum(ADJUNCT_TEACHER_TEACH) as ADJUNCT_TEACHER_TEACH
,sum(TRANSFER_REGULAR_TEACHER) as TRANSFER_REGULAR_TEACHER
,sum(TRANSFER_OTHER_POST) as TRANSFER_OTHER_POST
,sum(UNWILLING) as UNWILLING
,sum(POOR_SATISFACTION) as POOR_SATISFACTION
,sum(NOT_ENOUGH) as NOT_ENOUGH
,sum(TRANSFER_OTHER_UNIT) as TRANSFER_OTHER_UNIT
,sum(NOT_AGREE_TEACH) as NOT_AGREE_TEACH
,sum(NOT_ARRANGE_TIME) as NOT_ARRANGE_TIME
,sum(HEALTH) as HEALTH
,sum(CAREER_PLANNING) as CAREER_PLANNING
,sum(NOT_RENEW) as NOT_RENEW
,sum(DEATH  ) as DEATH  
,sum(OTHER  ) as OTHER  



, ACTIVE
,UNIVERSITY_KEY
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
		,HAS_MAIN_JOB
		,case when REASON ='SINGLE_SEMESTER' then count  else 0 end  as SINGLE_SEMESTER
		,case when REASON ='NO_CLASS' then count  else 0 end  as NO_CLASS
		,case when REASON ='CLASS_NOT_MATCH' then count  else 0 end  as CLASS_NOT_MATCH
		,case when REASON ='REGULAR_TEACHER_TEACH' then count  else 0 end  as REGULAR_TEACHER_TEACH
		,case when REASON ='ADJUNCT_TEACHER_TEACH' then count  else 0 end  as ADJUNCT_TEACHER_TEACH
		,case when REASON ='TRANSFER_REGULAR_TEACHER' then count  else 0 end  as TRANSFER_REGULAR_TEACHER
		,case when REASON ='TRANSFER_OTHER_POST' then count  else 0 end  as TRANSFER_OTHER_POST
		,case when REASON ='UNWILLING' then count  else 0 end  as UNWILLING
		,case when REASON ='POOR_SATISFACTION' then count  else 0 end  as POOR_SATISFACTION
		,case when REASON ='NOT_ENOUGH' then count  else 0 end  as NOT_ENOUGH
		,case when REASON ='TRANSFER_OTHER_UNIT' then count  else 0 end  as TRANSFER_OTHER_UNIT
		,case when REASON ='NOT_AGREE_TEACH' then count  else 0 end  as NOT_AGREE_TEACH
		,case when REASON ='NOT_ARRANGE_TIME' then count  else 0 end  as NOT_ARRANGE_TIME
		,case when REASON ='HEALTH' then count  else 0 end  as HEALTH
		,case when REASON ='CAREER_PLANNING' then count  else 0 end  as CAREER_PLANNING
	    ,case when REASON ='NOT_RENEW' then count  else 0 end  as NOT_RENEW
		,case when REASON ='DEATH' then count  else 0 end  as DEATH
		,case when REASON ='OTHER' then count  else 0 end  as OTHER
		,case when REASON ='NONE' then count  else 0 end  as NONE
	
		,ac.ACTIVE	
		, CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY

		--select *
		FROM MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION AC	
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.PERIOD_KEY 
		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'	
		JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UM ON um.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	
		WHERE  U.UNIVERSITY_TYPE not in ('Air')  
--		and AC.PERIOD_KEY in (select RPT_MST_KEY  from SYS_RPT_MST  where YEAR='109' and SEMESTER in('1','2'))

	
	
		
		--GROUP BY
		--YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		--,SEMESTER
		--,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
		--, um.UNIVERSITY_STATE, um.UNIVERSITY_GROUP_KEY, um.UNIVERSITY_KEY
		--,HAS_MAIN_JOB
	
				
		--,ac.ACTIVE
		
		
		)top1		
		group by 
		YEAR, UNIVERSITY_ID, UNIVERSITY_NAME
		, SEMESTER, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
		,BUILD_TYPE_NAME
		,UNIVERSITY_TYPE_NAME
		, UNIVERSITY_NAME
		,HAS_MAIN_JOB
		,ACTIVE
		,UNIVERSITY_KEY


```



