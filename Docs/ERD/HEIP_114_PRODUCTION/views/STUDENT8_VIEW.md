# STUDENT8_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT8_VIEW {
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
    nvarchar_285 NATION
    varchar_12 DEGREE1
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_20 D_4_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    varchar_100 D_7_COUNT
    nvarchar_150 D_8_COUNT
    nvarchar_150 D_9_COUNT
    varchar_800 D_10_COUNT
    int D_11_COUNT
    int D_12_COUNT
    int D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    int D_16_COUNT
    int D_17_COUNT
    int D_18_COUNT
    int D_19_COUNT
    int D_20_COUNT
    int D_21_COUNT
    int D_22_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql





CREATE VIEW [dbo].[STUDENT8_VIEW]
AS
SELECT TOP (100) PERCENT
  YEAR
  , SEMESTER
  , UNIVERSITY_ID
  , UKIND
  , UTYPE
  , Substring(DEPARTMENT_ID, 1, 2)                                   AS DID
  , Substring(DEPARTMENT_ID, 1, 4)                                   AS DID1
  , Substring(DEPARTMENT_ID, 1, 5)                                   AS DEPARTMENT_ID
  , DEP_DET_TYPE
  , HEIP_EDU_SYSTEM
  , HEIP_EDU_SYSTEM_NAME
  , dbo.Padleft(NATION, N'0', 3)                                     AS NATION
  , DEGREE1
  , UNIVERSITY_KIND                                                  AS D_1_COUNT
  , UNIVERSITY_TYPE                                                  AS D_2_COUNT
  , UNIVERSITY_NAME                                                  AS D_3_COUNT
  , COLLEGE_NAME                                                     AS D_4_COUNT
  , DEPARTMENT_NAME                                                  AS D_5_COUNT
  , DEP_DET_NAME                                                     AS D_6_COUNT
  , AREA                                                             AS D_7_COUNT
  , COOPERATION_NAME                                                 AS D_8_COUNT
  , COOPERATION_E_NAME                                               AS D_9_COUNT
  , DEGREE                                                           AS D_10_COUNT
  , Sum(Isnull(NATIVE_Male_COUNT, 0))         AS D_11_COUNT
  , Sum(Isnull(NATIVE_Female_COUNT, 0))       AS D_12_COUNT
  , Sum(Isnull(NATIVE_Male_COUNT, 0)
                              + Isnull(NATIVE_Female_COUNT, 0))     AS D_13_COUNT
  , Sum(Isnull(OPPOSITE_Male_COUNT, 0))       AS D_14_COUNT
  , Sum(Isnull(OPPOSITE_Female_COUNT, 0))     AS D_15_COUNT
  , Sum(Isnull(OPPOSITE_Male_COUNT, 0)
                              + Isnull(OPPOSITE_Female_COUNT, 0))   AS D_16_COUNT
  , Sum(Isnull(T_NATIVE_Male_COUNT, 0))       AS D_17_COUNT
  , Sum(Isnull(T_NATIVE_Female_COUNT, 0)) as D_18_COUNT
  , Sum(Isnull(T_NATIVE_Male_COUNT, 0)
                              + Isnull(T_NATIVE_Female_COUNT, 0))   AS D_19_COUNT
  , Sum(Isnull(T_OPPOSITE_Male_COUNT, 0))     AS D_20_COUNT
  , Sum(Isnull(T_OPPOSITE_Female_COUNT, 0))   AS D_21_COUNT
  , Sum(Isnull(T_OPPOSITE_Male_COUNT, 0)
                              + Isnull(T_OPPOSITE_Female_COUNT, 0)) AS D_22_COUNT
  , ACTIVE
