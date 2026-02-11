# TECH_STUDENT8_TEST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    TECH_STUDENT8_TEST {
        int YEAR
        nvarchar_50 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        nvarchar_150 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_NAME
        nvarchar_50 SYSTEM_NAME
        nvarchar_50 AREA
        nvarchar_50 TYPE
        int ALL_MALE
        int ALL_FEMALE
        int PART_MALE
        int PART_FEMALE
        decimal_18_2 TIME
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TECH_STUDENT8_TEST] (
    [YEAR] INT,
    [UNIVERSITY_ID] NVARCHAR(50),
    [UNIVERSITY_NAME] NVARCHAR(150),
    [DEPARTMENT_ID] NVARCHAR(150),
    [DEPARTMENT_NAME] NVARCHAR(150),
    [SYSTEM_NAME] NVARCHAR(50),
    [AREA] NVARCHAR(50),
    [TYPE] NVARCHAR(50),
    [ALL_MALE] INT,
    [ALL_FEMALE] INT,
    [PART_MALE] INT,
    [PART_FEMALE] INT,
    [TIME] DECIMAL(18, 2)
);
```
