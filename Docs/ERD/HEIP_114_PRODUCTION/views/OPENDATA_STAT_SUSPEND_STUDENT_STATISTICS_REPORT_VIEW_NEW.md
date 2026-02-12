# OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW_NEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW_NEW {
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
    int TOTAL
    int S_TOTAL
    int STU_SUBTOTAL
    int SCH_SUBTOTAL
    int D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    int D_12_COUNT
    int D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    int D_16_COUNT
    varchar_30 D_26_COUNT
    varchar_30 D_27_COUNT
    varchar_30 D_28_COUNT
    varchar_30 D_29_COUNT
    varchar_30 D_30_COUNT
    varchar_30 D_31_COUNT
    varchar_30 D_38_COUNT
    int INJURIES
    int ECONOMY
    int STUDIES
    int INCLINATION
    int WORK
    int PREGNANT
    int PARENTAL
    int OTHER
    varchar_30 CONSCRIPT
    varchar_30 ABROAD
    varchar_30 DISSERTATION
    varchar_30 ADAPT
    varchar_30 FAMILY
    varchar_30 EXAM
    varchar_30 OVERDUE
    int EXPECT
    int ENVIRONMENT
    int VIOLATE
    int STU_OTHER
    int SCH_OTHER
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql
create view OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW_NEW as 
select * from OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_TABLE_NEW

```



