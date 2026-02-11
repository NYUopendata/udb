# ERD Cluster #49 — SBR_PART

> Tables: 3
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE {
        int RPT_SEQ PK
        varchar_12 ASSISTANT_EXPENDITURE_KEY
        int ASSISTANT_EXPENDITURE_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 POSITION
        varchar_12 CONTRACT
        varchar_12 IDENTITY_STATUS
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE {
        int RPT_SEQ PK
        varchar_12 EXPENDITURE_SOURCE_KEY PK
        int EXPENDITURE_SOURCE_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_50 SOURCE_OF_FUNDING
        int SUM
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SBR_PART_TIME_ASSISTANT_INSURANCE {
        int RPT_SEQ PK
        varchar_12 ASSISTANT_INSURANCE_KEY
        int ASSISTANT_INSURANCE_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 POSITION
        varchar_12 INSURANCE
        int EXPENSE
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE](../tables/SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE.md) | 14 |
| 2 | [SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE](../tables/SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE.md) | 12 |
| 3 | [SBR_PART_TIME_ASSISTANT_INSURANCE](../tables/SBR_PART_TIME_ASSISTANT_INSURANCE.md) | 13 |


