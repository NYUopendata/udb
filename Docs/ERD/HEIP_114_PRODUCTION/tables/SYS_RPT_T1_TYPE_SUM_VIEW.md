# SYS_RPT_T1_TYPE_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_T1_TYPE_SUM_VIEW {
        varchar_12 RPT_KEY PK
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UNIVERSITY_KIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 UNIVERSITY_TYPE "NOT NULL"
        int FULL_A
        int FULL_B
        int FULL_C
        int FULL_D
        int FULL_E
        int FULL_G
        int FULL_F
        int PART_A
        int PART_B
        int PART_C
        int PART_D
        int PART_E
        int PART_G
        int PART_F
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_T1_TYPE_SUM_VIEW] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE] VARCHAR(12) NOT NULL,
    [FULL_A] INT,
    [FULL_B] INT,
    [FULL_C] INT,
    [FULL_D] INT,
    [FULL_E] INT,
    [FULL_G] INT,
    [FULL_F] INT,
    [PART_A] INT,
    [PART_B] INT,
    [PART_C] INT,
    [PART_D] INT,
    [PART_E] INT,
    [PART_G] INT,
    [PART_F] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_T1_TYPE_SUM_VIEW] PRIMARY KEY ([RPT_KEY])
);
```
