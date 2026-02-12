# _SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T11:10:55

## Table Schema

```mermaid
erDiagram
    _SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW {
    int Year
    nvarchar_12 University_ID
    varchar_800 University_Kind
    varchar_800 University_Type
    nvarchar_80 University_Name
    varchar_12 Department_ID
    varchar_100 Department_Name
    nvarchar_12 System_Name
    varchar_800 Gender
    varchar_80 Gender_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 HEIP_SYSTEM_ID
    int Factor1
    int Factor2
    int Factor3
    int Factor4
    int Factor5
    int Factor6
    int Factor7
    varchar_30 Factor8
    int Factor_count
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[_SQLVIEW_OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW] (
    [Year] INT NOT NULL,
    [University_ID] NVARCHAR(12) NOT NULL,
    [University_Kind] VARCHAR(800) NOT NULL,
    [University_Type] VARCHAR(800) NOT NULL,
    [University_Name] NVARCHAR(80) NOT NULL,
    [Department_ID] VARCHAR(12) NOT NULL,
    [Department_Name] VARCHAR(100) NOT NULL,
    [System_Name] NVARCHAR(12),
    [Gender] VARCHAR(800) NOT NULL,
    [Gender_ID] VARCHAR(80) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [HEIP_SYSTEM_ID] NVARCHAR(12) NOT NULL,
    [Factor1] INT,
    [Factor2] INT,
    [Factor3] INT,
    [Factor4] INT,
    [Factor5] INT,
    [Factor6] INT,
    [Factor7] INT,
    [Factor8] VARCHAR(30),
    [Factor_count] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [SORTING_CODE] INT,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL
);
```
