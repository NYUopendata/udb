# TECH_REST_DISC_TOTAL

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    TECH_REST_DISC_TOTAL {
        nchar_10 YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 KIND
        nvarchar_50 AREA_ID
        nvarchar_50 AREA_NAME
        nvarchar_50 DISCIPLINE_ID
        nvarchar_50 DISCIPLINE_NAME
        nvarchar_50 SYSTEM_NAME
        numeric_18_2 COUNT
        numeric_18_2 STATIC_COUNT
        numeric_18_2 NEW_S_COUNT
        numeric_18_2 NEW_E_COUNT
        numeric_18_2 NEW_ST_COUNT
        numeric_18_2 NEW_W_COUNT
        numeric_18_2 NEW_P_COUNT
        numeric_18_2 NEW_B_COUNT
        numeric_18_2 NEW_O_COUNT
        numeric_18_2 TOTAL_S_COUNT
        numeric_18_2 TOTAL_E_COUNT
        numeric_18_2 TOTAL_ST_COUNT
        numeric_18_2 TOTAL_W_COUNT
        numeric_18_2 TOTAL_P_COUNT
        numeric_18_2 TOTAL_B_COUNT
        numeric_18_2 TOTAL_O_COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TECH_REST_DISC_TOTAL] (
    [YEAR] NCHAR(10),
    [SEMESTER] NVARCHAR(50),
    [KIND] NVARCHAR(50),
    [AREA_ID] NVARCHAR(50),
    [AREA_NAME] NVARCHAR(50),
    [DISCIPLINE_ID] NVARCHAR(50),
    [DISCIPLINE_NAME] NVARCHAR(50),
    [SYSTEM_NAME] NVARCHAR(50),
    [COUNT] NUMERIC(18, 2),
    [STATIC_COUNT] NUMERIC(18, 2),
    [NEW_S_COUNT] NUMERIC(18, 2),
    [NEW_E_COUNT] NUMERIC(18, 2),
    [NEW_ST_COUNT] NUMERIC(18, 2),
    [NEW_W_COUNT] NUMERIC(18, 2),
    [NEW_P_COUNT] NUMERIC(18, 2),
    [NEW_B_COUNT] NUMERIC(18, 2),
    [NEW_O_COUNT] NUMERIC(18, 2),
    [TOTAL_S_COUNT] NUMERIC(18, 2),
    [TOTAL_E_COUNT] NUMERIC(18, 2),
    [TOTAL_ST_COUNT] NUMERIC(18, 2),
    [TOTAL_W_COUNT] NUMERIC(18, 2),
    [TOTAL_P_COUNT] NUMERIC(18, 2),
    [TOTAL_B_COUNT] NUMERIC(18, 2),
    [TOTAL_O_COUNT] NUMERIC(18, 2)
);
```
