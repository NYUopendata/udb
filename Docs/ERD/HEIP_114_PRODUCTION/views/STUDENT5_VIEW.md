# STUDENT5_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT5_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_4 DID
    varchar_8 DID1
    varchar_12 DEPARTMENT_ID
    nvarchar_10 GRADE
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    varchar_40 HKNATION
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    nvarchar_10 D_7_COUNT
    varchar_100 D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    int D_12_COUNT
    int D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    }
```


## CREATE VIEW


```sql



CREATE VIEW [dbo].[STUDENT5_VIEW]
AS
SELECT TOP (100) PERCENT
  YEAR
  , SEMESTER
  , UNIVERSITY_ID
  , UKIND
  , UTYPE
  , Substring(DEPARTMENT_ID, 1, 2)    AS DID
  , Substring(DEPARTMENT_ID, 1, 4)    AS DID1
  , DEPARTMENT_ID
  , CONVERT(NVARCHAR(10), GRADE)      AS GRADE
  , DEP_DET_TYPE
  , HEIP_EDU_SYSTEM
  , HEIP_EDU_SYSTEM_NAME
  , HKNATION
  , UNIVERSITY_KIND                   AS D_1_COUNT
  , UNIVERSITY_TYPE                   AS D_2_COUNT
  , UNIVERSITY_NAME                   AS D_3_COUNT
  , DEPARTMENT_NAME                   AS D_5_COUNT
  , DEP_DET_NAME                      AS D_6_COUNT
  , GRADE                             AS D_7_COUNT
  , NAME                              AS D_8_COUNT
  , Sum(Isnull(M2_Male_Count, 0))     AS D_9_COUNT
  , Sum(Isnull(M2_Female_Count, 0))   AS D_10_COUNT
  , Sum(Isnull(M2_Male_Count, 0)
        + Isnull(M2_Female_Count, 0)) AS D_11_COUNT
  , Sum(Isnull(M1_Male_Count, 0))     AS D_12_COUNT
  , Sum(Isnull(M1_Female_Count, 0))   AS D_13_COUNT
  , Sum(Isnull(M1_Male_Count, 0)
        + Isnull(M1_Female_Count, 0)) AS D_14_COUNT
  , Sum(Isnull(M2_Male_Count, 0)
        + Isnull(M2_Female_Count, 0)
        + Isnull(M1_Male_Count, 0)
        + Isnull(M1_Female_Count, 0)) AS D_15_COUNT
FROM
  (SELECT
     RM.YEAR
     , RM.SEMESTER
     , U.UNIVERSITY_ID
     , U.UNIVERSITY_KIND               AS UKIND
     , U.UNIVERSITY_TYPE               AS UTYPE
     , S3.COLONY                       AS HKNATION
     , SL.DATA_NAME                    AS UNIVERSITY_KIND
     , S3.DEPARTMENT_ID
     , SD.SCHOOL_SYSTEM                AS DEP_DET_TYPE
     , SL1.DATA_NAME                   AS UNIVERSITY_TYPE
     , U.UNIVERSITY_NAME
     , S3.DEPARTMENT_NAME
     , SD.SYSTEM_NAME                  AS DEP_DET_NAME
     , HES.HEIP_EDU_SYSTEM
     , HES.HEIP_EDU_SYSTEM_NAME
     , CONVERT(NVARCHAR(10), S3.GRADE) AS GRADE
     , SN.NAME
     , CASE WHEN S3.GENDER = 'Male'
            AND S3.MATRICULATION = '2'
         THEN Sum(S3.COUNT)
       END                             AS M2_Male_Count
     , CASE WHEN S3.GENDER = 'Female'
            AND S3.MATRICULATION = '2'
         THEN Sum(S3.COUNT)
       END                             AS M2_Female_Count
     , CASE WHEN S3.GENDER = 'Male'
            AND S3.MATRICULATION = '1'
         THEN Sum(S3.COUNT)
       END                             AS M1_Male_Count
     , CASE WHEN S3.GENDER = 'Female'
            AND S3.MATRICULATION = '1'
         THEN Sum(S3.COUNT)
       END                             AS M1_Female_Count
   FROM
     dbo.SYS_RPT_STUDENT3 AS S3
     INNER JOIN dbo.SYS_RPT_MST AS RM
             ON RM.RPT_MST_KEY = S3.RPT_MST_KEY
     INNER JOIN dbo.SYS_B_UNIVERSITY AS U
             ON S3.UNIVERSITY_KEY = U.UNIVERSITY_KEY
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
             ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID
                AND SL.DATA_TYPE = 'BUILD_TYPE'
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
             ON U.UNIVERSITY_TYPE = SL1.DATA_ID
                AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
     INNER JOIN dbo.SYS_SYSTEM_DET AS SD
             ON S3.DEP_DET_ID = SD.SYSTEM_DET_KEY
     INNER JOIN dbo.SYS_NATION AS SN
             ON S3.COLONY = SN.NATION_ID
     INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM HES
             ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
   WHERE  ( S3.STATUS = 'HK' )
          AND ( S3.ACTIVE = 'Y' )
          AND ( U.ACTIVE = 'Y' )
          AND ( SL.ACTIVE = 'Y' )
          AND ( SL1.ACTIVE = 'Y' )
          AND ( SD.ACTIVE = 'Y' )
          AND ( SN.ACTIVE = 'Y' )
   GROUP  BY
    S3.DEPARTMENT_ID
    , SD.SCHOOL_SYSTEM
    , U.UNIVERSITY_ID
    , U.UNIVERSITY_KIND
    , U.UNIVERSITY_TYPE
    , SL.DATA_NAME
    , SL1.DATA_NAME
    , S3.MATRICULATION
    , U.UNIVERSITY_NAME
    , S3.DEPARTMENT_NAME
    , SD.SYSTEM_NAME
    , HES.HEIP_EDU_SYSTEM
    , HES.HEIP_EDU_SYSTEM_NAME
    , S3.GRADE
    , SN.NAME
    , S3.GENDER
    , S3.COLONY
    , RM.YEAR
    , RM.SEMESTER) AS A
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
  , GRADE
  , NAME
  , HKNATION
  , YEAR
  , SEMESTER
ORDER  BY UNIVERSITY_ID 





```



