# RESEARCHTYPE_FORCHARTRESEARCH1

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    RESEARCHTYPE_FORCHARTRESEARCH1 {
    int YEAR
    int SEMESTER
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_6 D_8_COUNT
    varchar_28 D_9_COUNT
    int D_10_COUNT
    varchar_1 SORTING_CODE
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

CREATE VIEW [dbo].[ResearchType_ForChartResearch1]
AS
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND     AS UKIND,
       U.UNIVERSITY_TYPE     AS UTYPE,
       '全國性'                 AS D_8_COUNT,
       '獲學術榮譽獎'              AS D_9_COUNT,
       Sum(NATIONAL_SCIENCE) AS D_10_COUNT,
       '0'                   AS SORTING_CODE,
       R2.ACTIVE
FROM   SYS_RPT_RESEARCH2 R2
       INNER JOIN SYS_RPT_MST RM
               ON R2.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R2.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND          AS UKIND,
       U.UNIVERSITY_TYPE          AS UTYPE,
       '國際性'                      AS D_8_COUNT,
       '獲學術榮譽獎'                   AS D_9_COUNT,
       Sum(INTERNATIONAL_SCIENCE) AS D_10_COUNT,
       '0'                        AS SORTING_CODE,
       R2.ACTIVE
FROM   SYS_RPT_RESEARCH2 R2
       INNER JOIN SYS_RPT_MST RM
               ON R2.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R2.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND   AS UKIND,
       U.UNIVERSITY_TYPE   AS UTYPE,
       '全國性'               AS D_8_COUNT,
       '獲創作、競賽、展演等榮譽獎項'    AS D_9_COUNT,
       Sum(NATIONAL_OTHER) AS D_10_COUNT,
       '1'                 AS SORTING_CODE,
       R2.ACTIVE
FROM   SYS_RPT_RESEARCH2 R2
       INNER JOIN SYS_RPT_MST RM
               ON R2.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R2.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND        AS UKIND,
       U.UNIVERSITY_TYPE        AS UTYPE,
       '國際性'                    AS D_8_COUNT,
       '獲創作、競賽、展演等榮譽獎項'         AS D_9_COUNT,
       Sum(INTERNATIONAL_OTHER) AS D_10_COUNT,
       '1'                      AS SORTING_CODE,
       R2.ACTIVE
FROM   SYS_RPT_RESEARCH2 R2
       INNER JOIN SYS_RPT_MST RM
               ON R2.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R2.ACTIVE 



```



