# OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW {
    varchar_12 YEAR
    nvarchar_12 BUILD_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 UNIVERSITY_TYPE_NAME
    varchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_50 COLLEGE_NAME
    nvarchar_12 DEPARTMENT_ID
    nvarchar_100 DEPARTMENT_NAME
    nvarchar_12 EDU_SYSTEM_ID
    nvarchar_12 EDU_SYSTEM_NAME
    nvarchar_50 GROUPING
    decimal_38_3 GRAUDATED_COUNT
    decimal_38_3 STUDY_TOTAL_COUNT
    decimal_38_3 COMPULSORY_COUNT
    decimal_38_3 ELECTIVE_COUNT
    decimal_38_3 NONE_STUDY_COUNT
    decimal_38_6 STUDY_RATE
    decimal_38_3 OPEN_COUNT
    decimal_38_3 DELAY_COUNT
    decimal_38_3 HIDE_COUNT
    decimal_38_6 DELAY_AND_HIDE_RATE
    decimal_38_3 MEET_RANK_COUNT
    decimal_38_3 DOCTOR_COUNT
    decimal_38_3 SPECIAL_COUNT
    decimal_38_6 SPECIAL_RATE
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql


Create VIEW [dbo].[OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW]
AS
/*=========表名=============================================
/學2-4.畢業碩、博士學位論文資料-以「系(所)」統計(每年10月)
SirdGraudatedMasterAndDoctorateThesis	
=========來源===============================================
select * from GraudatedMasterAndDoctorateThesisMaster 

=========View===============================================*/
SELECT 
	D.Year 'YEAR',
    University.UNIVERSITY_KIND 'BUILD_TYPE_ID',
    CB2.DATA_NAME 'BUILD_TYPE_NAME',
    University.UNIVERSITY_TYPE 'UNIVERSITY_TYPE_ID',
    CB1.DATA_NAME 'UNIVERSITY_TYPE_NAME',
	UniversityMtl.STAT_UNIVERSITY_ID 'UNIVERSITY_ID',
    University.UNIVERSITY_NAME 'UNIVERSITY_NAME',
    D.CollegeName 'COLLEGE_NAME',
    D.DepartmentId 'DEPARTMENT_ID',
    D.DepartmentName 'DEPARTMENT_NAME',
	EduSystem.HEIP_EDU_SYSTEM 'EDU_SYSTEM_ID',
	EduSystem.HEIP_EDU_SYSTEM_NAME 'EDU_SYSTEM_NAME',
    D.Grouping 'GROUPING',
    D.GRAUDATED_COUNT,
	D.STUDY_TOTAL_COUNT,
    D.COMPULSORY_COUNT,
    D.ELECTIVE_COUNT,
    D.NONE_STUDY_COUNT,
    CASE WHEN D.GRAUDATED_COUNT > 0 THEN ROUND(((D.COMPULSORY_COUNT + D.ELECTIVE_COUNT) / D.GRAUDATED_COUNT * 100), 2) ELSE 0 END 'STUDY_RATE',
    D.OPEN_COUNT,
    D.DELAY_COUNT,
    D.HIDE_COUNT,
    CASE WHEN D.GRAUDATED_COUNT > 0 THEN ROUND(((D.DELAY_COUNT + D.HIDE_COUNT) / D.GRAUDATED_COUNT) * 100, 2) ELSE 0 END 'DELAY_AND_HIDE_RATE',
    D.MEET_RANK_COUNT,
    D.DOCTOR_COUNT,
    D.SPECIAL_COUNT,
    CASE WHEN D.SPECIAL_COUNT > 0 THEN ROUND((D.SPECIAL_COUNT / (D.MEET_RANK_COUNT + D.DOCTOR_COUNT + D.SPECIAL_COUNT)) * 100, 2) ELSE 0 END 'SPECIAL_RATE',
    CASE WHEN UniversityMtl.UNIVERSITY_STATE = 'Current' THEN UniversityMtl.UNIVERSITY_KEY ELSE UniversityMtl.UNIVERSITY_GROUP_KEY END 'UNIVERSITY_KEY',
    D.ACTIVE 'ACTIVE'
FROM (
	SELECT 
		M.Year 'YEAR',
		M.UniversityKey,
		M.CollegeName,
		M.DepartmentId,
		M.DepartmentName,
		CASE WHEN M.EduSystemId = '000201' THEN '000181' ELSE M.EduSystemId END 'EduSystemId',
		M.Grouping,
		SUM(D.A) 'GRAUDATED_COUNT',
		SUM(D.A1+A2) as STUDY_TOTAL_COUNT,
		SUM(D.A1) 'COMPULSORY_COUNT',
		SUM(D.A2) 'ELECTIVE_COUNT',
		SUM(D.A3) 'NONE_STUDY_COUNT',
		SUM(D.C1) 'OPEN_COUNT',
		SUM(D.C2) 'DELAY_COUNT',
		SUM(D.C3) 'HIDE_COUNT',
		SUM(D.E) 'MEET_RANK_COUNT',
		SUM(D.F) 'DOCTOR_COUNT',
		SUM(D.G) 'SPECIAL_COUNT',
		M.ACTIVE
	FROM GraudatedMasterAndDoctorateThesisMaster M 
	INNER JOIN 
	( 
		SELECT 
			D.GraudatedThesisMasterKey,
			D.A,
			D.A1,
			D.A2,
			D.A3,
			D.B,
			D.C1,
			D.C2,
			D.C3,
			D.D,
			D.E,
			D.F,
			D.G,
			D.H
		FROM 
			( 
			SELECT 
				D.GraudatedThesisMasterKey,
				D.DataItem,
				D.Value
			FROM GraudatedMasterAndDoctorateThesisDetail D
			) D 
			PIVOT (
				MAX(D .Value) 
				FOR D.DataItem IN ([A], [A1], [A2], [A3], [B], [C1], [C2], [C3], [D], [E], [F], [G], [H])
			) D
	) D ON M.GraudatedThesisMasterKey = D.GraudatedThesisMasterKey 
	GROUP BY 
		M.Year,
		M.UniversityKey,
		M.CollegeName,
		M.DepartmentId,
		M.DepartmentName,
		CASE WHEN M.EduSystemId = '000201' THEN '000181' ELSE M.EduSystemId END,
		M.Grouping,
		M.ACTIVE
) D
INNER JOIN SYS_B_UNIVERSITY University ON D.UniversityKey = University.UNIVERSITY_KEY 
INNER JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UniversityMtl ON University.UNIVERSITY_ID = UniversityMtl.STAT_UNIVERSITY_ID 
INNER JOIN SSYS_COMBOBOX_LIST CB1 ON University.UNIVERSITY_TYPE = CB1.DATA_ID AND CB1.DATA_TYPE = 'UNIVERSITY_TYPE' 
INNER JOIN SSYS_COMBOBOX_LIST CB2 ON University.UNIVERSITY_KIND = CB2.DATA_ID AND CB2.DATA_TYPE = 'BUILD_TYPE'
INNER JOIN OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4 BEduSystem ON D.EduSystemId = BEduSystem.SYSTEM_DET_KEY
INNER JOIN SYS_HEIP_EDU_SYSTEM EduSystem ON BEduSystem.SCHOOL_SYSTEM  = EduSystem.BASIC_EDU_SYSTEM

```



