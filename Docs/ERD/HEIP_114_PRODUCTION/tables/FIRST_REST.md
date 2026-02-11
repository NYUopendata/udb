# FIRST_REST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    FIRST_REST {
        nvarchar_50 YEAR
        nvarchar_50 SEMSTER
        nvarchar_50 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        nvarchar_50 KIND
        nvarchar_50 DIS_ID
        nvarchar_150 DIS_NAME
        nvarchar_50 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_NAME
        numeric_18_0 COUNT
        numeric_18_0 STATIC_COUNT
        numeric_18_0 NEW_S_COUNT
        numeric_18_0 NEW_E_COUNT
        numeric_18_0 NEW_ST_COUNT
        numeric_18_0 NEW_W_COUNT
        numeric_18_0 NEW_P_COUNT
        numeric_18_0 NEW_B_COUNT
        numeric_18_0 NEW_O_COUNT
        numeric_18_0 TOTAL_S_COUNT
        numeric_18_0 TOTAL_E_COUNT
        numeric_18_0 TOTAL_ST_COUNT
        numeric_18_0 TOTAL_W_COUNT
        numeric_18_0 TOTAL_P_COUNT
        numeric_18_0 TOTAL_B_COUNT
        numeric_18_0 TOTAL_O_COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[FIRST_REST] (
    [YEAR] NVARCHAR(50),
    [SEMSTER] NVARCHAR(50),
    [UNIVERSITY_ID] NVARCHAR(50),
    [UNIVERSITY_NAME] NVARCHAR(150),
    [KIND] NVARCHAR(50),
    [DIS_ID] NVARCHAR(50),
    [DIS_NAME] NVARCHAR(150),
    [DEPARTMENT_ID] NVARCHAR(50),
    [DEPARTMENT_NAME] NVARCHAR(150),
    [COUNT] NUMERIC(18, 0),
    [STATIC_COUNT] NUMERIC(18, 0),
    [NEW_S_COUNT] NUMERIC(18, 0),
    [NEW_E_COUNT] NUMERIC(18, 0),
    [NEW_ST_COUNT] NUMERIC(18, 0),
    [NEW_W_COUNT] NUMERIC(18, 0),
    [NEW_P_COUNT] NUMERIC(18, 0),
    [NEW_B_COUNT] NUMERIC(18, 0),
    [NEW_O_COUNT] NUMERIC(18, 0),
    [TOTAL_S_COUNT] NUMERIC(18, 0),
    [TOTAL_E_COUNT] NUMERIC(18, 0),
    [TOTAL_ST_COUNT] NUMERIC(18, 0),
    [TOTAL_W_COUNT] NUMERIC(18, 0),
    [TOTAL_P_COUNT] NUMERIC(18, 0),
    [TOTAL_B_COUNT] NUMERIC(18, 0),
    [TOTAL_O_COUNT] NUMERIC(18, 0)
);
```
