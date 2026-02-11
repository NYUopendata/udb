# OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        int Count
        decimal_38_2 Investment
        decimal_38_2 Feedback_Fund
        int category "NOT NULL"
        int Part_Time
        int Secondment
        int Undergraduate
        int Graduate
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [Count] INT,
    [Investment] DECIMAL(38, 2),
    [Feedback_Fund] DECIMAL(38, 2),
    [category] INT NOT NULL,
    [Part_Time] INT,
    [Secondment] INT,
    [Undergraduate] INT,
    [Graduate] INT,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
