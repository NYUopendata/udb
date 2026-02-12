# STUDENT4_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT4_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_4 DID
    varchar_8 DID1
    varchar_10 DEPARTMENT_ID
    nvarchar_10 GRADE
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    nvarchar_285 Expr1
    varchar_12 STATUS1
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    nvarchar_10 D_7_COUNT
    varchar_800 D_8_COUNT
    varchar_100 D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    int D_12_COUNT
    int D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    int D_16_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql




CREATE VIEW [dbo].[STUDENT4_VIEW]
AS
SELECT TOP (100) PERCENT
  YEAR
  , SEMESTER
  , UNIVERSITY_ID
  , UKIND
  , UTYPE
  , Substring(DEPARTMENT_ID, 1, 2)  AS DID
  , Substring(DEPARTMENT_ID, 1, 4)  AS DID1
  , Substring(DEPARTMENT_ID, 1, 5)  AS DEPARTMENT_ID
  , CONVERT(NVARCHAR(10), GRADE)    AS GRADE
  , DEP_DET_TYPE
  , HEIP_EDU_SYSTEM
  , HEIP_EDU_SYSTEM_NAME
  , dbo.Padleft(NATION, N'0', 3)    AS Expr1
  , STATUS1
  , UNIVERSITY_KIND                 AS D_1_COUNT
  , UNIVERSITY_TYPE                 AS D_2_COUNT
  , UNIVERSITY_NAME                 AS D_3_COUNT
  , DEPARTMENT_NAME                 AS D_5_COUNT
  , DEP_DET_NAME                    AS D_6_COUNT
  , CONVERT(NVARCHAR(10), GRADE)    AS D_7_COUNT
  , STATUS                          AS D_8_COUNT
  , NAME                            AS D_9_COUNT
  , Sum(Isnull(Male_Count2, 0))     AS D_10_COUNT
  , Sum(Isnull(Female_Count2, 0))   AS D_11_COUNT
  , Sum(Isnull(Male_Count2, 0)
        + Isnull(Female_Count2, 0)) AS D_12_COUNT
  , Sum(Isnull(Male_Count1, 0))     AS D_13_COUNT
  , Sum(Isnull(Female_Count1, 0))   AS D_14_COUNT
  , Sum(Isnull(Male_Count1, 0)
        + Isnull(Female_Count1, 0)) AS D_15_COUNT
  , Sum(Isnull(Male_Count1, 0)
        + Isnull(Female_Count1, 0)
        + Isnull(Male_Count2, 0)
        + Isnull(Female_Count2, 0)) AS D_16_COUNT
  , ACTIVE
FROM
  (SELECT
     RM.YEAR
     , RM.SEMESTER
     , S3.STATUS         AS STATUS1
     , SL2.DATA_NAME     AS STATUS
     , U.UNIVERSITY_ID
     , U.UNIVERSITY_KIND AS UKIND
     , U.UNIVERSITY_TYPE AS UTYPE
     , S3.DEPARTMENT_ID
     , SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE
     , S3.COLONY         AS NATION
     , SL.DATA_NAME      AS UNIVERSITY_KIND
     , SL1.DATA_NAME     AS UNIVERSITY_TYPE
     , U.UNIVERSITY_NAME
     , S3.DEPARTMENT_NAME
     , SD.SYSTEM_NAME    AS DEP_DET_NAME
     , HES.HEIP_EDU_SYSTEM
     , HES.HEIP_EDU_SYSTEM_NAME
     , S3.GRADE
     , SN.NAME
     , CASE WHEN S3.GENDER = 'Female'
            AND S3.MATRICULATION = '1'
         THEN Sum(S3.COUNT)
       END               AS Female_Count1
     , CASE WHEN S3.GENDER = 'Male'
            AND S3.MATRICULATION = '1'
         THEN Sum(S3.COUNT)
       END               AS Male_Count1
     , CASE WHEN S3.GENDER = 'Female'
            AND S3.MATRICULATION = '2'
         THEN Sum(S3.COUNT)
       END               AS Female_Count2
     , CASE WHEN S3.GENDER = 'Male'
            AND S3.MATRICULATION = '2'
         THEN Sum(S3.COUNT)
       END               AS Male_Count2
     , S3.ACTIVE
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
             ON dbo.Padleft(S3.COLONY, N'0', 3) = dbo.Padleft(SN.NATION_ID, N'0', 3)
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
             ON S3.STATUS = SL2.DATA_ID
                AND SL2.DATA_TYPE = 'STUDENT_STATUS'
     INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
             ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
   WHERE  ( U.ACTIVE = 'Y' )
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
    , U.UNIVERSITY_NAME
    , S3.DEPARTMENT_NAME
    , SD.SYSTEM_NAME
    , HES.HEIP_EDU_SYSTEM
    , HES.HEIP_EDU_SYSTEM_NAME
    , S3.GRADE
    , SN.NAME
    , S3.GENDER
    , S3.COLONY
    , S3.MATRICULATION
    , S3.STATUS
    , SL2.DATA_NAME
    , RM.YEAR
    , RM.SEMESTER
    , S3.ACTIVE) AS A
GROUP  BY
  DEPARTMENT_ID
  , GRADE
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
  , NATION
  , STATUS
  , STATUS1
  , YEAR
  , SEMESTER
  , ACTIVE
ORDER  BY UNIVERSITY_ID
          , YEAR 








```



