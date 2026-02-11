# OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        varchar_12 ISCED_ID "NOT NULL"
        varchar_100 ISCED_NAME "NOT NULL"
        nvarchar_12 HEIP_SYSTEM_ID "NOT NULL"
        nvarchar_12 HEIP_SYSTEM_NAME
        nvarchar_100 type "NOT NULL"
        int Count
        int Labor
        int Internship
        int Both
        int Neither
        int Salary
        int Scholarship
        int Allowance
        int Ntreatment
        varchar_12 UNIVERSITY_KEY
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [ISCED_ID] VARCHAR(12) NOT NULL,
    [ISCED_NAME] VARCHAR(100) NOT NULL,
    [HEIP_SYSTEM_ID] NVARCHAR(12) NOT NULL,
    [HEIP_SYSTEM_NAME] NVARCHAR(12),
    [type] NVARCHAR(100) NOT NULL,
    [Count] INT,
    [Labor] INT,
    [Internship] INT,
    [Both] INT,
    [Neither] INT,
    [Salary] INT,
    [Scholarship] INT,
    [Allowance] INT,
    [Ntreatment] INT,
    [UNIVERSITY_KEY] VARCHAR(12),
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
