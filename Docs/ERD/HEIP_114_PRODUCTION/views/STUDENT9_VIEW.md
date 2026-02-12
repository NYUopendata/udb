# STUDENT9_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT9_VIEW {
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
    varchar_12 DateType
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_50 D_4_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    varchar_100 D_7_COUNT
    nvarchar_200 D_8_COUNT
    nvarchar_200 D_9_COUNT
    varchar_800 D_10_COUNT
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




/*使用者_學生匯入表9 外國學生「非學位生」進修*/
CREATE VIEW [dbo].[STUDENT9_VIEW]
AS
SELECT TOP (100) PERCENT
  YEAR
  , SEMESTER
  , UNIVERSITY_ID
  , UKIND
  , UTYPE
  , Substring(DEPARTMENT_ID, 1, 2)                          AS DID
  , Substring(DEPARTMENT_ID, 1, 4)                          AS DID1
  , Substring(DEPARTMENT_ID, 1, 5)                          AS DEPARTMENT_ID
  --, DEPARTMENT_ID
  , DEP_DET_TYPE
  , HEIP_EDU_SYSTEM
  , HEIP_EDU_SYSTEM_NAME
  , dbo.Padleft(NATION, N'0', 3)                            AS NATION
  , DateType
  , UNIVERSITY_KIND                                         AS D_1_COUNT
  , UNIVERSITY_TYPE                                         AS D_2_COUNT
  , UNIVERSITY_NAME                                         AS D_3_COUNT
  , COLLEGE_NAME                                            AS D_4_COUNT
  , DEPARTMENT_NAME                                         AS D_5_COUNT
  , DEP_DET_NAME                                            AS D_6_COUNT
  , OPPOSITE_AREA                                           AS D_7_COUNT
  , COOPERATION_NAME                                        AS D_8_COUNT
  , COOPERATION_E_NAME                                      AS D_9_COUNT
  , DATE_TYPE                                               AS D_10_COUNT
  , Sum(Isnull(Y_Male_COUNT, 0))     AS D_11_COUNT
  , Sum(Isnull(Y_Female_COUNT, 0))   AS D_12_COUNT
  , Sum(Isnull(Y_Male_COUNT, 0)
                              + Isnull(Y_Female_COUNT, 0)) AS D_13_COUNT
  , Sum(Isnull(N_Male_COUNT, 0))     AS D_14_COUNT
  , Sum(Isnull(N_Female_COUNT, 0))   AS D_15_COUNT
  , Sum(Isnull(N_Male_COUNT, 0)
                              + Isnull(N_Female_COUNT, 0)) AS D_16_COUNT
  , ACTIVE
FROM
  (SELECT
     RM.YEAR
     , RM.SEMESTER
     , S6.OPPOSITE_AREA  AS NATION
     , S6.DATE_TYPE      AS DateType
     , U.UNIVERSITY_ID
     , U.UNIVERSITY_KIND AS UKIND     
     , CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
     , S6.ISCED_ID AS DEPARTMENT_ID
     , SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE
     , SL.DATA_NAME      AS UNIVERSITY_KIND     
     , CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
     , U.UNIVERSITY_NAME
     , S6.COLLEGE_NAME
     , S6.DEPARTMENT_NAME
     , SD.SYSTEM_NAME    AS DEP_DET_NAME
     , HES.HEIP_EDU_SYSTEM
     , HES.HEIP_EDU_SYSTEM_NAME
     , SN.NAME           AS OPPOSITE_AREA
     , S6.COOPERATION_NAME
     , S6.COOPERATION_E_NAME
     , SL2.DATA_NAME     AS DATE_TYPE
     , CASE WHEN S6.GENDER = 'Male'
            AND S6.LEARN_CHINESE = 'Y'
         THEN Sum(S6.COUNT)
       END               AS Y_Male_COUNT
     , CASE WHEN S6.GENDER = 'Female'
            AND S6.LEARN_CHINESE = 'Y'
         THEN Sum(S6.COUNT)
       END               AS Y_Female_COUNT
     , CASE WHEN S6.GENDER = 'Male'
            AND S6.LEARN_CHINESE = 'N'
         THEN Sum(S6.COUNT)
       END               AS N_Male_COUNT
     , CASE WHEN S6.GENDER = 'Female'
            AND S6.LEARN_CHINESE = 'N'
         THEN Sum(S6.COUNT)
       END               AS N_Female_COUNT
     , S6.ACTIVE
   FROM
     dbo.SYS_RPT_STUDENT6 AS S6
     INNER JOIN dbo.SYS_RPT_MST AS RM
             ON RM.RPT_MST_KEY = S6.RPT_MST_KEY
     INNER JOIN dbo.SYS_B_UNIVERSITY AS U
             ON S6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
     LEFT OUTER JOIN dbo.SYS_NATION AS SN
                  ON dbo.Padleft(S6.OPPOSITE_AREA, N'0', 3) = dbo.Padleft(SN.NATION_ID, N'0', 3)
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
             ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID
                AND SL.DATA_TYPE = 'BUILD_TYPE'
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
             ON U.UNIVERSITY_TYPE = SL1.DATA_ID
                AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
     INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
             ON S6.DATE_TYPE = SL2.DATA_ID
                AND SL2.DATA_TYPE = 'COMMUNICATE_TIME'
     INNER JOIN dbo.SYS_SYSTEM_DET AS SD
             ON S6.DEP_DET_ID = SD.SYSTEM_DET_KEY
     INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
             ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
   WHERE  ( S6.NATION = 'Abroad' )
          AND ( U.ACTIVE = 'Y' )
          AND ( SN.ACTIVE = 'Y' )
          AND ( SL.ACTIVE = 'Y' )
          AND ( SL1.ACTIVE = 'Y' )
          AND ( SL2.ACTIVE = 'Y' )
          AND ( SD.ACTIVE = 'Y' )
   GROUP  BY
    S6.ISCED_ID
    , SD.SCHOOL_SYSTEM
    , U.UNIVERSITY_ID
    , U.UNIVERSITY_KIND
    , U.UNIVERSITY_TYPE
    , SL.DATA_NAME
    , SL1.DATA_NAME
    , U.UNIVERSITY_NAME
    , S6.COLLEGE_NAME
    , S6.DEPARTMENT_NAME
    , SD.SYSTEM_NAME
    , HES.HEIP_EDU_SYSTEM
    , HES.HEIP_EDU_SYSTEM_NAME
    , SN.NAME
    , S6.COOPERATION_NAME
    , S6.COOPERATION_E_NAME
    , SL2.DATA_NAME
    , S6.GENDER
    , S6.LEARN_CHINESE
    , S6.DATE_TYPE
    , S6.OPPOSITE_AREA
    , RM.YEAR
    , RM.SEMESTER
    , S6.ACTIVE) AS A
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
  , OPPOSITE_AREA
  , COOPERATION_NAME
  , COOPERATION_E_NAME
  , DATE_TYPE
  , DateType
  , NATION
  , YEAR
  , SEMESTER
  , ACTIVE
ORDER  BY UNIVERSITY_ID
          , YEAR 






```



