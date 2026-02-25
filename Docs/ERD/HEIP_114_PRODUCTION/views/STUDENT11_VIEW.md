# STUDENT11_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT11_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_30 FILTER1
    varchar_4 DID
    varchar_8 DID1
    varchar_12 DEPARTMENT_ID
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_800 D_4_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql




CREATE VIEW [dbo].[STUDENT11_VIEW]
AS
SELECT TOP (100) PERCENT
  YEAR
  , SEMESTER
  , UNIVERSITY_ID
  , UKIND
  , UTYPE
  , FILTER1
  , DID
  , DID1
  , DEPARTMENT_ID
  , DEP_DET_TYPE
  , HEIP_EDU_SYSTEM
  , HEIP_EDU_SYSTEM_NAME
  , D_1_COUNT
  , D_2_COUNT
  , D_3_COUNT
  , D_4_COUNT
  , D_5_COUNT
  , D_6_COUNT
  , D_7_COUNT
  , D_8_COUNT
  , D_9_COUNT
  , D_10_COUNT
  , ACTIVE
FROM
  (SELECT
     YEAR
     , SEMESTER
     , UNIVERSITY_ID
     , UKIND
     , UTYPE
     , ''                                                  AS FILTER1
     , Substring(DEPARTMENT_ID, 1, 2)                      AS DID
     , Substring(DEPARTMENT_ID, 1, 4)                      AS DID1
     , DEPARTMENT_ID
     , DEP_DET_TYPE
     , HEIP_EDU_SYSTEM
     , HEIP_EDU_SYSTEM_NAME
     , UNIVERSITY_KIND                                     AS D_1_COUNT
     , UNIVERSITY_TYPE                                     AS D_2_COUNT
     , UNIVERSITY_NAME                                     AS D_3_COUNT
     , '本期未蒐集'                                             AS D_4_COUNT
     , DEPARTMENT_NAME                                     AS D_5_COUNT
     , DEP_DET_NAME                                        AS D_6_COUNT
     , Sum(Isnull(INTER_COUNT, 0))  AS D_7_COUNT
     , Sum(Isnull(MINOR_COUNT, 0))  AS D_8_COUNT
     , Sum(Isnull(DOUBLE_COUNT, 0)) AS D_9_COUNT
     , Sum(Isnull(COURES_COUNT, 0)) AS D_10_COUNT
     , ACTIVE
   FROM
     (SELECT
        RM.YEAR
        , RM.SEMESTER
        , U.UNIVERSITY_ID
        , U.UNIVERSITY_KIND AS UKIND
        , U.UNIVERSITY_TYPE AS UTYPE
        , SL.DATA_NAME      AS UNIVERSITY_KIND
        , S7.DEPARTMENT_ID
        , SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE
        , SL1.DATA_NAME     AS UNIVERSITY_TYPE
        , U.UNIVERSITY_NAME
        , S7.DEPARTMENT_NAME
        , SD.SYSTEM_NAME    AS DEP_DET_NAME
        , HES.HEIP_EDU_SYSTEM
        , HES.HEIP_EDU_SYSTEM_NAME
        , CASE WHEN S7.STUDEY_KIND = 'INTERSCHOLASTIC'
            THEN Sum(S7.COUNT)
          END               AS INTER_COUNT
        , CASE WHEN S7.STUDEY_KIND = 'MINOR'
            THEN Sum(S7.COUNT)
          END               AS MINOR_COUNT
        , CASE WHEN S7.STUDEY_KIND = 'DOUBLE_MAJOR'
            THEN Sum(S7.COUNT)
          END               AS DOUBLE_COUNT
        , CASE WHEN S7.STUDEY_KIND = 'COURES'
            THEN Sum(S7.COUNT)
          END               AS COURES_COUNT
        , S7.ACTIVE
      FROM
        dbo.SYS_RPT_STUDENT7 AS S7
        INNER JOIN dbo.SYS_RPT_MST AS RM
                ON RM.RPT_MST_KEY = S7.RPT_MST_KEY
        INNER JOIN dbo.SYS_B_UNIVERSITY AS U
                ON S7.UNIVERSITY_KEY = U.UNIVERSITY_KEY
        INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
                ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID
                   AND SL.DATA_TYPE = 'BUILD_TYPE'
        INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
                ON U.UNIVERSITY_TYPE = SL1.DATA_ID
                   AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
        INNER JOIN dbo.SYS_SYSTEM_DET AS SD
                ON S7.DEP_DET_ID = SD.SYSTEM_DET_KEY
        INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
                ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
      WHERE  ( U.ACTIVE = 'Y' )
             AND ( SL.ACTIVE = 'Y' )
             AND ( SL1.ACTIVE = 'Y' )
             AND ( SD.ACTIVE = 'Y' )
             AND ( U.UNIVERSITY_TYPE NOT IN ( 'Mil', 'Air' )AND RM.YEAR!=101 )
      GROUP  BY
       S7.DEPARTMENT_ID
       , SD.SCHOOL_SYSTEM
       , HES.HEIP_EDU_SYSTEM
       , HES.HEIP_EDU_SYSTEM_NAME
       , U.UNIVERSITY_ID
       , U.UNIVERSITY_KIND
       , U.UNIVERSITY_TYPE
       , SL.DATA_NAME
       , SL1.DATA_NAME
       , U.UNIVERSITY_NAME
       , S7.DEPARTMENT_NAME
       , SD.SYSTEM_NAME
       , S7.STUDEY_KIND
       , RM.YEAR
       , RM.SEMESTER
       , S7.ACTIVE) AS A
   GROUP  BY
     DEPARTMENT_ID
     , DEP_DET_TYPE
     , UNIVERSITY_ID
     , UKIND
     , UTYPE
     , UNIVERSITY_KIND
     , UNIVERSITY_TYPE
     , UNIVERSITY_NAME
     , DEPARTMENT_NAME
     , DEP_DET_NAME
     , HEIP_EDU_SYSTEM
     , HEIP_EDU_SYSTEM_NAME
     , YEAR
     , SEMESTER
     , ACTIVE
   UNION
   SELECT
     YEAR
     , SEMESTER
     , UNIVERSITY_ID
     , UKIND
     , UTYPE
     , GENDER                                              AS FILTER1
     , Substring(DEPARTMENT_ID, 1, 2)                      AS DID
     , Substring(DEPARTMENT_ID, 1, 4)                      AS DID1
     , Substring(DEPARTMENT_ID, 1, 5)                      AS DEPARTMENT_ID
     --, DEPARTMENT_ID
     , DEP_DET_TYPE
     , HEIP_EDU_SYSTEM
     , HEIP_EDU_SYSTEM_NAME
     , UNIVERSITY_KIND                                     AS D_1_COUNT
     , UNIVERSITY_TYPE                                     AS D_2_COUNT
     , UNIVERSITY_NAME                                     AS D_3_COUNT
     , DATA_NAME                                           AS D_4_COUNT
     , DEPARTMENT_NAME                                     AS D_5_COUNT
     , DEP_DET_NAME                                        AS D_6_COUNT
     , CONVERT(NVARCHAR(10), Sum(Isnull(INTER_COUNT, 0)))  AS D_7_COUNT
     , CONVERT(NVARCHAR(10), Sum(Isnull(MINOR_COUNT, 0)))  AS D_8_COUNT
     , CONVERT(NVARCHAR(10), Sum(Isnull(DOUBLE_COUNT, 0))) AS D_9_COUNT
     , CONVERT(NVARCHAR(10), Sum(Isnull(COURES_COUNT, 0))) AS D_10_COUNT
     , ACTIVE
   FROM
     (SELECT
        RM.YEAR
        , RM.SEMESTER
        , U.UNIVERSITY_ID
        , U.UNIVERSITY_KIND AS UKIND
        , U.UNIVERSITY_TYPE AS UTYPE
        , SL.DATA_NAME      AS UNIVERSITY_KIND
        , S7.ISCED_ID AS DEPARTMENT_ID
        , SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE
        , SL1.DATA_NAME     AS UNIVERSITY_TYPE
        , U.UNIVERSITY_NAME
        , S7.GENDER
        , SL2.DATA_NAME
        , S7.DEPARTMENT_NAME
        , SD.SYSTEM_NAME    AS DEP_DET_NAME
        , HES.HEIP_EDU_SYSTEM
        , HES.HEIP_EDU_SYSTEM_NAME
        , CASE WHEN S7.STUDEY_KIND = 'INTERSCHOLASTIC'
            THEN Sum(S7.COUNT)
          END               AS INTER_COUNT
        , CASE WHEN S7.STUDEY_KIND = 'MINOR'
            THEN Sum(S7.COUNT)
          END               AS MINOR_COUNT
        , CASE WHEN S7.STUDEY_KIND = 'DOUBLE_MAJOR'
            THEN Sum(S7.COUNT)
          END               AS DOUBLE_COUNT
        , CASE WHEN S7.STUDEY_KIND = 'COURES'
            THEN Sum(S7.COUNT)
          END               AS COURES_COUNT
        , S7.ACTIVE
      FROM
        dbo.SYS_RPT_STUDENT7_1 AS S7
        INNER JOIN dbo.SYS_RPT_MST AS RM
                ON RM.RPT_MST_KEY = S7.RPT_MST_KEY
        INNER JOIN dbo.SYS_B_UNIVERSITY AS U
                ON S7.UNIVERSITY_KEY = U.UNIVERSITY_KEY
        INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
                ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID
                   AND SL.DATA_TYPE = 'BUILD_TYPE'
        INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
                ON U.UNIVERSITY_TYPE = SL1.DATA_ID
                   AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
        INNER JOIN dbo.SYS_SYSTEM_DET AS SD
                ON S7.DEP_DET_ID = SD.SYSTEM_DET_KEY
        INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
                ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
        INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
                ON S7.GENDER = SL2.DATA_ID
                   AND SL2.DATA_TYPE = 'GENDER'
      WHERE  ( U.ACTIVE = 'Y' )
             AND ( SL.ACTIVE = 'Y' )
             AND ( SL1.ACTIVE = 'Y' )
             AND ( SD.ACTIVE = 'Y' )
             AND ( U.UNIVERSITY_TYPE NOT IN ( 'Mil', 'Air' ) )
      GROUP  BY
       S7.ISCED_ID
       , SD.SCHOOL_SYSTEM
       , HES.HEIP_EDU_SYSTEM
       , HES.HEIP_EDU_SYSTEM_NAME
       , U.UNIVERSITY_ID
       , U.UNIVERSITY_KIND
       , U.UNIVERSITY_TYPE
       , SL.DATA_NAME
       , SL1.DATA_NAME
       , U.UNIVERSITY_NAME
       , S7.DEPARTMENT_NAME
       , SD.SYSTEM_NAME
       , S7.STUDEY_KIND
       , RM.YEAR
       , RM.SEMESTER
       , S7.ACTIVE
       , SL2.DATA_NAME
       , S7.GENDER) AS A_1
   GROUP  BY
     DEPARTMENT_ID
     , DEP_DET_TYPE
     , UNIVERSITY_ID
     , UKIND
     , UTYPE
     , UNIVERSITY_KIND
     , UNIVERSITY_TYPE
     , UNIVERSITY_NAME
     , DEPARTMENT_NAME
     , DEP_DET_NAME
     , HEIP_EDU_SYSTEM
     , HEIP_EDU_SYSTEM_NAME
     , YEAR
     , SEMESTER
     , GENDER
     , DATA_NAME
     , ACTIVE) AS U_1
ORDER  BY YEAR
          , SEMESTER
          , UNIVERSITY_ID
          , DID1
          , FILTER1 DESC 






```



