# ERD Cluster #40 — SBR_AVG

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT {
        int RPT_SEQ PK
        nvarchar_12 AVG_MONTHLY_KEY
        int AVG_MONTHLY_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        int MONTH
        nvarchar_20 CONTRACT
        nvarchar_20 SALARY_LEVEL
        int COUNT
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT](../tables/SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT.md) | 14 |


