# ERD Cluster #33 — REG_RESET

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    REG_RESET_20141128 {
        int YEAR
        int SEMESTER
        varchar_800 UNIVERSITY_TYPE
        varchar_800 UNIVERSITY_KIND
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        nvarchar_20 KIND
        varchar_12 AREA_ID
        varchar_40 AREA_NAME
        varchar_12 DISCIPLINE_ID
        varchar_40 DISCIPLINE_NAME
        varchar_12 CLASS_ID
        varchar_40 CLASS_NAME
        nvarchar_150 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_NAME
        varchar_40 SYSTEM_NAME
        int NEW_S_COUNT
        int NEW_E_COUNT
        int NEW_ST_COUNT
        int NEW_W_COUNT
        int NEW_P_COUNT
        int NEW_B_COUNT
        int NEW_O_COUNT
        int TOTAL_S_COUNT
        int TOTAL_E_COUNT
        int TOTAL_ST_COUNT
        int TOTAL_W_COUNT
        int TOTAL_P_COUNT
        int TOTAL_B_COUNT
        int TOTAL_O_COUNT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [REG_RESET_20141128](../tables/REG_RESET_20141128.md) | 30 |


