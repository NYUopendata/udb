# SYS_RPT_ABORIGINAL_STUDENT_STAT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SYS_RPT_ABORIGINAL_STUDENT_STAT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UKIND
    varchar_800 UNIVERSITY_KIND
    nvarchar_12 UTYPE
    varchar_800 UNIVERSITY_TYPE
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_4 DISCIPLINE_ID
    varchar_8 CLASS_ID
    varchar_10 DEPARTMENT_ID
    varchar_200 DEPARTMENT_NAME
    nvarchar_12 SYSTEM_ID
    nvarchar_12 SYSTEM_NAME
    int SYSTEM_SORTING_CODE
    nvarchar_10 GRADE
    int GRADE_NAME
    varchar_12 RACE_ID
    varchar_800 RACE_NAME
    int MALE_COUNT
    int FEMALE_COUNT
    int TOTAL_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql







CREATE VIEW [dbo].[SYS_RPT_ABORIGINAL_STUDENT_STAT_VIEW]
AS
--原住民
SELECT TOP (100) PERCENT YEAR,
                         SEMESTER,
                         
                         UKIND,
                         A.UNIVERSITY_KIND,
                         UTYPE,
                         A.UNIVERSITY_TYPE,
                         UNIVERSITY_ID,
                         A.UNIVERSITY_NAME,
                         Substring(DEPARTMENT_ID, 1, 2)                          AS DISCIPLINE_ID,
                         Substring(DEPARTMENT_ID, 1, 4)                          AS CLASS_ID,
                         Substring(DEPARTMENT_ID, 1, 5)                          AS DEPARTMENT_ID,
                         A.DEPARTMENT_NAME ,
                         DEP_DET_TYPE AS SYSTEM_ID,
                         DEP_DET_NAME AS SYSTEM_NAME,
                         SORTING_CODE AS SYSTEM_SORTING_CODE,
                         CONVERT(NVARCHAR(10), GRADE)                            AS GRADE,
                         A.GRADE                                                 AS GRADE_NAME,                         
                         Race AS RACE_ID,
                         A.NATICE_RACE                                           AS RACE_NAME,
                         Sum(Isnull(A.Male_Count, 0))    AS MALE_COUNT,
                         Sum(Isnull(A.Female_Count, 0))   AS FEMALE_COUNT,
                         Sum(Isnull(A.Male_Count, 0)+ Isnull(A.Female_Count, 0)) AS TOTAL_COUNT
                         ,ACTIVE
                         
FROM   (SELECT RM.YEAR,
               RM.SEMESTER,
               U.UNIVERSITY_ID,
               U.UNIVERSITY_KIND AS UKIND,
               U.UNIVERSITY_TYPE AS UTYPE,
               S2.DEPARTMENT_ID,               
               s2.NATICE_RACE    AS Race,               
               SL.DATA_NAME AS UNIVERSITY_KIND,
               SL1.DATA_NAME AS UNIVERSITY_TYPE,
               U.UNIVERSITY_NAME,
               S2.DEPARTMENT_NAME
               , HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME
               ,S2.GRADE
               ,C1.DATA_NAME AS NATICE_RACE
               ,CASE WHEN S2.GENDER = 'Female' THEN Sum(S2.COUNT) END AS Female_Count
               ,CASE WHEN S2.GENDER = 'Male' THEN Sum(S2.COUNT) END AS Male_Count
               ,S2.ACTIVE
               ,HES.SORTING_CODE
        FROM   SYS_RPT_STUDENT2 S2
               INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S2.RPT_MST_KEY
               JOIN SYS_B_UNIVERSITY U ON S2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
               JOIN SSYS_COMBOBOX_LIST C1 ON S2.NATICE_RACE = C1.DATA_ID AND C1.DATA_TYPE = 'NATICE_RACE'
               JOIN SSYS_COMBOBOX_LIST SL ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
               JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
               --JOIN SSYS_COMBOBOX_LIST SL2 ON S2. LEVEL = SL2.DATA_ID AND SL2.DATA_TYPE = 'STATIC_LEVEL'
               --JOIN SSYS_COMBOBOX_LIST SL3 ON S2.DNS = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATIC_DNS'
               JOIN
			   (
				SELECT *
				FROM
				(
					SELECT
					SYSTEM_DET_KEY,SCHOOL_SYSTEM,LV,DNS,SYSTEM_NAME
					, ROW_NUMBER() OVER(PARTITION BY LV,DNS ORDER BY SCHOOL_SYSTEM) AS SEQ
					FROM SYS_SYSTEM_DET
				)A
				WHERE A.SEQ=1 
			   )SD ON S2.LEVEL = SD.LV AND S2.DNS = SD.DNS
			   JOIN  SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
        WHERE U.ACTIVE = 'Y' AND C1.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y'
        GROUP BY 
        RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
        S2.DEPARTMENT_ID, s2.NATICE_RACE, S2.GENDER, SL.DATA_NAME, SL1.DATA_NAME,
        U.UNIVERSITY_NAME, S2.DEPARTMENT_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
        ,S2.GRADE,C1.DATA_NAME,S2.ACTIVE,HES.SORTING_CODE
        ) A
GROUP  BY YEAR, SEMESTER, UNIVERSITY_ID,UKIND,UTYPE, DEPARTMENT_ID, DEP_DET_TYPE, GRADE, Race,
            A.UNIVERSITY_KIND, A.UNIVERSITY_TYPE, A.UNIVERSITY_NAME, A.DEPARTMENT_NAME, DEP_DET_NAME,                         
                         A.GRADE, A.NATICE_RACE, ACTIVE,SORTING_CODE
ORDER  BY YEAR,UNIVERSITY_ID,DEPARTMENT_ID,SORTING_CODE,GRADE,Race 









```



