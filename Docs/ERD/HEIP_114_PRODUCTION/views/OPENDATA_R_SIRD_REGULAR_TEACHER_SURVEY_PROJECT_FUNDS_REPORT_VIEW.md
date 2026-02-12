# OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW {
    int YEAR
    varchar_800 BUILD_TYPE
    varchar_800 UNIVERSITY_TYPE
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_80 UNIVERSITY_TYPE_ID
    varchar_80 BUILD_TYPE_ID
    int Teacher_Count
    numeric_38_0 Detials_Total
    numeric_38_0 Gov_Total
    numeric_38_0 Ent_Total
    numeric_38_0 Other_Total
    numeric_38_0 Sch_Dollar
    decimal_18_2 Geo_Each_Teacher
    decimal_18_2 S_Each_Teacher
    varchar_1 ACTIVE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql

create view OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW as 
select * from OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_TABLE

```



