# RESEARCHTYPE_FORCHARTRESEARCH5

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    RESEARCHTYPE_FORCHARTRESEARCH5 {
    int YEAR
    int SEMESTER
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    int D_10_COUNT
    varchar_42 D_9_COUNT
    varchar_1 TYPE
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql


CREATE VIEW [dbo].[ResearchType_ForChartResearch5]
AS
--暫不使用
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND       AS UKIND,
       U.UNIVERSITY_TYPE       AS UTYPE,
       Sum(T_COUNT)            AS D_10_COUNT,
       '中華民國有實體審查專利公告數與新品種數合計' AS D_9_COUNT,
       '1'                     AS TYPE,
       R9.ACTIVE
FROM   SYS_RPT_RESEARCH9 R9
       INNER JOIN SYS_RPT_MST RM
               ON R9.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R9.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND AS UKIND,
       U.UNIVERSITY_TYPE AS UTYPE,
       Sum(A_COUNT)      AS D_10_COUNT,
       '美國專利公告數合計'       AS D_9_COUNT,
       '2'               AS TYPE,
       R9.ACTIVE
FROM   SYS_RPT_RESEARCH9 R9
       INNER JOIN SYS_RPT_MST RM
               ON R9.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R9.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND       AS UKIND,
       U.UNIVERSITY_TYPE       AS UTYPE,
       Sum(O_COUNT)            AS D_10_COUNT,
       '其他國家有實體審查專利公告數與新品種數合計' AS D_9_COUNT,
       '3'                     AS TYPE,
       R9.ACTIVE
FROM   SYS_RPT_RESEARCH9 R9
       INNER JOIN SYS_RPT_MST RM
               ON R9.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R9.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND AS UKIND,
       U.UNIVERSITY_TYPE AS UTYPE,
       Sum(TOTAL)        AS D_10_COUNT,
       '已授權之專利數與新品種數合計'  AS D_9_COUNT,
       '3'               AS TYPE,
       R9.ACTIVE
FROM   SYS_RPT_RESEARCH9 R9
       INNER JOIN SYS_RPT_MST RM
               ON R9.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON R9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          R9.ACTIVE 





```



