# TEACHER1_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    TEACHER1_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_80 RANK
    nvarchar_400 POSITION
    nvarchar_20 IN_OUT
    nvarchar_20 CHT_IN_OUT
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    nvarchar_200 D_4_COUNT
    varchar_800 D_5_COUNT
    nvarchar_19 D_6_COUNT
    varchar_100 D_7_COUNT
    varchar_800 D_8_COUNT
    nvarchar_12 D_9_COUNT
    nvarchar_400 D_10_COUNT
    nvarchar_400 D_11_COUNT
    nvarchar_400 D_12_COUNT
    nvarchar_400 D_13_COUNT
    nvarchar_400 D_14_COUNT
    nvarchar_400 D_15_COUNT
    nvarchar_400 D_16_COUNT
    nvarchar_400 D_17_COUNT
    int D_18_COUNT
    int D_19_COUNT
    nvarchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql




CREATE VIEW [dbo].[TEACHER1_VIEW]
AS
SELECT TOP (100) PERCENT RM.YEAR,
                         RM.SEMESTER,
                         U.UNIVERSITY_ID,
                         U.UNIVERSITY_KIND     AS UKIND
                         --,U.UNIVERSITY_TYPE     AS UTYPE
                         , CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
                         , S2.DATA_ID            AS RANK,
                         T1.POSITION,
                         Isnull(T1.IN_OUT, '') AS IN_OUT,
                         CASE IN_OUT
                           WHEN 'IN' THEN '編制內'
                           WHEN 'OUT' THEN '編制外'
                           WHEN '' THEN '該期未蒐集'
                           ELSE Isnull(IN_OUT, '該期未蒐集')
                         END                   AS CHT_IN_OUT,
                         SL3.DATA_NAME         AS D_1_COUNT
                         --,SL4.DATA_NAME         AS D_2_COUNT
                         , CASE SL4.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL4.DATA_NAME END AS D_2_COUNT
                         ,U.UNIVERSITY_NAME     AS D_3_COUNT,
                         T1.NAME               AS D_4_COUNT,
                         S1.DATA_NAME          AS D_5_COUNT,
                         T1.BIRTH_DATE         AS D_6_COUNT,
                         dbo.SYS_NATION.NAME   AS D_7_COUNT,
                         SL5.DATA_NAME         AS D_8_COUNT,
                         T1.HOST_HIRES_ID      AS D_9_COUNT,
                         T1.HOST_HIRES         AS D_10_COUNT,
                         T1.GATHERS_HIRES      AS D_11_COUNT,
                         T1.TEACHER_KIND       AS D_12_COUNT,
                         T1.CONTRACT_RANK      AS D_13_COUNT,
                         T1.CONTRACT_ID        AS D_14_COUNT,
                         T1.HIGHEST_BACKGROUND AS D_15_COUNT,
                         T1.HIGHEST_DEPARTMENT AS D_16_COUNT,
                         T1.HIGHEST_DEGREE     AS D_17_COUNT,
                         SL5.SORTING_CODE      AS D_18_COUNT,
                         S1.SORTING_CODE       AS D_19_COUNT,
                         T1.ACTIVE
FROM   dbo.SYS_RPT_TEACHER1 AS T1
       INNER JOIN dbo.SYS_RPT_MST AS RM
               ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
       INNER JOIN dbo.SYS_B_UNIVERSITY AS U
               ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS S1
               ON T1.GENDER = S1.DATA_ID
                  AND S1.DATA_TYPE = 'GENDER'
       INNER JOIN dbo.SYS_NATION
               ON dbo.Padleft(dbo.SYS_NATION.NATION_ID, N'0', 3) = dbo.Padleft(T1.NATION, N'0', 3)
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3
               ON Upper(U.UNIVERSITY_KIND) = SL3.DATA_ID
                  AND SL3.DATA_TYPE = 'BUILD_TYPE'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL4
               ON U.UNIVERSITY_TYPE = SL4.DATA_ID
                  AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL5
               ON T1.POSITION = SL5.DATA_ID
                  AND SL5.DATA_TYPE = 'WORK_TYPE'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS S2
               ON T1.CONTRACT_RANK = S2.DATA_NAME
                  AND S2.DATA_TYPE = 'RANK'
WHERE  ( U.UNIVERSITY_TYPE NOT IN ( 'Mil', 'AIR' ) )
       AND ( U.ACTIVE = 'Y' )
ORDER  BY U.UNIVERSITY_ID,
          D_18_COUNT,
          D_17_COUNT,
          T1.NATION 






```



