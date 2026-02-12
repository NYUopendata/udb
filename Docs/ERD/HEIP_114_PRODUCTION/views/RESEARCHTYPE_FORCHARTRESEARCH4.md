# RESEARCHTYPE_FORCHARTRESEARCH4

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    RESEARCHTYPE_FORCHARTRESEARCH4 {
    int YEAR
    int SEMESTER
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_800 UNIVERSITY_KIND
    int SORTING_CODE
    varchar_2 PROJECT_SORTING
    varchar_800 UNIVERSITY_TYPE
    varchar_800 PROJECT_KIND
    varchar_800 OBJECT
    int COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

CREATE VIEW [dbo].[ResearchType_ForChartResearch4]
AS
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_KIND AS UKIND,
       U.UNIVERSITY_TYPE AS UTYPE,
       SL.DATA_NAME      AS UNIVERSITY_KIND,
       SL2.SORTING_CODE,
       CASE SL3.DATA_NAME
         WHEN '產學合作計畫' THEN '0'
         ELSE '99'
       END               AS PROJECT_SORTING,
       SL1.DATA_NAME     AS UNIVERSITY_TYPE,
       SL3.DATA_NAME     AS PROJECT_KIND,
       SL2.DATA_NAME     AS OBJECT,
       Sum(RE8.COUNT)    AS COUNT,
       RE8.ACTIVE
FROM   dbo.SYS_RPT_RESEARCH8 AS RE8
       INNER JOIN dbo.SYS_RPT_MST AS RM
               ON RM.RPT_MST_KEY = RE8.RPT_MST_KEY
       INNER JOIN dbo.SYS_B_UNIVERSITY AS U
               ON RE8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
               ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID
                  AND SL.DATA_TYPE = 'BUILD_TYPE'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
               ON U.UNIVERSITY_TYPE = SL1.DATA_ID
                  AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
               ON RE8.OBJECT = SL2.DATA_ID
                  AND SL2.DATA_TYPE = 'RESEARCH8'
       INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3
               ON RE8.PROJECT_KIND = SL3.DATA_ID
                  AND SL3.DATA_TYPE = 'RESEARCH8'
WHERE  ( RE8.TYPE = 'A' )
       AND ( RM.ACTIVE = 'Y' )
       AND ( U.ACTIVE = 'Y' )
       AND ( SL.ACTIVE = 'Y' )
       AND ( SL1.ACTIVE = 'Y' )
       AND ( SL2.ACTIVE = 'Y' )
       AND ( SL3.ACTIVE = 'Y' )
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_KIND,
          U.UNIVERSITY_TYPE,
          SL.DATA_NAME,
          SL1.DATA_NAME,
          SL2.DATA_NAME,
          SL3.DATA_NAME,
          SL2.SORTING_CODE,
          RE8.ACTIVE 



```



