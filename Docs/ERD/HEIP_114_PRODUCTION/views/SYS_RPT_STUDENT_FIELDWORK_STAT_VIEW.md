# SYS_RPT_STUDENT_FIELDWORK_STAT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SYS_RPT_STUDENT_FIELDWORK_STAT_VIEW {
    int YEAR
    nvarchar_12 UKIND
    varchar_800 UNIVERSITY_KIND
    nvarchar_12 UTYPE
    varchar_800 UNIVERSITY_TYPE
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_4 DISCIPLINE_ID
    varchar_8 CLASS_ID
    varchar_10 DEPARTMENT_ID
    varchar_100 DEPARTMENT_NAME
    varchar_12 SYSTEM_ID
    varchar_40 SYSTEM_NAME
    int SYSTEM_SORTING_CODE
    varchar_12 FIELDWORK_TYPE_ID
    varchar_12 PROOF_DATA_ID
    varchar_800 FIELDWORK_TYPE_NAME
    varchar_800 PROOF_DATA_NAME
    int FULL_COUNT
    int PRAT_COUNT
    decimal_38_2 TOTAL_HOUR
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql







CREATE VIEW [dbo].[SYS_RPT_STUDENT_FIELDWORK_STAT_VIEW]
AS
SELECT TOP (100) PERCENT YEAR,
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
                         TAREA1 AS FIELDWORK_TYPE_ID,
                         PROOFDATA AS PROOF_DATA_ID,
                         TRAINING_AREA                                     AS FIELDWORK_TYPE_NAME,
                         PROOF                                             AS PROOF_DATA_NAME,
                         Sum(Isnull(Full_COUNT, 0)) AS FULL_COUNT,
                         Sum(Isnull(Part_COUNT, 0)) AS PRAT_COUNT,
                         Sum(Isnull(HOURS, 0))      AS TOTAL_HOUR,
                         ACTIVE
FROM   (SELECT RM.YEAR,
               RM.SEMESTER,
               S8.TRAINING_AREA                       AS TAREA1,
               S8.PROOF_DATA                          AS PROOFDATA,
               U.UNIVERSITY_ID,
               U.UNIVERSITY_KIND                      AS UKIND,               
               CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
               S8.ISCED_ID AS DEPARTMENT_ID,
               SD.SCHOOL_SYSTEM                       AS DEP_DET_TYPE,
               HES.HEIP_EDU_SYSTEM,
               HES.HEIP_EDU_SYSTEM_NAME,
               HES.SORTING_CODE,
               SL2.DATA_NAME                          AS UNIVERSITY_KIND,               
               CASE SL3.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL3.DATA_NAME END AS UNIVERSITY_TYPE,
               U.UNIVERSITY_NAME,
               S8.DEPARTMENT_NAME,
               SD.SYSTEM_NAME                         AS DEP_DET_NAME,
               SL.DATA_NAME                           AS TRAINING_AREA,
               SL4.DATA_NAME                          AS PROOF,
               Sum(S8.FULL_COUNT)                     AS Full_COUNT,
               Sum(S8.PART_COUNT)                     AS Part_COUNT,
               Sum(CONVERT(DECIMAL(13, 2), S8.HOURS)) AS HOURS,
               S8.ACTIVE
        FROM   dbo.SYS_RPT_STUDENT8 AS S8
               INNER JOIN dbo.SYS_RPT_MST AS RM
                       ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
               INNER JOIN dbo.SYS_B_UNIVERSITY AS U
                       ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
               INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
                       ON S8.TRAINING_AREA = SL.DATA_ID
                          AND SL.DATA_TYPE = 'TRAINING_AREA'
               INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
                       ON Upper(U.UNIVERSITY_KIND) = SL2.DATA_ID
                          AND SL2.DATA_TYPE = 'BUILD_TYPE'
               INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3
                       ON U.UNIVERSITY_TYPE = SL3.DATA_ID
                          AND SL3.DATA_TYPE = 'UNIVERSITY_TYPE'
               INNER JOIN dbo.SYS_SYSTEM_DET AS SD
                       ON S8.DEP_DET_ID = SD.SYSTEM_DET_KEY
               INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL4
                       ON S8.PROOF_DATA = SL4.DATA_ID
                          AND SL4.DATA_TYPE = 'PROOF_DATA'
               INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
                       ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
        WHERE  ( U.ACTIVE = 'Y' )
               AND ( SL.ACTIVE = 'Y' )
               AND ( SL2.ACTIVE = 'Y' )
               AND ( SL3.ACTIVE = 'Y' )
               AND ( SD.ACTIVE = 'Y' )
        GROUP  BY S8.ISCED_ID,
                  SD.SCHOOL_SYSTEM,
                  U.UNIVERSITY_ID,
                  U.UNIVERSITY_KIND,
                  U.UNIVERSITY_TYPE,
                  SL2.DATA_NAME,
                  SL3.DATA_NAME,
                  U.UNIVERSITY_NAME,
                  S8.DEPARTMENT_NAME,
                  SD.SYSTEM_NAME,
                  HES.HEIP_EDU_SYSTEM,
                  HES.HEIP_EDU_SYSTEM_NAME,
                  HES.SORTING_CODE,
                  SL.DATA_NAME,
                  SL4.DATA_NAME,
                  S8.PROOF_DATA,
                  S8.TRAINING_AREA,
                  RM.YEAR,
                  RM.SEMESTER,
                  S8.ACTIVE) AS A
GROUP  BY DEPARTMENT_ID,
          DEP_DET_TYPE,
          UNIVERSITY_ID,
          UKIND,
          UTYPE,
          UNIVERSITY_KIND,
          UNIVERSITY_TYPE,
          UNIVERSITY_NAME,
          DEPARTMENT_NAME,
          DEP_DET_NAME,
          HEIP_EDU_SYSTEM,
          HEIP_EDU_SYSTEM_NAME,
          SORTING_CODE,
          TRAINING_AREA,
          PROOFDATA,
          PROOF,
          TAREA1,
          YEAR,
          SEMESTER,
          ACTIVE
ORDER  BY UNIVERSITY_ID 









```



