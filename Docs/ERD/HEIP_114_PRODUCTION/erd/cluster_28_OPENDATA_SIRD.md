# ERD Cluster #28 — OPENDATA_SIRD

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_TABLE {
        int YEAR
        nvarchar_12 UNIVERSITY_ID
        nvarchar_12 BUILD_TYPE_ID
        nvarchar_12 UNIVERSITY_TYPE_ID
        varchar_800 BUILD_TYPE_NAME
        varchar_800 UNIVERSITY_TYPE_NAME
        nvarchar_80 UNIVERSITY_NAME
        int D_5_COUNT
        decimal_38_0 D_6_COUNT
        decimal_38_0 D_7_COUNT
        decimal_38_0 D_8_COUNT
        decimal_38_0 D_9_COUNT
        decimal_20_2 D_10_COUNT
        varchar_1 ACTIVE
        varchar_12 UNIVERSITY_KEY
    }

    OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE {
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

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_TABLE](../tables/OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_TABLE.md) | 15 |
| 2 | [OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE](../tables/OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_TABLE.md) | 25 |


