# OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    nvarchar_12 ISCED_ID
    nvarchar_12 HEIP_SYSTEM_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_100 ISCED_NAME
    nvarchar_12 HEIP_SYSTEM_NAME
    int D_5_COUNT
    int D_6_COUNT
    int D_7_COUNT
    decimal_6_2 D_8_COUNT
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql

create view OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW as 
select * from OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_TABLE

```



