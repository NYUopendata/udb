# STUDENT15_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT15_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    nvarchar_10 GRADE
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    varchar_40 GENDER1
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_40 D_4_COUNT
    int D_5_COUNT
    varchar_800 D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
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
    int D_23_COUNT
    int D_24_COUNT
    int D_25_COUNT
    int D_26_COUNT
    int D_27_COUNT
    int D_28_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql



CREATE VIEW [dbo].[STUDENT15_VIEW]
AS
SELECT TOP (100) PERCENT YEAR,
                         SEMESTER,
                         UNIVERSITY_ID,
                         UKIND,
                         UTYPE,
                         CONVERT(NVARCHAR(10), GRADE)                           AS GRADE,
                         DEP_DET_TYPE,
                         HEIP_EDU_SYSTEM,
                         HEIP_EDU_SYSTEM_NAME,
                         GENDER1,
                         UNIVERSITY_KIND                                        AS D_1_COUNT,
                         UNIVERSITY_TYPE                                        AS D_2_COUNT,
                         UNIVERSITY_NAME                                        AS D_3_COUNT,
                         DEP_DET_NAME                                           AS D_4_COUNT,
                         GRADE                                                  AS D_5_COUNT,
                         GENDER                                                 AS D_6_COUNT,
                         Sum(Isnull(S_15_COUNT, 0) + Isnull(S_16_COUNT, 0)
                                                   + Isnull(S_17_COUNT, 0) + Isnull(S_18_COUNT, 0)
                                                   + Isnull(S_19_COUNT, 0) + Isnull(S_20_COUNT, 0)
                                                   + Isnull(S_21_COUNT, 0) + Isnull(S_22_COUNT, 0)
                                                   + Isnull(S_23_COUNT, 0) + Isnull(S_24_COUNT, 0)
                                                   + Isnull(S_25_COUNT, 0) + Isnull(S_26_COUNT, 0)
                                                   + Isnull(S_27_COUNT, 0) + Isnull(S_28_COUNT, 0)
                                                   + Isnull(S_29_COUNT, 0) + Isnull(S_30_COUNT, 0)
                                                   + Isnull(S_30_34_COUNT, 0)
                                                   + Isnull(S_35_COUNT, 0)
                                                   + Isnull(S_35_39_COUNT, 0)
                                                   + Isnull(S_40_COUNT, 0)
                                                   + Isnull(S_40_44_COUNT, 0)
                                                   + Isnull(S_45_COUNT, 0)
                                                   + Isnull(S_45_49_COUNT, 0)
                                                   + Isnull(S_50_COUNT, 0)
                                                   + Isnull(S_50_59_COUNT, 0)
                                                   + Isnull(S_60_COUNT, 0))    AS D_7_COUNT,
                         Sum(Isnull(S_15_COUNT, 0))      AS D_8_COUNT,
                         Sum(Isnull(S_16_COUNT, 0))      AS D_9_COUNT,
                         Sum(Isnull(S_17_COUNT, 0))      AS D_10_COUNT,
                         Sum(Isnull(S_18_COUNT, 0))      AS D_11_COUNT,
                         Sum(Isnull(S_19_COUNT, 0))      AS D_12_COUNT,
                         Sum(Isnull(S_20_COUNT, 0))      AS D_13_COUNT,
                         Sum(Isnull(S_21_COUNT, 0))      AS D_14_COUNT,
                         Sum(Isnull(S_22_COUNT, 0))      AS D_15_COUNT,
                         Sum(Isnull(S_23_COUNT, 0))      AS D_16_COUNT,
                         Sum(Isnull(S_24_COUNT, 0))      AS D_17_COUNT,
                         Sum(Isnull(S_25_COUNT, 0))      AS D_18_COUNT,
                         Sum(Isnull(S_26_COUNT, 0))      AS D_19_COUNT,
                         Sum(Isnull(S_27_COUNT, 0))      AS D_20_COUNT,
                         Sum(Isnull(S_28_COUNT, 0))      AS D_21_COUNT,
                         Sum(Isnull(S_29_COUNT, 0))      AS D_22_COUNT,
                         Sum(Isnull(S_30_COUNT, 0)
                                                   + Isnull(S_30_34_COUNT, 0)) AS D_23_COUNT,
                         Sum(Isnull(S_35_COUNT, 0)
                                                   + Isnull(S_35_39_COUNT, 0)) AS D_24_COUNT,
                         Sum(Isnull(S_40_COUNT, 0)
                                                   + Isnull(S_40_44_COUNT, 0)) AS D_25_COUNT,
                         Sum(Isnull(S_45_COUNT, 0)
                                                   + Isnull(S_45_49_COUNT, 0)) AS D_26_COUNT,
                         Sum(Isnull(S_50_COUNT, 0)
                                                   + Isnull(S_50_59_COUNT, 0)) AS D_27_COUNT,
                         Sum(Isnull(S_60_COUNT, 0))      AS D_28_COUNT,
                         ACTIVE
