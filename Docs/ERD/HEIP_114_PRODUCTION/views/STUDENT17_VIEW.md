# STUDENT17_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT17_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_4 DID
    varchar_8 DID1
    varchar_10 DEPARTMENT_ID
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    varchar_12 STUDYTYPE
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_100 D_4_COUNT
    varchar_40 D_5_COUNT
    varchar_800 D_6_COUNT
    varchar_200 D_7_COUNT
    varchar_1 D_8_COUNT
    int D_9_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql






CREATE VIEW [dbo].[STUDENT17_VIEW]
AS
SELECT TOP (100) PERCENT RM.YEAR,
                         RM.SEMESTER,
                         U.UNIVERSITY_ID,
                         U.UNIVERSITY_KIND                                AS UKIND,                         
                         CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
                         Substring(S13.ISCED_ID, 1, 2)               AS DID,
                         Substring(S13.ISCED_ID, 1, 4)               AS DID1,
                         Substring(S13.ISCED_ID, 1, 5)               AS DEPARTMENT_ID,
                         SD.SCHOOL_SYSTEM                                 AS DEP_DET_TYPE,
                         HES.HEIP_EDU_SYSTEM,
                         HES.HEIP_EDU_SYSTEM_NAME,
                         S13.STUDY_SITUATION                              AS STUDYTYPE,
                         SL2.DATA_NAME                                    AS D_1_COUNT,
                         --SL3.DATA_NAME                                    AS D_2_COUNT,
                         CASE SL3.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL3.DATA_NAME END AS D_2_COUNT,
                         U.UNIVERSITY_NAME                                AS D_3_COUNT,
                         S13.DEPARTMENT_NAME                              AS D_4_COUNT,
                         SD.SYSTEM_NAME                                   AS D_5_COUNT,
                         SL1.DATA_NAME                                    AS D_6_COUNT,
                         S13.EXAM_NAME                                    AS D_7_COUNT,
                         S13.IS_CEFB1                                     AS D_8_COUNT,
                         Sum(Isnull(S13.COUNT, 0)) AS D_9_COUNT,
                         S13.ACTIVE
FROM   dbo.SYS_RPT_STUDENT13 AS S13
       INNER JOIN dbo.SYS_RPT_MST AS RM
               ON RM.RPT_MST_KEY = S13.RPT_MST_KEY
       INNER JOIN dbo.SYS_B_UNIVERSITY AS U
               ON S13.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
               ON S13.STUDY_SITUATION = SL1.DATA_ID
                  AND SL1.DATA_TYPE = 'STUDY_SITUATION'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
               ON Upper(U.UNIVERSITY_KIND) = SL2.DATA_ID
                  AND SL2.DATA_TYPE = 'BUILD_TYPE'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3
               ON U.UNIVERSITY_TYPE = SL3.DATA_ID
                  AND SL3.DATA_TYPE = 'UNIVERSITY_TYPE'
       INNER JOIN dbo.SYS_SYSTEM_DET AS SD
               ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
       INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
               ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE  ( S13.EXAM_TYPE = 'English' )
       AND ( U.ACTIVE = 'Y' )
       AND ( SL1.ACTIVE = 'Y' )
       AND ( SL2.ACTIVE = 'Y' )
       AND ( SL3.ACTIVE = 'Y' )
       AND ( SD.ACTIVE = 'Y' )
       AND ( U.UNIVERSITY_TYPE NOT IN ( 'Air' ) )
GROUP  BY S13.ISCED_ID,
          SD.SCHOOL_SYSTEM,
          U.UNIVERSITY_ID,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          SL2.DATA_NAME,
          SL3.DATA_NAME,
          U.UNIVERSITY_NAME,
          S13.DEPARTMENT_NAME,
          SD.SYSTEM_NAME,
          HES.HEIP_EDU_SYSTEM,
          HES.HEIP_EDU_SYSTEM_NAME,
          SL1.DATA_NAME,
          S13.EXAM_TYPE,
          S13.IS_CEFB1,
          S13.STUDY_SITUATION,
          S13.EXAM_NAME,
          RM.YEAR,
          RM.SEMESTER,
          S13.ACTIVE
ORDER  BY U.UNIVERSITY_ID 








```



