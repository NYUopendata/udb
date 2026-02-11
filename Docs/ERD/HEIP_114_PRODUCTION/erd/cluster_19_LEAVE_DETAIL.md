# ERD Cluster #19 — LEAVE_DETAIL

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    LEAVE_DETAIL {
        int YEAR
        int SEMESTER
        nvarchar_50 UNIVERSITY_TYPE
        nvarchar_50 UNIVERSITY_KIND
        nvarchar_50 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        nvarchar_50 KIND
        nvarchar_50 AREA_ID
        nvarchar_50 AREA_NAME
        nvarchar_50 DISCIPLINE_ID
        nvarchar_50 DISCIPLINE_NAME
        nvarchar_50 CLASS_ID
        nvarchar_50 CLASS_NAME
        nvarchar_50 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_NAME
        nvarchar_50 SYSTEM_NAME
        numeric_18_0 COUNT
        numeric_18_0 STATIC_COUNT
        numeric_18_0 ST_COUNT
        numeric_18_0 BE_COUNT
        numeric_18_0 IN_COUNT
        numeric_18_0 NR_COUNT
        numeric_18_0 NRU_COUNT
        numeric_18_0 P_COUNT
        numeric_18_0 B_COUNT
        numeric_18_0 O_COUNT
        numeric_18_0 F_COUNT
        numeric_18_0 D_COUNT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [LEAVE_DETAIL](../tables/LEAVE_DETAIL.md) | 28 |


