# SYS_RPT_FOREIGN_STUDENT_STAT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SYS_RPT_FOREIGN_STUDENT_STAT_VIEW {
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
    varchar_12 GRADE_ID
    varchar_12 GRADE_NAME
    varchar_12 ISLAND
    varchar_800 ISLAND_NAME
    nvarchar_285 NATION_ID
    varchar_100 NATION_NAME
    int FOREIGN_MALE
    int FOREIGN_FEMALE
    int FOREIGN_TOTAL
    int ABORAD_MALE
    int ABORAD_FEMALE
    int ABORAD_TOTAL
    int DOMESTIC_MALE
    int DOMESTIC_FEMALE
    int DOMESTIC_TOTAL
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql








CREATE VIEW [dbo].[SYS_RPT_FOREIGN_STUDENT_STAT_VIEW]
AS  
  
  --學15.外國生
  SELECT TOP (100) PERCENT 
    YEAR
    , SEMESTER
    , UKIND
    , UNIVERSITY_KIND
    , UTYPE
    , UNIVERSITY_TYPE
    , UNIVERSITY_ID
    , UNIVERSITY_NAME
    , Substring(DEPARTMENT_ID, 1, 2)               AS DISCIPLINE_ID
    , Substring(DEPARTMENT_ID, 1, 4)               AS CLASS_ID
    , Substring(DEPARTMENT_ID, 1, 5)               AS DEPARTMENT_ID
    , DEPARTMENT_NAME
    , DEP_DET_TYPE AS SYSTEM_ID
    , DEP_DET_NAME                                 AS SYSTEM_NAME
    , SORTING_CODE AS SYSTEM_SORTING_CODE
    , GRADE AS GRADE_ID
    , GRADE                                        AS GRADE_NAME
    , FILTER1 AS ISLAND
    , STATE                                        AS ISLAND_NAME
    , dbo.Padleft(NATION, '0', 3)                  AS NATION_ID
    , NAME                                         AS NATION_NAME
    , Sum(Isnull(F_Male, 0))                       AS FOREIGN_MALE
    , Sum(Isnull(F_Female, 0))                     AS FOREIGN_FEMALE
    , Sum(Isnull(F_Male, 0) + Isnull(F_Female, 0)) AS FOREIGN_TOTAL
    , Sum(Isnull(A_Male, 0))                       AS ABORAD_MALE
    , Sum(Isnull(A_Female, 0))                     AS ABORAD_FEMALE
    , Sum(Isnull(A_Male, 0) + Isnull(A_Female, 0)) AS ABORAD_TOTAL
    , Sum(Isnull(D_Male, 0))                       AS DOMESTIC_MALE
    , Sum(Isnull(D_Female, 0))                     AS DOMESTIC_FEMALE
    , Sum(Isnull(D_Male, 0) + Isnull(D_Female, 0)) AS DOMESTIC_TOTAL
    , ACTIVE

  FROM
    (SELECT
       RM.YEAR
       , RM.SEMESTER
       , U.UNIVERSITY_ID
       , U.UNIVERSITY_KIND            AS UKIND
       , U.UNIVERSITY_TYPE            AS UTYPE
       , S4.DEPARTMENT_ID       
       , dbo.Padleft(S4.AREA, '0', 3) AS NATION
       , SYS_NATION.STATE             AS FILTER1
       , SL.DATA_NAME                 AS UNIVERSITY_KIND
       , SL1.DATA_NAME                AS UNIVERSITY_TYPE
       , U.UNIVERSITY_NAME
       , S4.DEPARTMENT_NAME
       --, SL2.DATA_NAME                AS DEP_DET_NAME
       , HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME
       , S4.GRADE
       , SL3.DATA_NAME                AS STATE
       , SYS_NATION.NAME
       , CASE WHEN S4.ABROAD_KIND = 'Foreign' AND S4.GENDER = 'Male' THEN Sum(S4.COUNT) END AS F_Male
       , CASE WHEN S4.ABROAD_KIND = 'Foreign' AND S4.GENDER = 'Female' THEN Sum(S4.COUNT) END AS F_Female
       , CASE WHEN S4.ABROAD_KIND = 'Aborad' AND S4.GENDER = 'Male' THEN Sum(S4.COUNT) END AS A_Male
       , CASE WHEN S4.ABROAD_KIND = 'Aborad' AND S4.GENDER = 'Female' THEN Sum(S4.COUNT) END AS A_Female
       , CASE WHEN S4.ABROAD_KIND = 'Domestic' AND S4.GENDER = 'Male' THEN Sum(S4.COUNT) END AS D_Male
       , CASE WHEN S4.ABROAD_KIND = 'Domestic' AND S4.GENDER = 'Female' THEN Sum(S4.COUNT) END AS D_Female
       , S4.ACTIVE
       , HES.SORTING_CODE       
     FROM
       SYS_RPT_STUDENT4 S4
       INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S4.RPT_MST_KEY
       JOIN SYS_B_UNIVERSITY U ON S4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       JOIN SSYS_COMBOBOX_LIST SL ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
       JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
       --JOIN SSYS_COMBOBOX_LIST SL2 ON S4. LEVEL = SL2.DATA_ID AND SL2.DATA_TYPE = 'STATIC_LEVEL'
       JOIN
       (
		SELECT *
		FROM
		(
			SELECT
			SYSTEM_DET_KEY,SCHOOL_SYSTEM,LV,SYSTEM_NAME
			, ROW_NUMBER() OVER(PARTITION BY LV ORDER BY SCHOOL_SYSTEM) AS SEQ
			FROM SYS_SYSTEM_DET --where system_type = 'day' 
		)A
		WHERE A.SEQ=1 
       )SD ON S4.LEVEL = SD.LV
       JOIN  SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
       JOIN SYS_NATION ON dbo.Padleft(S4.AREA, '0', 3) = dbo.Padleft(SYS_NATION.NATION_ID, '0', 3)
       JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_NATION.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
     WHERE  S4.GRADE NOT IN ( 'G' ) AND U.ACTIVE = 'Y'
     GROUP  BY
      RM.YEAR, RM.SEMESTER       , U.UNIVERSITY_ID       , U.UNIVERSITY_KIND       , U.UNIVERSITY_TYPE
       , S4.DEPARTMENT_ID        , dbo.Padleft(S4.AREA, '0', 3)       , SYS_NATION.STATE       , SL.DATA_NAME
       , SL1.DATA_NAME       , U.UNIVERSITY_NAME       , S4.DEPARTMENT_NAME  , HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
       , S4.GRADE , SL3.DATA_NAME , SYS_NATION.NAME,ABROAD_KIND,GENDER, S4.ACTIVE, HES.SORTING_CODE) A
  GROUP  BY
    YEAR, SEMESTER , UNIVERSITY_ID , UKIND, UTYPE, DEPARTMENT_ID
    , GRADE, DEP_DET_TYPE , FILTER1 , NATION, UNIVERSITY_KIND
    , UNIVERSITY_TYPE, UNIVERSITY_NAME, DEPARTMENT_NAME, DEP_DET_NAME
    , GRADE, STATE, NAME, ACTIVE, SORTING_CODE
  ORDER  BY UNIVERSITY_ID, YEAR,DEPARTMENT_ID, SORTING_CODE,GRADE,NATION








```



