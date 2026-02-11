# OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_RESEARCH_BACK_PAY_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_RESEARCH_BACK_PAY_REPORT_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        varchar_2 Back_pay "NOT NULL"
        varchar_19 start_date "NOT NULL"
        varchar_19 last_date "NOT NULL"
        varchar_19 improvement_date "NOT NULL"
        varchar_400 reason "NOT NULL"
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        int seq "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_RESEARCH_BACK_PAY_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [Back_pay] VARCHAR(2) NOT NULL,
    [start_date] VARCHAR(19) NOT NULL,
    [last_date] VARCHAR(19) NOT NULL,
    [improvement_date] VARCHAR(19) NOT NULL,
    [reason] VARCHAR(400) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [seq] INT NOT NULL
);
```
