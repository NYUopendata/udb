# ERD Cluster #1 — 20141201_REG

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    20141201_REG_LEAVE {
        int YEAR
        int SEMESTER
        nvarchar_150 UNIVERSITY_KIND
        nvarchar_150 UNIVERSITY_TYPE
        nvarchar_150 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        nvarchar_150 KIND
        nvarchar_150 AREA_ID
        nvarchar_150 AREA_NAME
        nvarchar_150 DISCIPLINE_ID
        nvarchar_150 DISCIPLINE_NAME
        nvarchar_150 CLASS_ID
        nvarchar_150 CLASS_NAME
        nvarchar_150 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_KEY
        nvarchar_150 SYSTEM_NAME
        decimal_18_2 COUNT
        decimal_18_2 STATIC_COUNT
        decimal_18_2 NEW_PERCENT
        decimal_18_2 STATIC_NEW_PERCENT
        decimal_18_2 ST_COUNT
        decimal_18_2 BE_COUNT
        decimal_18_2 IN_COUNT
        decimal_18_2 NR_COUNT
        decimal_18_2 NRU_COUNT
        decimal_18_2 P_COUNT
        decimal_18_2 B_COUNT
        decimal_18_2 O_COUNT
        decimal_18_2 F_COUNT
        decimal_18_2 D_COUNT
    }

    20141201_REG_RESET {
        int YEAR
        int SEMESTER
        nvarchar_150 UNIVERSITY_TYPE
        nvarchar_150 UNIVERSITY_KIND
        nvarchar_150 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        nvarchar_150 KIND
        nvarchar_150 AREA_ID
        nvarchar_150 AREA_NAME
        nvarchar_150 DISCIPLINE_ID
        nvarchar_150 DISCIPLINE_NAME
        nvarchar_150 CLASS_ID
        nvarchar_150 CLASS_NAME
        nvarchar_150 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_KEY
        nvarchar_150 SYSTEM_NAME
        decimal_18_2 COUNT
        decimal_18_2 STATIC_COUNT
        decimal_18_2 NEW_PERCENT
        decimal_18_2 TOTAL_PERCENT
        decimal_18_2 STATIC_NEW_PERCENT
        decimal_18_2 STATIC_TOTAL_PERCENT
        decimal_18_2 NEW_S_COUNT
        decimal_18_2 NEW_E_COUNT
        decimal_18_2 NEW_ST_COUNT
        decimal_18_2 NEW_W_COUNT
        decimal_18_2 NEW_P_COUNT
        decimal_18_2 NEW_B_COUNT
        decimal_18_2 NEW_O_COUNT
        decimal_18_2 NEW_TOTAL_COUNT
        decimal_18_2 TOTAL_S_COUNT
        decimal_18_2 TOTAL_E_COUNT
        decimal_18_2 TOTAL_ST_COUNT
        decimal_18_2 TOTAL_W_COUNT
        decimal_18_2 TOTAL_P_COUNT
        decimal_18_2 TOTAL_B_COUNT
        decimal_18_2 TOTAL_O_COUNT
        decimal_18_2 TOTAL_TOTAL_COUNT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [20141201_REG_LEAVE](../tables/20141201_REG_LEAVE.md) | 30 |
| 2 | [20141201_REG_RESET](../tables/20141201_REG_RESET.md) | 38 |


