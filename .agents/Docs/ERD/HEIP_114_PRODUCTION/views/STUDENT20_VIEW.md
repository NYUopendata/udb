# STUDENT20_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T11:10:55

## Table Schema

```mermaid
erDiagram
    STUDENT20_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    int D_4_COUNT
    int D_5_COUNT
    int D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    varchar_1 ACTIVE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[STUDENT20_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [D_1_COUNT] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] NVARCHAR(80) NOT NULL,
    [D_4_COUNT] INT,
    [D_5_COUNT] INT,
    [D_6_COUNT] INT,
    [D_7_COUNT] INT,
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
