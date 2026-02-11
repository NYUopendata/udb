# ERD Cluster #10 — COMPOSITE1_1

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    COMPOSITE1_1_SUM_VIEW {
        int YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 UNIVERSITY_ID
        nvarchar_50 UKIND
        nvarchar_50 UTYPE
        nvarchar_50 DEP_DET_TYPE
        nvarchar_50 D_1_COUNT
        nvarchar_50 D_2_COUNT
        nvarchar_50 D_3_COUNT
        nvarchar_50 D_4_COUNT
        nvarchar_50 D_5_COUNT
        nvarchar_50 D_6_COUNT
        nvarchar_50 D_7_COUNT
        nvarchar_50 ACTIVE
        nvarchar_50 SORTING_CODE
    }

    COMPOSITE1_1_SUM_VIEW_FORCHART {
        int YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 UNIVERSITY_ID
        nvarchar_50 UKIND
        nvarchar_50 UTYPE
        nvarchar_50 DEP_DET_TYPE
        nvarchar_50 D_1_COUNT
        nvarchar_50 D_2_COUNT
        nvarchar_50 D_3_COUNT
        nvarchar_50 D_4_COUNT
        nvarchar_50 D_5_COUNT
        nvarchar_50 D_6_COUNT
        nvarchar_50 LEVEL
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [COMPOSITE1_1_SUM_VIEW](../tables/COMPOSITE1_1_SUM_VIEW.md) | 15 |
| 2 | [COMPOSITE1_1_SUM_VIEW_FORCHART](../tables/COMPOSITE1_1_SUM_VIEW_FORCHART.md) | 13 |


