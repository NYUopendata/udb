# FIRST_LEAVE

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    FIRST_LEAVE {
        nvarchar_50 YEAR
        nvarchar_50 SEMSTER
        nvarchar_50 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        nvarchar_50 KIND
        nvarchar_50 DIS_ID
        nvarchar_50 DIS_NAME
        nvarchar_50 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_NAME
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
CREATE TABLE [dbo].[FIRST_LEAVE] (
    [YEAR] NVARCHAR(50),
    [SEMSTER] NVARCHAR(50),
    [UNIVERSITY_ID] NVARCHAR(50),
    [UNIVERSITY_NAME] NVARCHAR(150),
    [KIND] NVARCHAR(50),
    [DIS_ID] NVARCHAR(50),
    [DIS_NAME] NVARCHAR(50),
    [DEPARTMENT_ID] NVARCHAR(50),
    [DEPARTMENT_NAME] NVARCHAR(150),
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
