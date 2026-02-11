# TECH_LEAVE_TOTAL

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    TECH_LEAVE_TOTAL {
        nvarchar_50 YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 KIND
        nvarchar_50 AREA_ID
        nvarchar_50 AREA_NAME
        nvarchar_50 DISCIPLINE_ID
        nvarchar_50 DISCIPLINE_NAME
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

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TECH_LEAVE_TOTAL] (
    [YEAR] NVARCHAR(50),
    [SEMESTER] NVARCHAR(50),
    [KIND] NVARCHAR(50),
    [AREA_ID] NVARCHAR(50),
    [AREA_NAME] NVARCHAR(50),
    [DISCIPLINE_ID] NVARCHAR(50),
    [DISCIPLINE_NAME] NVARCHAR(50),
    [SYSTEM_NAME] NVARCHAR(50),
    [COUNT] NUMERIC(18, 0),
    [STATIC_COUNT] NUMERIC(18, 0),
    [ST_COUNT] NUMERIC(18, 0),
    [BE_COUNT] NUMERIC(18, 0),
    [IN_COUNT] NUMERIC(18, 0),
    [NR_COUNT] NUMERIC(18, 0),
    [NRU_COUNT] NUMERIC(18, 0),
    [P_COUNT] NUMERIC(18, 0),
    [B_COUNT] NUMERIC(18, 0),
    [O_COUNT] NUMERIC(18, 0),
    [F_COUNT] NUMERIC(18, 0),
    [D_COUNT] NUMERIC(18, 0)
);
```
