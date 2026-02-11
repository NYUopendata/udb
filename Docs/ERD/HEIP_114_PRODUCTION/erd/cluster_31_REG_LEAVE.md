# ERD Cluster #31 — REG_LEAVE

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    REG_LEAVE_20141128 {
        int YEAR
        int SEMESTER
        varchar_800 UNIVERSITY_KIND
        varchar_800 UNIVERSITY_TYPE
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
        int ST_COUNT
        int BE_COUNT
        int IN_COUNT
        int NR_COUNT
        int NRU_COUNT
        int P_COUNT
        int B_COUNT
        int O_COUNT
        int F_COUNT
        int D_COUNT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [REG_LEAVE_20141128](../tables/REG_LEAVE_20141128.md) | 26 |


