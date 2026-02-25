# OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW {
    int YEAR
    varchar_12 RPT_MST_KEY
    varchar_4 BUILD_TYPE_NAME
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_12 UNIVERSITY_TYPE_NAME
    varchar_12 UNIVERSITY_KEY
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_12 SYSTEM_NAME
    nvarchar_12 SYSTEM_ID
    nvarchar_12 NATION_ID
    varchar_100 NATION_CHT_NAME
    varchar_3 AREA_ID
    varchar_12 AREA_CHT_NAME
    varchar_1 ACTIVE
    int SORTING_CODE
    int TOTAL
    int TOTAL_MALE
    int TOTAL_FEMALE
    int FOREIGN_TOTAL
    int FOREIGN_MALE
    int FOREIGN_FEMALE
    int OVERSEA_TOTAL
    int OVERSEA_MALE
    int OVERSEA_FEMALE
    int HK_TOTAL
    int HK_MALE
    int HK_FEMALE
    int CHINA_TOTAL
    int CHINA_MALE
    int CHINA_FEMALE
    }
```


## CREATE VIEW


```sql

create view OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW as 
select * from OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_TABLE

```



