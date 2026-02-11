# TEST1

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    TEST1 {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        varchar_800 UNIVERSITY_KIND "NOT NULL"
        varchar_800 UNIVERSITY_TYPE "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        varchar_100 DEPARTMENT_KEY "NOT NULL"
        nvarchar_12 HEIP_EDU_SYSTEM_NAME
        int GRADE
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TEST1] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_KIND] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE] VARCHAR(800) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [DEPARTMENT_KEY] VARCHAR(100) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] NVARCHAR(12),
    [GRADE] INT,
    [GENDER] VARCHAR(40),
    [COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
