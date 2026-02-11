# OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW_NEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW_NEW {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_12 ISCED_ID
        varchar_40 GENDER_ID "NOT NULL"
        nvarchar_12 HEIP_SYSTEM_ID "NOT NULL"
        varchar_4 BUILD_TYPE_NAME "NOT NULL"
        varchar_12 UNIVERSITY_TYPE_NAME
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        varchar_100 ISCED_NAME "NOT NULL"
        varchar_2 GENDER_NAME "NOT NULL"
        nvarchar_12 HEIP_SYSTEM_NAME
        int COUNT
        int TOTAL
        int S_TOTAL
        int STU_SUBTOTAL
        int SCH_SUBTOTAL
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        varchar_30 D_26_COUNT
        varchar_30 D_27_COUNT
        varchar_30 D_28_COUNT
        varchar_30 D_29_COUNT
        varchar_30 D_30_COUNT
        varchar_30 D_31_COUNT
        varchar_30 D_38_COUNT
        int INJURIES
        int ECONOMY
        int STUDIES
        int INCLINATION
        int WORK
        int PREGNANT
        int PARENTAL
        int OTHER
        varchar_30 CONSCRIPT
        varchar_30 ABROAD
        varchar_30 DISSERTATION
        varchar_30 ADAPT
        varchar_30 FAMILY
        varchar_30 EXAM
        varchar_30 OVERDUE
        int EXPECT
        int ENVIRONMENT
        int VIOLATE
        int STU_OTHER
        int SCH_OTHER
        varchar_1 ACTIVE "NOT NULL"
        int SORTING_CODE
        varchar_12 UNIVERSITY_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW_NEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [ISCED_ID] VARCHAR(12),
    [GENDER_ID] VARCHAR(40) NOT NULL,
    [HEIP_SYSTEM_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(4) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(12),
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [ISCED_NAME] VARCHAR(100) NOT NULL,
    [GENDER_NAME] VARCHAR(2) NOT NULL,
    [HEIP_SYSTEM_NAME] NVARCHAR(12),
    [COUNT] INT,
    [TOTAL] INT,
    [S_TOTAL] INT,
    [STU_SUBTOTAL] INT,
    [SCH_SUBTOTAL] INT,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [D_11_COUNT] INT,
    [D_12_COUNT] INT,
    [D_13_COUNT] INT,
    [D_14_COUNT] INT,
    [D_15_COUNT] INT,
    [D_16_COUNT] INT,
    [D_26_COUNT] VARCHAR(30),
    [D_27_COUNT] VARCHAR(30),
    [D_28_COUNT] VARCHAR(30),
    [D_29_COUNT] VARCHAR(30),
    [D_30_COUNT] VARCHAR(30),
    [D_31_COUNT] VARCHAR(30),
    [D_38_COUNT] VARCHAR(30),
    [INJURIES] INT,
    [ECONOMY] INT,
    [STUDIES] INT,
    [INCLINATION] INT,
    [WORK] INT,
    [PREGNANT] INT,
    [PARENTAL] INT,
    [OTHER] INT,
    [CONSCRIPT] VARCHAR(30),
    [ABROAD] VARCHAR(30),
    [DISSERTATION] VARCHAR(30),
    [ADAPT] VARCHAR(30),
    [FAMILY] VARCHAR(30),
    [EXAM] VARCHAR(30),
    [OVERDUE] VARCHAR(30),
    [EXPECT] INT,
    [ENVIRONMENT] INT,
    [VIOLATE] INT,
    [STU_OTHER] INT,
    [SCH_OTHER] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [SORTING_CODE] INT,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL
);
```
