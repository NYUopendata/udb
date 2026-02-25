# _SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    _SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW {
    int Year
    nvarchar_12 University_ID
    varchar_800 University_Kind
    varchar_800 University_Type
    nvarchar_80 University_Name
    varchar_12 Department_ID
    varchar_100 Department_Name
    nvarchar_12 System_Name
    varchar_800 Gender
    varchar_80 Gender_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 HEIP_SYSTEM_ID
    int Factor1
    int Factor2
    int Factor3
    int Factor4
    int Factor5
    int Factor6
    int Factor7
    varchar_30 Factor8
    int Factor_count
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql


Create  VIEW [dbo].[_SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW]
AS


/*=========表========================================================
--學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計(每年10月)

=========來源=======================================================
--select * from SIRD_DELAY_GRADUATION_STATISTICS

drop table  OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE
select * into OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE from _SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW

drop table  OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE
select * into OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE from _SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW

=========欄位數：16==================================================
---學年度	設立別	學校類別	學校名稱	系所名稱	學制班別(日間)	性別	
--申請延長修業年限因素之學生人數
--小計	因畢業學分未修滿因素	因未通過畢業門檻(條件)因素	因修讀雙主修因素	因修讀輔系因素	
--因修讀跨校學位因素	因出國學習因素	因修讀教育學程(學分學程)因素	其他因素

=========修改記錄：==================================================
2018/11/22 宇傑
修改SBRD_UNIVERSITY_MTL來源取本地端sqlview OPENDATA_B_SBRD_UNIVERSITY_MTL
OPENDATA_B_SBRD_UNIVERSITY_MTL=>[IP].dbo.SBRD_UNIVERSITY_MTL 

2018/12/10宇傑
 增加舊期資料顯示...

2019/01/15 石嘉揚
新增因病因素:9
新增因個人因素:10
併入其他計算
=========View=======================================================*/
select
--自動流水號
--convert (int,ROW_NUMBER() OVER(ORDER BY a.Year,a.UNIVERSITY_ID) )AS Code,		
	YEAR as Year
	--,SEMESTER as Semester
	, UNIVERSITY_ID as University_ID
	--, UKIND
	--, UTYPE
	--, SUBSTRING(DID, 1, 4) AS CLASS_ID	
	--, HEIP_EDU_SYSTEM AS DEP_DET_TYPE, FILTER1,FILTER2	
	,D_1_COUNT as [University_Kind]
	, D_2_COUNT as [University_Type]
	, D_3_COUNT	as [University_Name]
	--,D_4_COUNT	
	--,DID AS Department_ID	
	,ISCED_ID as Department_ID
	,D_5_COUNT	as [Department_Name]
	,D_6_COUNT	as [System_Name]
	,D_7_COUNT	as Gender 
	,Gender_ID
	,a.UNIVERSITY_TYPE as UNIVERSITY_TYPE_ID
	,a.UNIVERSITY_KIND as BUILD_TYPE_ID
	,a.HEIP_SYSTEM_ID
	--,D_8_COUNT	
	--,DELAY_TIME AS DELAY_TIME	
	,sum(ISNULL(factor_graduation_credits,0)) as Factor1	
	,sum(ISNULL(factor_no_graduation,0)) as Factor2	
	,sum(ISNULL(factor_double_major,0)) as Factor3	
	,sum(ISNULL(factor_minor,0)) as Factor4	
	,sum(ISNULL(facotr_inter_school,0)) as Factor5	
	,sum(ISNULL(factor_abroad,0)) as Factor6	
	,sum(ISNULL(factor_other,0))+sum(ISNULL(factor_sick,0))+SUM(ISNULL(factor_person,0)) as Factor7	
    ,case when YEAR<107 then '...' else CONVERT(varchar, sum(ISNULL(factor_education,0))) end as Factor8	
	,sum(ISNULL(factor_graduation_credits,0))+sum(ISNULL(factor_no_graduation,0))+sum(ISNULL(factor_double_major,0))+sum(ISNULL(factor_minor,0))
	+sum(ISNULL(facotr_inter_school,0))+sum(ISNULL(factor_abroad,0))+sum(ISNULL(factor_other,0))+sum(ISNULL(factor_education,0))
	+sum(ISNULL(factor_sick,0))+SUM(ISNULL(factor_person,0))
	 as Factor_count	
	,A.ACTIVE	
	,SORTING_CODE
	, CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	
	from	
	(	
		SELECT
		RM.YEAR
		--,RM.SEMESTER
		, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE
		--, U.UNIVERSITY_TYPE AS UTYPE
		,ISCED_ID
		--,DEPARTMENT_ID AS DID
		,HEIP_EDU_SYSTEM,GENDER AS FILTER1, STATUS AS FILTER2
		,SL.DATA_NAME AS D_1_COUNT
		, SL1.DATA_NAME AS D_2_COUNT
		
		, UNIVERSITY_NAME AS D_3_COUNT
		,COLLEGE_NAME AS D_4_COUNT
		,DEPARTMENT_NAME AS D_5_COUNT		
		,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
		,HEIP_EDU_SYSTEM as HEIP_SYSTEM_ID
		--,UKIND as BUILD_TYPE_ID
		--,u.UNIVERSITY_TYPE as UNIVERSITY_TYPE
		,u.UNIVERSITY_KIND as UNIVERSITY_KIND
		,SL2.DATA_ID as Gender_ID
		,SL2.DATA_NAME AS D_7_COUNT		
		,CASE WHEN STATUS = 'Y' THEN '原住民族學生' ELSE '非原住民族學生' END AS D_8_COUNT
		--,DELAY_TIME
		,case when FACTOR = '1' then sum(count) end as factor_graduation_credits
		,case when FACTOR = '2' then sum(count) end as factor_no_graduation
		,case when FACTOR = '3' then sum(count) end as factor_double_major
		,case when FACTOR = '4' then sum(count) end as factor_minor
		,case when FACTOR = '5' then sum(count) end as facotr_inter_school
		,case when FACTOR = '6' then sum(count) end as factor_abroad
		,case when FACTOR = '7' then sum(count) end as factor_other		
		,case when FACTOR = '8' then sum(count) end as factor_education
		,case when FACTOR = '9' then sum(count) end as factor_sick
		,case when FACTOR = '10' then sum(count) end as factor_person
		,S21.ACTIVE
		,HES.SORTING_CODE
		--select *  		
		FROM  SIRD_DELAY_GRADUATION_STATISTICS S21
		INNER JOIN  dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S21.RPT_MST_KEY
		INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON S21.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
		INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL2 ON S21.GENDER = SL2.DATA_ID AND SL2.DATA_TYPE = 'GENDER'
		INNER JOIN  dbo.OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4 AS SD ON S21.SYSTEM_ID = SD.SYSTEM_DET_KEY
		INNER JOIN  dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		where HEIP_EDU_SYSTEM not in ('4T','2T')
		group by 
		S21.ACTIVE, FACTOR,RM.YEAR
		--,RM.SEMESTER,DELAY_TIME
		, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, SL2.DATA_NAME, UNIVERSITY_NAME,HEIP_EDU_SYSTEM,HEIP_EDU_SYSTEM_NAME,GENDER,STATUS
		,HES.SORTING_CODE,DEPARTMENT_NAME,COLLEGE_NAME
		--,DEPARTMENT_ID
		,ISCED_ID
		,SL2.DATA_ID
	)a	
	
JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UM ON A.UNIVERSITY_ID=UM.STAT_UNIVERSITY_ID

--where UNIVERSITY_CHT_NAME='臺北基督學院'
	--where semester = 1	
	GROUP BY	
	YEAR
	--,SEMESTER
	, UNIVERSITY_ID, UKIND
	--, UTYPE	
	--,DID
	,ISCED_ID
	--,HEIP_EDU_SYSTEM,FILTER1,FILTER2,D_8_COUNT,DELAY_TIME
	,D_1_COUNT, D_2_COUNT, D_3_COUNT	
	--,D_4_COUNT
	,D_5_COUNT,D_6_COUNT,D_7_COUNT
	,A.ACTIVE,SORTING_CODE,UNIVERSITY_STATE,UNIVERSITY_GROUP_KEY	,UNIVERSITY_KEY
	,a.UNIVERSITY_TYPE,a.UNIVERSITY_KIND
	,a.HEIP_SYSTEM_ID
	,a.Gender_ID
--ORDER BY		
--YEAR,SEMESTER,UNIVERSITY_ID,SORTING_CODE--,DID,FILTER1 DESC, FILTER2 DESC		


```



