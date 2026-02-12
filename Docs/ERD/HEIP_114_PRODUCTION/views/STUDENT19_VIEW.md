# STUDENT19_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT19_VIEW {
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
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql




/*WHERE     (NOT (D_7_COUNT = '0')) OR
                      (NOT (D_8_COUNT = '0')) OR
                      (NOT (D_9_COUNT = '0'))*/
CREATE VIEW [dbo].[STUDENT19_VIEW]
AS
SELECT YEAR,
       SEMESTER,
       UNIVERSITY_ID,
       UKIND,
       UTYPE,
       DID,
       DID1,
       DEPARTMENT_ID,
       DEP_DET_TYPE,
       HEIP_EDU_SYSTEM,
       HEIP_EDU_SYSTEM_NAME,
       STUDYTYPE,
       D_1_COUNT,
       D_2_COUNT,
       D_3_COUNT,
       D_4_COUNT,
       D_5_COUNT,
       D_6_COUNT,
       D_7_COUNT,
       D_8_COUNT,
       D_9_COUNT,
       ACTIVE
FROM   (SELECT TOP (100) PERCENT YEAR,
                                 SEMESTER,
                                 UNIVERSITY_ID,
                                 UKIND,
                                 UTYPE,
                                 Substring(DEPARTMENT_ID, 1, 2)                            AS DID,
                                 Substring(DEPARTMENT_ID, 1, 4)                            AS DID1,
                                 Substring(DEPARTMENT_ID, 1, 5)                            AS DEPARTMENT_ID,
                                 DEP_DET_TYPE,
                                 HEIP_EDU_SYSTEM,
                                 HEIP_EDU_SYSTEM_NAME,
                                 STUDYTYPE,
                                 UNIVERSITY_KIND                                           AS D_1_COUNT,
                                 UNIVERSITY_TYPE                                           AS D_2_COUNT,
                                 UNIVERSITY_NAME                                           AS D_3_COUNT,
                                 DEPARTMENT_NAME                                           AS D_4_COUNT,
                                 DEP_DET_NAME                                              AS D_5_COUNT,
                                 STUDY_SITUATION                                           AS D_6_COUNT,
                                 Sum(Isnull(Taiwan_TOTAL_COUNT, 0)) AS D_7_COUNT,
                                 Sum(Isnull(China_TOTAL_COUNT, 0))  AS D_8_COUNT,
                                 Sum(Isnull(Other_TOTAL_COUNT, 0))  AS D_9_COUNT,
                                 ACTIVE
        FROM   (SELECT RM.YEAR,
                       RM.SEMESTER,
                       U.UNIVERSITY_ID,
                       U.UNIVERSITY_KIND   AS UKIND,
                       U.UNIVERSITY_TYPE   AS UTYPE,
                       S13.ISCED_ID AS DEPARTMENT_ID,
                       SD.SCHOOL_SYSTEM    AS DEP_DET_TYPE,
                       S13.STUDY_SITUATION AS STUDYTYPE,
                       SL2.DATA_NAME       AS UNIVERSITY_KIND,
                       SL3.DATA_NAME       AS UNIVERSITY_TYPE,
                       U.UNIVERSITY_NAME,
                       S13.DEPARTMENT_NAME,
                       SD.SYSTEM_NAME      AS DEP_DET_NAME,
                       HES.HEIP_EDU_SYSTEM,
                       HES.HEIP_EDU_SYSTEM_NAME,
                       SL1.DATA_NAME       AS STUDY_SITUATION,
                       CASE
                         WHEN S13.EXAM_TYPE = 'Taiwan' THEN Sum(S13.COUNT)
                       END                 AS Taiwan_TOTAL_COUNT,
                       CASE
                         WHEN S13.EXAM_TYPE = 'China' THEN Sum(S13.COUNT)
                       END                 AS China_TOTAL_COUNT,
                       CASE
                         WHEN S13.EXAM_TYPE = 'Other' THEN Sum(S13.COUNT)
                       END                 AS Other_TOTAL_COUNT,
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
                WHERE  ( U.ACTIVE = 'Y' )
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
                          S13.STUDY_SITUATION,
                          RM.YEAR,
                          RM.SEMESTER,
                          S13.ACTIVE) AS A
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
                  ACTIVE,
                  HEIP_EDU_SYSTEM_NAME,
                  STUDY_SITUATION,
                  STUDYTYPE,
                  YEAR,
                  SEMESTER
        ORDER  BY UNIVERSITY_ID) AS X 






```



