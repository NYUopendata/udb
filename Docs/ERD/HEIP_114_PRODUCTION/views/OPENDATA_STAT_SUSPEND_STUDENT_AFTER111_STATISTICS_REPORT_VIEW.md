# OPENDATA_STAT_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_STAT_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_12 ISCED_ID
    varchar_40 GENDER_ID
    nvarchar_12 HEIP_SYSTEM_ID
    varchar_4 BUILD_TYPE_NAME
    varchar_12 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    varchar_100 ISCED_NAME
    varchar_2 GENDER_NAME
    nvarchar_12 HEIP_SYSTEM_NAME
    int COUNT
    int INJURIES
    int ECONOMY
    int EXPECT
    int STUDIES
    int WORK
    int PREGNANT
    int PARENTAL
    int CONSCRIPT
    int ABROAD
    int DISSERTATION
    int ENVIRONMENT
    int FAMILY
    int EXAM
    int OTHER
    int U_OTHER
    int VIOLATE
    int S_TOTAL
    int STU_SUBTOTAL
    int SCH_SUBTOTAL
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql

create view OPENDATA_STAT_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW as 
select * from OPENDATA_STAT_SUSPEND_STUDENT_AFTER111_STATISTICS_TABLE

```



