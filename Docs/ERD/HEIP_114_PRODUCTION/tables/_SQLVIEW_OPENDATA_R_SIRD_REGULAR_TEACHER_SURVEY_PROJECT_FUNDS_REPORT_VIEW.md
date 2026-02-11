# _SQLVIEW_OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    _SQLVIEW_OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW {
        int YEAR "NOT NULL"
        varchar_800 BUILD_TYPE
        varchar_800 UNIVERSITY_TYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        varchar_80 UNIVERSITY_TYPE_ID
        varchar_80 BUILD_TYPE_ID
        int Teacher_Count
        numeric_38_0 Detials_Total
        numeric_38_0 Gov_Total
        numeric_38_0 Ent_Total
        numeric_38_0 Other_Total
        numeric_38_0 Sch_Dollar
        decimal_18_2 Geo_Each_Teacher
        decimal_18_2 S_Each_Teacher
        varchar_1 ACTIVE "NOT NULL"
        varchar_12 UNIVERSITY_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[_SQLVIEW_OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE] VARCHAR(800),
    [UNIVERSITY_TYPE] VARCHAR(800),
    [UNIVERSITY_ID] NVARCHAR(12),
    [UNIVERSITY_NAME] NVARCHAR(80),
    [UNIVERSITY_TYPE_ID] VARCHAR(80),
    [BUILD_TYPE_ID] VARCHAR(80),
    [Teacher_Count] INT,
    [Detials_Total] NUMERIC(38, 0),
    [Gov_Total] NUMERIC(38, 0),
    [Ent_Total] NUMERIC(38, 0),
    [Other_Total] NUMERIC(38, 0),
    [Sch_Dollar] NUMERIC(38, 0),
    [Geo_Each_Teacher] DECIMAL(18, 2),
    [S_Each_Teacher] DECIMAL(18, 2),
    [ACTIVE] VARCHAR(1) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL
);
```
