# OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        int Fired_Major_Total
        int Fired_Major_Y
        int Fired_Major_N
        int Rehired_Major_Total
        int Rehired_Major_Y
        int Rehired_Major_N
        int New_Major_Total
        int New_Major_Y
        int New_Major_N
        int HireTotal
        int HireTotal_Y
        int HireTotal_N
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [Fired_Major_Total] INT,
    [Fired_Major_Y] INT,
    [Fired_Major_N] INT,
    [Rehired_Major_Total] INT,
    [Rehired_Major_Y] INT,
    [Rehired_Major_N] INT,
    [New_Major_Total] INT,
    [New_Major_Y] INT,
    [New_Major_N] INT,
    [HireTotal] INT,
    [HireTotal_Y] INT,
    [HireTotal_N] INT,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
