# STUDENT21_DETAIL_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    STUDENT21_DETAIL_VIEW {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        varchar_4 DID
        varchar_8 DID1
        varchar_12 DEPARTMENT_ID "NOT NULL"
        varchar_12 STATIC_DNS "NOT NULL"
        nvarchar_1 STATIC_LV
        varchar_800 D_1_COUNT "NOT NULL"
        varchar_800 D_2_COUNT "NOT NULL"
        nvarchar_80 D_3_COUNT "NOT NULL"
        varchar_200 D_5_COUNT "NOT NULL"
        varchar_800 D_4_COUNT
        varchar_800 D_6_COUNT "NOT NULL"
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[STUDENT21_DETAIL_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [DID] VARCHAR(4),
    [DID1] VARCHAR(8),
    [DEPARTMENT_ID] VARCHAR(12) NOT NULL,
    [STATIC_DNS] VARCHAR(12) NOT NULL,
    [STATIC_LV] NVARCHAR(1),
    [D_1_COUNT] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] NVARCHAR(80) NOT NULL,
    [D_5_COUNT] VARCHAR(200) NOT NULL,
    [D_4_COUNT] VARCHAR(800),
    [D_6_COUNT] VARCHAR(800) NOT NULL,
    [D_7_COUNT] INT,
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [D_11_COUNT] INT,
    [D_12_COUNT] INT,
    [D_13_COUNT] INT,
    [D_14_COUNT] INT,
    [D_15_COUNT] INT
);
```
