# OPENDATA_S_SIRD_UNIVERSITY_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_UNIVERSITY_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW {
    varchar_12 YEAR
    nvarchar_12 BUILD_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_12 EDU_SYSTEM_ID
    nvarchar_12 EDU_SYSTEM_NAME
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
    varchar_12 UNIVERSITY_ID
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql


Create  VIEW [dbo].[OPENDATA_S_SIRD_UNIVERSITY_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW]
AS
/*=========表名=============================================
學2-5.畢業碩、博士學位論文資料-以「校(含學制班別)」統計
SirdUniversityGraudatedMasterAndDoctorateThesis	
=========來源===============================================
select * from GraudatedMasterAndDoctorateThesisMaster 

=========View===============================================*/

SELECT 
	Processed.YEAR,
	University.UNIVERSITY_KIND 'BUILD_TYPE_ID',
	CB2.DATA_NAME 'BUILD_TYPE_NAME',
	University.UNIVERSITY_TYPE 'UNIVERSITY_TYPE_ID',
	CB1.DATA_NAME 'UNIVERSITY_TYPE_NAME',
	University.UNIVERSITY_NAME 'UNIVERSITY_NAME',
	EduSystem.HEIP_EDU_SYSTEM 'EDU_SYSTEM_ID',
	EduSystem.HEIP_EDU_SYSTEM_NAME 'EDU_SYSTEM_NAME',
	Processed.GRAUDATED_COUNT,
	Processed.STUDY_TOTAL_COUNT,
	Processed.COMPULSORY_COUNT,
	Processed.ELECTIVE_COUNT,
	Processed.NONE_STUDY_COUNT,
	CASE WHEN Processed.GRAUDATED_COUNT = 0 THEN 0 ELSE ROUND((Processed.COMPULSORY_COUNT + Processed.ELECTIVE_COUNT) / Processed.GRAUDATED_COUNT * 100, 2) END 'STUDY_RATE',
	Processed.OPEN_COUNT,
	Processed.DELAY_COUNT,
	Processed.HIDE_COUNT,
	CASE WHEN Processed.GRAUDATED_COUNT = 0 THEN 0 ELSE ROUND((Processed.DELAY_COUNT+Processed.HIDE_COUNT) / Processed.GRAUDATED_COUNT * 100, 2) END 'DELAY_AND_HIDE_RATE',
	Processed.MEET_RANK_COUNT,
	Processed.DOCTOR_COUNT,
	Processed.SPECIAL_COUNT,
	CASE WHEN Processed.MEET_RANK_COUNT + Processed.DOCTOR_COUNT + Processed.SPECIAL_COUNT = 0 THEN 0 ELSE ROUND(Processed.SPECIAL_COUNT / (Processed.MEET_RANK_COUNT + Processed.DOCTOR_COUNT + Processed.SPECIAL_COUNT) * 100, 2) END 'SPECIAL_RATE',
	CASE WHEN UniversityMtl.UNIVERSITY_STATE = 'Current' THEN UniversityMtl.UNIVERSITY_KEY ELSE UniversityMtl.UNIVERSITY_GROUP_KEY END 'UNIVERSITY_KEY',
	UniversityMtl.STAT_UNIVERSITY_ID 'UNIVERSITY_ID',
	Processed.ACTIVE
FROM (
	SELECT
		Master.Year 'YEAR',
		CASE WHEN Master.EduSystemId = '000201' THEN '000181' ELSE Master.EduSystemId END 'EDU_SYSTEM_ID',
		SUM(Deatil.A) 'GRAUDATED_COUNT',
		SUM(Deatil.A1+Deatil.A2 )as STUDY_TOTAL_COUNT,
		SUM(Deatil.A1) 'COMPULSORY_COUNT',
		SUM(Deatil.A2) 'ELECTIVE_COUNT',
		SUM(Deatil.A3) 'NONE_STUDY_COUNT',
		SUM(Deatil.C1) 'OPEN_COUNT',
		SUM(Deatil.C2) 'DELAY_COUNT',
		SUM(Deatil.C3) 'HIDE_COUNT',
		SUM(Deatil.E) 'MEET_RANK_COUNT',
		SUM(Deatil.F) 'DOCTOR_COUNT',
		SUM(Deatil.G) 'SPECIAL_COUNT',
		Master.UniversityKey 'UNIVERSITY_KEY',
		Master.ACTIVE 'ACTIVE'
	FROM GraudatedMasterAndDoctorateThesisMaster Master 
	INNER JOIN (
		SELECT 
			Deatil.GraudatedThesisMasterKey,
			Deatil.A,
			Deatil.A1,
			Deatil.A2,
			Deatil.A3,
			Deatil.B,
			Deatil.C1,
			Deatil.C2,
			Deatil.C3,
			Deatil.D,
			Deatil.E,
			Deatil.F,
			Deatil.G,
			Deatil.H
		FROM (
			SELECT 
				D.GraudatedThesisMasterKey,
				D.DataItem,
				D.Value
			FROM GraudatedMasterAndDoctorateThesisDetail D
		) D PIVOT 
		(
			MAX(D.Value) 
			FOR D.DataItem IN ([A], [A1], [A2], [A3], [B], [C1], [C2], [C3], [D], [E], [F], [G], [H])
		) Deatil
	) Deatil ON Master.GraudatedThesisMasterKey = Deatil.GraudatedThesisMasterKey 
	GROUP BY 
		Master.Year,
		CASE WHEN Master.EduSystemId = '000201' THEN '000181' ELSE Master.EduSystemId END,
		Master.UniversityKey,
		Master.ACTIVE
) Processed
INNER JOIN SYS_B_UNIVERSITY University ON Processed.UNIVERSITY_KEY = University.UNIVERSITY_KEY 
INNER JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UniversityMtl ON University.UNIVERSITY_ID = UniversityMtl.STAT_UNIVERSITY_ID 
INNER JOIN SSYS_COMBOBOX_LIST CB1 ON University.UNIVERSITY_TYPE = CB1.DATA_ID AND CB1.DATA_TYPE = 'UNIVERSITY_TYPE' 
INNER JOIN SSYS_COMBOBOX_LIST CB2 ON University.UNIVERSITY_KIND = CB2.DATA_ID AND CB2.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4 BEduSystem ON Processed.EDU_SYSTEM_ID = BEduSystem.SYSTEM_DET_KEY
INNER JOIN SYS_HEIP_EDU_SYSTEM EduSystem ON BEduSystem.SCHOOL_SYSTEM  = EduSystem.BASIC_EDU_SYSTEM

```



