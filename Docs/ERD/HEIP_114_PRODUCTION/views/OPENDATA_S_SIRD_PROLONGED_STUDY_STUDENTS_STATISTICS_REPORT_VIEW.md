# OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW {
    int Year
    nvarchar_12 University_ID
    varchar_800 University_Kind
    varchar_800 University_Type
    nvarchar_80 University_Name
    varchar_12 Department_ID
    varchar_100 Department_Name
    nvarchar_12 System_Name
    varchar_800 Gender
    varchar_80 Gender_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 HEIP_SYSTEM_ID
    int Factor1
    int Factor2
    int Factor3
    int Factor4
    int Factor5
    int Factor6
    int Factor7
    varchar_30 Factor8
    int Factor_count
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql

create view OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW as 
select * from OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE

```



