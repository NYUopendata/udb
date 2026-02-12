# STUDENT6_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T11:10:55

## Table Schema

```mermaid
erDiagram
    STUDENT6_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_4 DID
    varchar_8 DID1
    varchar_12 DEPARTMENT_ID
    nvarchar_10 GRADE
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    nvarchar_10 D_7_COUNT
    int D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[STUDENT6_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [DID] VARCHAR(4),
    [DID1] VARCHAR(8),
    [DEPARTMENT_ID] VARCHAR(12),
    [GRADE] NVARCHAR(10),
    [DEP_DET_TYPE] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM] NVARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] NVARCHAR(12),
    [D_1_COUNT] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] NVARCHAR(80) NOT NULL,
    [D_5_COUNT] VARCHAR(100) NOT NULL,
    [D_6_COUNT] VARCHAR(40) NOT NULL,
    [D_7_COUNT] NVARCHAR(10),
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [D_11_COUNT] INT
);
```
