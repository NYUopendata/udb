# LEAVE_SCHOOL_TOTAL

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    LEAVE_SCHOOL_TOTAL {
        nvarchar_50 YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 KIND
        nvarchar_50 TYPE
        nvarchar_50 ID
        nvarchar_250 NAME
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
        numeric_18_0 TOTAL_COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[LEAVE_SCHOOL_TOTAL] (
    [YEAR] NVARCHAR(50),
    [SEMESTER] NVARCHAR(50),
    [KIND] NVARCHAR(50),
    [TYPE] NVARCHAR(50),
    [ID] NVARCHAR(50),
    [NAME] NVARCHAR(250),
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
    [D_COUNT] NUMERIC(18, 0),
    [TOTAL_COUNT] NUMERIC(18, 0)
);
```
