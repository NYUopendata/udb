# STUDENT20_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT20_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    int D_4_COUNT
    int D_5_COUNT
    int D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql



CREATE VIEW [dbo].[STUDENT20_VIEW]
AS
SELECT TOP (100) PERCENT RM.YEAR,
                         RM.SEMESTER,
                         U.UNIVERSITY_ID,
                         U.UNIVERSITY_KIND                                       AS UKIND,
                         case U.UNIVERSITY_TYPE when 'Rel' then 'Reg' else U.UNIVERSITY_TYPE END AS UTYPE,
                         SL2.DATA_NAME                                           AS D_1_COUNT,
                         SL3.DATA_NAME                                           AS D_2_COUNT,
                         U.UNIVERSITY_NAME                                       AS D_3_COUNT,
                         Sum(Isnull(S12.PERSON_COUNT, 0)) AS D_4_COUNT,
                         Sum(Isnull(S12.PERSON_TOTAL, 0)) AS D_5_COUNT,
                         Sum(Isnull(S12.GROUP_COUNT, 0))  AS D_6_COUNT,
                         Sum(Isnull(S12.GROUP_TOTAL, 0))  AS D_7_COUNT,
                         Sum(Isnull(S12.CLASS_COUNT, 0))  AS D_8_COUNT,
                         Sum(Isnull(S12.CLASS_TOTAL, 0))  AS D_9_COUNT,
                         S12.ACTIVE
FROM   dbo.SYS_RPT_STUDENT12 AS S12
       INNER JOIN dbo.SYS_RPT_MST AS RM
               ON RM.RPT_MST_KEY = S12.RPT_MST_KEY
       INNER JOIN dbo.SYS_B_UNIVERSITY AS U
               ON S12.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
               ON Upper(U.UNIVERSITY_KIND) = SL2.DATA_ID
                  AND SL2.DATA_TYPE = 'BUILD_TYPE'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3
               ON U.UNIVERSITY_TYPE = SL3.DATA_ID
                  AND SL3.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE  ( U.ACTIVE = 'Y' )
       AND ( SL2.ACTIVE = 'Y' )
       AND ( SL3.ACTIVE = 'Y' )
       AND ( U.UNIVERSITY_TYPE NOT IN ( 'Mil', 'Air' ) )
GROUP  BY U.UNIVERSITY_ID,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          SL2.DATA_NAME,
          SL3.DATA_NAME,
          U.UNIVERSITY_NAME,
          RM.YEAR,
          RM.SEMESTER,
          S12.ACTIVE
ORDER  BY U.UNIVERSITY_ID 





```



