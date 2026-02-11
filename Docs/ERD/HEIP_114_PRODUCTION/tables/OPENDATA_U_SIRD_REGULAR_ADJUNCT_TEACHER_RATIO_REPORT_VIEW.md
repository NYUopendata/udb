# OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        int Full_Teacher_Required
        int Full_Teacher_Elective
        int Part_Teacher_Required
        int Part_Teacher_Elective
        decimal_15_2 Full_Ratio
        decimal_15_2 Part_Ratio
        varchar_1 ACTIVE "NOT NULL"
        int SORTING_CODE "NOT NULL"
        varchar_12 UNIVERSITY_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [Full_Teacher_Required] INT,
    [Full_Teacher_Elective] INT,
    [Part_Teacher_Required] INT,
    [Part_Teacher_Elective] INT,
    [Full_Ratio] DECIMAL(15, 2),
    [Part_Ratio] DECIMAL(15, 2),
    [ACTIVE] VARCHAR(1) NOT NULL,
    [SORTING_CODE] INT NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL
);
```
