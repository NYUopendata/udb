# OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        varchar_12 ISCED_ID "NOT NULL"
        varchar_150 ISCED_NAME "NOT NULL"
        varchar_8 Rank "NOT NULL"
        decimal_38_2 total
        decimal_38_2 Exe_Plan
        decimal_38_2 Advisor
        decimal_38_2 Lecturer
        decimal_38_2 Teaching
        decimal_38_2 Class
        decimal_38_2 Apply
        decimal_38_2 Seconded
        decimal_38_2 Other
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [ISCED_ID] VARCHAR(12) NOT NULL,
    [ISCED_NAME] VARCHAR(150) NOT NULL,
    [Rank] VARCHAR(8) NOT NULL,
    [total] DECIMAL(38, 2),
    [Exe_Plan] DECIMAL(38, 2),
    [Advisor] DECIMAL(38, 2),
    [Lecturer] DECIMAL(38, 2),
    [Teaching] DECIMAL(38, 2),
    [Class] DECIMAL(38, 2),
    [Apply] DECIMAL(38, 2),
    [Seconded] DECIMAL(38, 2),
    [Other] DECIMAL(38, 2),
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