FROM   (SELECT RM.YEAR,
               RM.SEMESTER,
               S11.GENDER        AS GENDER1,
               U.UNIVERSITY_ID,
               U.UNIVERSITY_KIND AS UKIND,
               U.UNIVERSITY_TYPE AS UTYPE,
               SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
               HES.HEIP_EDU_SYSTEM,
               HES.HEIP_EDU_SYSTEM_NAME,
               SL1.DATA_NAME     AS UNIVERSITY_KIND,
               SL2.DATA_NAME     AS UNIVERSITY_TYPE,
               U.UNIVERSITY_NAME,
               SD.SYSTEM_NAME    AS DEP_DET_NAME,
               S11.GRADE,
               SL.DATA_NAME      AS GENDER,
               CASE
                 WHEN S11.AGE = '15' THEN Sum(S11.COUNT)
               END               AS S_15_COUNT,
               CASE
                 WHEN S11.AGE = '16' THEN Sum(S11.COUNT)
               END               AS S_16_COUNT,
               CASE
                 WHEN S11.AGE = '17' THEN Sum(S11.COUNT)
               END               AS S_17_COUNT,
               CASE
                 WHEN S11.AGE = '18' THEN Sum(S11.COUNT)
               END               AS S_18_COUNT,
               CASE
                 WHEN S11.AGE = '19' THEN Sum(S11.COUNT)
               END               AS S_19_COUNT,
               CASE
                 WHEN S11.AGE = '20' THEN Sum(S11.COUNT)
               END               AS S_20_COUNT,
               CASE
                 WHEN S11.AGE = '21' THEN Sum(S11.COUNT)
               END               AS S_21_COUNT,
               CASE
                 WHEN S11.AGE = '22' THEN Sum(S11.COUNT)
               END               AS S_22_COUNT,
               CASE
                 WHEN S11.AGE = '23' THEN Sum(S11.COUNT)
               END               AS S_23_COUNT,
               CASE
                 WHEN S11.AGE = '24' THEN Sum(S11.COUNT)
               END               AS S_24_COUNT,
               CASE
                 WHEN S11.AGE = '25' THEN Sum(S11.COUNT)
               END               AS S_25_COUNT,
               CASE
                 WHEN S11.AGE = '26' THEN Sum(S11.COUNT)
               END               AS S_26_COUNT,
               CASE
                 WHEN S11.AGE = '27' THEN Sum(S11.COUNT)
               END               AS S_27_COUNT,
               CASE
                 WHEN S11.AGE = '28' THEN Sum(S11.COUNT)
               END               AS S_28_COUNT,
               CASE
                 WHEN S11.AGE = '29' THEN Sum(S11.COUNT)
               END               AS S_29_COUNT,
               CASE
                 WHEN S11.AGE = '30' THEN Sum(S11.COUNT)
               END               AS S_30_COUNT,
               CASE
                 WHEN S11.AGE = '30-34' THEN Sum(S11.COUNT)
               END               AS S_30_34_COUNT,
               CASE
                 WHEN S11.AGE = '35' THEN Sum(S11.COUNT)
               END               AS S_35_COUNT,
               CASE
                 WHEN S11.AGE = '35-39' THEN Sum(S11.COUNT)
               END               AS S_35_39_COUNT,
               CASE
                 WHEN S11.AGE = '40' THEN Sum(S11.COUNT)
               END               AS S_40_COUNT,
               CASE
                 WHEN S11.AGE = '40-44' THEN Sum(S11.COUNT)
               END               AS S_40_44_COUNT,
               CASE
                 WHEN S11.AGE = '45' THEN Sum(S11.COUNT)
               END               AS S_45_COUNT,
               CASE
                 WHEN S11.AGE = '45-49' THEN Sum(S11.COUNT)
               END               AS S_45_49_COUNT,
               CASE
                 WHEN S11.AGE = '50' THEN Sum(S11.COUNT)
               END               AS S_50_COUNT,
               CASE
                 WHEN S11.AGE = '50-59' THEN Sum(S11.COUNT)
               END               AS S_50_59_COUNT,
               CASE
                 WHEN S11.AGE = '60' THEN Sum(S11.COUNT)
               END               AS S_60_COUNT,
               S11.ACTIVE
        FROM   dbo.SYS_RPT_STUDENT11 AS S11
               INNER JOIN dbo.SYS_RPT_MST AS RM
                       ON RM.RPT_MST_KEY = S11.RPT_MST_KEY
               INNER JOIN dbo.SYS_B_UNIVERSITY AS U
                       ON S11.UNIVERSITY_KEY = U.UNIVERSITY_KEY
               INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
                       ON S11.GENDER = SL.DATA_ID
                          AND SL.DATA_TYPE = 'GENDER'
               INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
                       ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID
                          AND SL1.DATA_TYPE = 'BUILD_TYPE'
               INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
                       ON U.UNIVERSITY_TYPE = SL2.DATA_ID
                          AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
               INNER JOIN dbo.SYS_SYSTEM_DET AS SD
                       ON S11.DEP_DET_ID = SD.SYSTEM_DET_KEY
               INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
                       ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
        WHERE  ( U.ACTIVE = 'Y' )
               AND ( SL.ACTIVE = 'Y' )
               AND ( SL1.ACTIVE = 'Y' )
               AND ( SL2.ACTIVE = 'Y' )
               AND ( SD.ACTIVE = 'Y' )
        GROUP  BY SD.SCHOOL_SYSTEM,
                  U.UNIVERSITY_ID,
                  U.UNIVERSITY_KIND,
                  U.UNIVERSITY_TYPE,
                  SL1.DATA_NAME,
                  SL2.DATA_NAME,
                  U.UNIVERSITY_NAME,
                  SD.SYSTEM_NAME,
                  HES.HEIP_EDU_SYSTEM,
                  HES.HEIP_EDU_SYSTEM_NAME,
                  SL.DATA_NAME,
                  S11.GRADE,
                  S11.AGE,
                  S11.GENDER,
                  RM.YEAR,
                  RM.SEMESTER,
                  S11.ACTIVE) AS A
WHERE  ( UTYPE NOT IN ( 'Air' ) )
GROUP  BY DEP_DET_TYPE,
          UNIVERSITY_ID,
          UKIND,
          UTYPE,
          UNIVERSITY_KIND,
          UNIVERSITY_TYPE,
          UNIVERSITY_NAME,
          DEP_DET_NAME,
          HEIP_EDU_SYSTEM,
          HEIP_EDU_SYSTEM_NAME,
          GRADE,
          GENDER,
          GENDER1,
          YEAR,
          SEMESTER,
          ACTIVE
ORDER  BY UNIVERSITY_ID 





```



