# OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        varchar_12 ISCED_ID "NOT NULL"
        nvarchar_150 DEPARTMENT_NAME "NOT NULL"
        nvarchar_12 HEIP_SYSTEM_ID "NOT NULL"
        nvarchar_12 HEIP_SYSTEM_NAME
        int winder_internship_male
        int winder_internship_female
        decimal_38_2 winder_internship_hours
        int summer_internship_male
        int summer_internship_female
        decimal_38_2 summer_internship_hours
        int semester_internship_male
        int semester_internship_female
        decimal_38_2 semester_internship_hours
        int in_semester_internship_male
        int in_semester_internship_female
        decimal_38_2 in_semester_internship_hours
        int year_internship_male
        int year_internship_female
        decimal_38_2 year_internship_hours
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        int SORTING_CODE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW] (
    [YEAR] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [ISCED_ID] VARCHAR(12) NOT NULL,
    [DEPARTMENT_NAME] NVARCHAR(150) NOT NULL,
    [HEIP_SYSTEM_ID] NVARCHAR(12) NOT NULL,
    [HEIP_SYSTEM_NAME] NVARCHAR(12),
    [winder_internship_male] INT,
    [winder_internship_female] INT,
    [winder_internship_hours] DECIMAL(38, 2),
    [summer_internship_male] INT,
    [summer_internship_female] INT,
    [summer_internship_hours] DECIMAL(38, 2),
    [semester_internship_male] INT,
    [semester_internship_female] INT,
    [semester_internship_hours] DECIMAL(38, 2),
    [in_semester_internship_male] INT,
    [in_semester_internship_female] INT,
    [in_semester_internship_hours] DECIMAL(38, 2),
    [year_internship_male] INT,
    [year_internship_female] INT,
    [year_internship_hours] DECIMAL(38, 2),
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [SORTING_CODE] INT
);
```
