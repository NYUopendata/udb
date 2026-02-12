# OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    varchar_4 BUILD_TYPE_NAME
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_12 UNIVERSITY_TYPE_NAME
    varchar_12 UNIVERSITY_KEY
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 ISCED_ID
    varchar_100 ISCED_NAME
    nvarchar_12 HEIP_SYSTEM_ID
    nvarchar_12 HEIP_SYSTEM_NAME
    varchar_40 GENDER_ID
    varchar_2 GENDER_NAME
    int COUNT
    int SUBTOTAL
    int S_TOTAL
    int STU_SUBTOTAL
    int SCH_SUBTOTAL
    int STUDIES
    int CONDUCT
    int INCLINATION
    int OVERDUE
    int RESUMED
    int PREGNANT
    int PARENTAL
    int INJURIES
    int WORK
    int OTHER
    varchar_30 ECONOMY
    varchar_30 CAREER
    int EXPECT
    int STU_OTHER
    int SCH_OTHER
    varchar_1 ACTIVE
    int SORTING_CODE
    }
```


## CREATE VIEW


```sql

create view OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW as 
select * from OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_TABLE
where year <111

```



