# STUDENT11_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    STUDENT11_VIEW {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        varchar_30 FILTER1 "NOT NULL"
        varchar_4 DID
        varchar_8 DID1
        varchar_12 DEPARTMENT_ID
        varchar_12 DEP_DET_TYPE "NOT NULL"
        nvarchar_12 HEIP_EDU_SYSTEM "NOT NULL"
        nvarchar_12 HEIP_EDU_SYSTEM_NAME
        varchar_800 D_1_COUNT "NOT NULL"
        varchar_800 D_2_COUNT "NOT NULL"
        nvarchar_80 D_3_COUNT "NOT NULL"
        varchar_800 D_4_COUNT "NOT NULL"
        varchar_100 D_5_COUNT "NOT NULL"
        varchar_40 D_6_COUNT "NOT NULL"
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[STUDENT11_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [FILTER1] VARCHAR(30) NOT NULL,
    [DID] VARCHAR(4),
    [DID1] VARCHAR(8),
    [DEPARTMENT_ID] VARCHAR(12),
    [DEP_DET_TYPE] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM] NVARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] NVARCHAR(12),
    [D_1_COUNT] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] NVARCHAR(80) NOT NULL,
    [D_4_COUNT] VARCHAR(800) NOT NULL,
    [D_5_COUNT] VARCHAR(100) NOT NULL,
    [D_6_COUNT] VARCHAR(40) NOT NULL,
    [D_7_COUNT] INT,
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
