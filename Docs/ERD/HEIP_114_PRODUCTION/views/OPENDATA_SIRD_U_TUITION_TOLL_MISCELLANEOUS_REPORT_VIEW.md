# OPENDATA_SIRD_U_TUITION_TOLL_MISCELLANEOUS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_SIRD_U_TUITION_TOLL_MISCELLANEOUS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_4 BUILD_TYPE_NAME
    varchar_8 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 ISCED_ID
    varchar_100 ISCED_NAME
    varchar_12 x1
    varchar_12 x2
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql


















CREATE   VIEW [dbo].[OPENDATA_SIRD_U_TUITION_TOLL_MISCELLANEOUS_REPORT_VIEW]
AS
/*=========表名=============================================
	/*大專校院校別專任教師數(初步統計數)*/

=========來源===============================================
select * from STAT_TEACHER_STATISTICS 

=========欄位數：-==========================================

=========修改記錄：=========================================
2018/11/22 宇傑
修改SBRD_UNIVERSITY_MTL來源取本地端sqlview OPENDATA_B_SBRD_UNIVERSITY_MTL
OPENDATA_B_SBRD_UNIVERSITY_MTL=>[IP].dbo.SBRD_UNIVERSITY_MTL 
=========View===============================================*/

	SELECT   
	tea.YEAR
	,tea.SEMESTER
	,tea.BUILD_TYPE_ID
	,tea.UNIVERSITY_TYPE_ID
	,tea.BUILD_TYPE_NAME
	,tea.UNIVERSITY_TYPE_NAME
	,tea.UNIVERSITY_ID
	,tea.UNIVERSITY_NAME
	,tea.ISCED_ID
	,tea.ISCED_NAME
	,'學費收費基準' as x1 --學費收費基準
	,'雜費收費基準' as x2 --雜費收費基準
	,tea.ACTIVE,tea.UNIVERSITY_KEY
	

	FROM (
					SELECT     
					PERIOD.YEAR, PERIOD.SEMESTER
					, UNIVERSITY.UNIVERSITY_KIND AS BUILD_TYPE_ID				
					, CASE WHEN UNIVERSITY.UNIVERSITY_TYPE = 'Rel' then 'Reg' else UNIVERSITY.UNIVERSITY_TYPE end AS UNIVERSITY_TYPE_ID
					,CASE WHEN UNIVERSITY.UNIVERSITY_KIND='Public' THEN '公立' ELSE '私立' END AS BUILD_TYPE_NAME			
					,CASE WHEN UNIVERSITY.UNIVERSITY_TYPE IN ('Reg','Rel') THEN '一般大學' ELSE '技專校院' END AS UNIVERSITY_TYPE_NAME
					, UNIVERSITY.UNIVERSITY_ID
					, UNIVERSITY.UNIVERSITY_NAME
					, AC.DEPARTMENT_ID AS ISCED_ID
					, AC.DEPARTMENT_NAME AS ISCED_NAME
					  --,CASE WHEN CONTRACT_RANK = '教授' AND GENDER = 'Male' THEN COUNT ELSE 0 END AS STATE1_1_COUONT, 
					  --CASE WHEN CONTRACT_RANK = '教授' AND GENDER = 'Female' THEN COUNT ELSE 0 END AS STATE1_2_COUONT, 
					  --CASE WHEN CONTRACT_RANK = '副教授' AND GENDER = 'Male' THEN COUNT ELSE 0 END AS STATE2_1_COUONT, 
					  --CASE WHEN CONTRACT_RANK = '副教授' AND GENDER = 'Female' THEN COUNT ELSE 0 END AS STATE2_2_COUONT, 
					  --CASE WHEN CONTRACT_RANK = '助理教授' AND GENDER = 'Male' THEN COUNT ELSE 0 END AS STATE3_1_COUONT, 
					  --CASE WHEN CONTRACT_RANK = '助理教授' AND GENDER = 'Female' THEN COUNT ELSE 0 END AS STATE3_2_COUONT, 
					  --CASE WHEN CONTRACT_RANK = '講師' AND GENDER = 'Male' THEN COUNT ELSE 0 END AS STATE4_1_COUONT, 
					  --CASE WHEN CONTRACT_RANK = '講師' AND GENDER = 'Female' THEN COUNT ELSE 0 END AS STATE4_2_COUONT, 
					  --CASE WHEN CONTRACT_RANK in ('教官','護理教師','護理臨床指導教師','運動教練','助教') AND GENDER = 'Male' THEN COUNT ELSE 0 END AS STATE5_1_COUONT, 
					  --CASE WHEN CONTRACT_RANK in ('教官','護理教師','護理臨床指導教師','運動教練','助教') AND GENDER = 'Female' THEN COUNT ELSE 0 END AS STATE5_2_COUONT
					  
					
					  ,AC.ACTIVE
					  ,CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
						   FROM          dbo.STAT_TEACHER_STATISTICS AS AC 
						   ,(SELECT DISTINCT RPT_MST_KEY,YEAR,SEMESTER FROM SYS_RPT_MST) AS PERIOD
						   ,(SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME 
								FROM SYS_B_UNIVERSITY 
								WHERE UNIVERSITY_TYPE!='Air'
								)AS UNIVERSITY
						   ,(SELECT STAT_UNIVERSITY_ID,UNIVERSITY_KEY,UNIVERSITY_GROUP_KEY,UNIVERSITY_STATE FROM OPENDATA_B_SBRD_UNIVERSITY_MTL)UNIVERSITY_MTL
						   WHERE(AC.REGULAR = 'Full') AND UNIVERSITY.UNIVERSITY_KEY=AC.UNIVERSITY_KEY  
AND PERIOD.RPT_MST_KEY=AC.RPT_MST_KEY 
AND UNIVERSITY_MTL.STAT_UNIVERSITY_ID=UNIVERSITY.UNIVERSITY_ID

	) AS tea

--------------------------------------------------
	GROUP BY tea.YEAR, tea.SEMESTER
	, tea.BUILD_TYPE_ID, tea.UNIVERSITY_TYPE_ID
	, tea.BUILD_TYPE_NAME, tea.UNIVERSITY_TYPE_NAME
	, tea.UNIVERSITY_ID
	, tea.UNIVERSITY_NAME
	, ISCED_ID, ISCED_NAME
	,tea.ACTIVE,tea.UNIVERSITY_KEY
	--,stu.student_count


	






```



