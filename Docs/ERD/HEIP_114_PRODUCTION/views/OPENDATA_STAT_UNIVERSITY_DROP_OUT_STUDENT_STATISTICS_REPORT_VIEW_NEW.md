# OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW {
    int YEAR
    int SEMESTER
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_4 BUILD_TYPE_NAME
    varchar_12 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_12 HEIP_SYSTEM_ID
    nvarchar_12 HEIP_SYSTEM_NAME
    varchar_40 GENDER_ID
    varchar_2 GENDER_NAME
    int COUNT
    int STUDIES
    int CONDUCT
    int OVERDUE
    int RESUMED
    int PREGNANT
    int PARENTAL
    int INJURIES
    int WORK
    int ECONOMY
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    int S_TOTAL
    int STU_SUBTOTAL
    int EXPECT
    int STU_OTHER
    int SCH_SUBTOTAL
    int SCH_OTHER
    }
```


## CREATE VIEW


```sql

create view OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW as 
select * from OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_NEW_TABLE

```



