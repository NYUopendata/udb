# ERD Cluster #30 — OPENDATA_S

> Tables: 3
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE {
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

    OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_TABLE {
        int YEAR
        nvarchar_12 BUILD_TYPE_ID
        nvarchar_12 UNIVERSITY_TYPE_ID
        varchar_800 BUILD_TYPE_NAME
        varchar_800 UNIVERSITY_TYPE_NAME
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        varchar_12 ISCED_ID
        nvarchar_150 ISCED_NAME
        nvarchar_12 HEIP_SYSTEM_ID
        nvarchar_12 HEIP_SYSTEM_NAME
        int winder_internship_male
        int winder_internship_female
        decimal_38_2 winder_internship_hours
        int summber_internship_male
        int summber_internship_female
        decimal_38_2 summber_internship_hours
        int semester_internship_male
        int semester_internship_female
        decimal_38_2 semester_internship_hours
        int in_semester_internship_male
        int in_semester_internship_female
        decimal_38_2 in_semester_internship_hours
        int year_internship_male
        int year_internship_female
        decimal_38_2 year_internship_hours
        varchar_12 UNIVERSITY_KEY
        varchar_1 ACTIVE
    }

    OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_TABLE {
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

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE](../tables/OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE.md) | 25 |
| 2 | [OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_TABLE](../tables/OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_TABLE.md) | 28 |
| 3 | [OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_TABLE](../tables/OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_TABLE.md) | 32 |


