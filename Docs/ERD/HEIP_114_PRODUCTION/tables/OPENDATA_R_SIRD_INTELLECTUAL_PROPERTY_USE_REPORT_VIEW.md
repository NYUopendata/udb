# OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW {
        int YEAR "NOT NULL"
        varchar_800 BUILD_TYPE_NAME
        varchar_80 BUILD_TYPE_ID
        varchar_800 UNIVERSITY_TYPE
        varchar_80 UNIVERSITY_TYPE_ID
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        decimal_18_0 Tech_Dollar
        decimal_18_0 Economic_Dollar
        decimal_18_0 Research_Total
        decimal_18_0 Other_Total
        decimal_18_0 Non_Total
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800),
    [BUILD_TYPE_ID] VARCHAR(80),
    [UNIVERSITY_TYPE] VARCHAR(800),
    [UNIVERSITY_TYPE_ID] VARCHAR(80),
    [UNIVERSITY_ID] NVARCHAR(12),
    [UNIVERSITY_NAME] NVARCHAR(80),
    [Tech_Dollar] DECIMAL(18, 0),
    [Economic_Dollar] DECIMAL(18, 0),
    [Research_Total] DECIMAL(18, 0),
    [Other_Total] DECIMAL(18, 0),
    [Non_Total] DECIMAL(18, 0),
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