FROM
  (SELECT
     RM.YEAR
     , RM.SEMESTER
     , S5.AREA           AS NATION
     , S5.DEGREE         AS DEGREE1
     , U.UNIVERSITY_ID
     , U.UNIVERSITY_KIND AS UKIND     
     , CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
     , S5.ISCED_ID AS DEPARTMENT_ID
     , SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE
     , SL.DATA_NAME      AS UNIVERSITY_KIND     
     , CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
     , U.UNIVERSITY_NAME
     , CASE WHEN S5.COLLEGE_NAME = ''
         THEN '該期未蒐集'
       ELSE S5.COLLEGE_NAME
       END               AS COLLEGE_NAME
     , S5.DEPARTMENT_NAME
     , SD.SYSTEM_NAME    AS DEP_DET_NAME
     , HES.HEIP_EDU_SYSTEM
     , HES.HEIP_EDU_SYSTEM_NAME
     , SN.NAME           AS AREA
     , S5.COOPERATION_NAME
     , S5.COOPERATION_E_NAME
     , SL2.DATA_NAME     AS DEGREE
     , CASE WHEN S5.GENDER = 'Male'
         THEN Sum(S5.NATIVE_COUNT)
       END               AS NATIVE_Male_COUNT
     , CASE WHEN S5.GENDER = 'Female'
         THEN Sum(S5.NATIVE_COUNT)
       END               AS NATIVE_Female_COUNT
     , CASE WHEN S5.GENDER = 'Male'
         THEN Sum(S5.OPPOSITE_COUNT)
       END               AS OPPOSITE_Male_COUNT
     , CASE WHEN S5.GENDER = 'Female'
         THEN Sum(S5.OPPOSITE_COUNT)
       END               AS OPPOSITE_Female_COUNT
     , CASE WHEN S5.GENDER = 'Male'
         THEN Sum(S5.T_NATIVE_COUNT)
       END               AS T_NATIVE_Male_COUNT
     , CASE WHEN S5.GENDER = 'Female'
         THEN Sum(S5.T_NATIVE_COUNT)
       END               AS T_NATIVE_Female_COUNT
     , CASE WHEN S5.GENDER = 'Male'
         THEN Sum(S5.T_OPPOSITE_COUNT)
       END               AS T_OPPOSITE_Male_COUNT
     , CASE WHEN S5.GENDER = 'Female'
         THEN Sum(S5.T_OPPOSITE_COUNT)
       END               AS T_OPPOSITE_Female_COUNT
     , S5.ACTIVE
   FROM
     dbo.SYS_RPT_STUDENT5_1 AS S5
     INNER JOIN dbo.SYS_RPT_MST AS RM
             ON RM.RPT_MST_KEY = S5.RPT_MST_KEY
     INNER JOIN dbo.SYS_B_UNIVERSITY AS U
             ON S5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
     INNER JOIN dbo.SYS_NATION AS SN
             ON dbo.Padleft(S5.AREA, N'0', 3) = dbo.Padleft(SN.NATION_ID, N'0', 3)
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
             ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID
                AND SL.DATA_TYPE = 'BUILD_TYPE'
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
             ON U.UNIVERSITY_TYPE = SL1.DATA_ID
                AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
     INNER JOIN dbo.SYS_SYSTEM_DET AS SD
             ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
             ON S5.DEGREE = SL2.DATA_ID
                AND SL2.DATA_TYPE = 'GIVE_GEGREE'
     LEFT OUTER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
                  ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
   WHERE  ( U.ACTIVE = 'Y' )
          AND ( SN.ACTIVE = 'Y' )
          AND ( SL.ACTIVE = 'Y' )
          AND ( SL1.ACTIVE = 'Y' )
          AND ( SD.ACTIVE = 'Y' )
          AND ( SL2.ACTIVE = 'Y' )
   GROUP  BY
    S5.ISCED_ID
    , SD.SCHOOL_SYSTEM
    , U.UNIVERSITY_ID
    , U.UNIVERSITY_KIND
    , U.UNIVERSITY_TYPE
    , SL.DATA_NAME
    , SL1.DATA_NAME
    , U.UNIVERSITY_NAME
    , S5.COLLEGE_NAME
    , S5.DEPARTMENT_NAME
    , SD.SYSTEM_NAME
    , HES.HEIP_EDU_SYSTEM
    , HES.HEIP_EDU_SYSTEM_NAME
    , SN.NAME
    , S5.COOPERATION_NAME
    , S5.COOPERATION_E_NAME
    , SL2.DATA_NAME
    , S5.GENDER
    , S5.AREA
    , S5.DEGREE
    , RM.YEAR
    , RM.SEMESTER
    , S5.ACTIVE) AS A
GROUP  BY
  DEPARTMENT_ID
  , DEP_DET_TYPE
  , UNIVERSITY_ID
  , UKIND
  , UTYPE
  , UNIVERSITY_KIND
  , UNIVERSITY_TYPE
  , UNIVERSITY_NAME
  , COLLEGE_NAME
  , DEPARTMENT_NAME
  , DEP_DET_NAME
  , HEIP_EDU_SYSTEM
  , HEIP_EDU_SYSTEM_NAME
  , AREA
  , COOPERATION_NAME
  , COOPERATION_E_NAME
  , DEGREE
  , NATION
  , DEGREE1
  , YEAR
  , SEMESTER
  , ACTIVE
ORDER  BY UNIVERSITY_ID 







```



