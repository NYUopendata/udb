# ERD Cluster #33 — REG_S1

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    REG_S1_20141128 {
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
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_KEY
        varchar_40 SYSTEM_NAME
        int COUNT
        int STATIC_COUNT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [REG_S1_20141128](../tables/REG_S1_20141128.md) | 18 |


