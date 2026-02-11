# ERD Cluster #53 — SBR_UNIVERSITY

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_UNIVERSITY_FUNDS_MANAGEMENT_COMMITTEE {
        int RPT_SEQ PK
        nvarchar_12 FUNDS_MANAGEMENT_KEY
        int FUNDS_MANAGEMENT_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_50 DEPUTY
        int PERIOD
        nvarchar_12 GENDER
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
| 1 | [SBR_UNIVERSITY_FUNDS_MANAGEMENT_COMMITTEE](../tables/SBR_UNIVERSITY_FUNDS_MANAGEMENT_COMMITTEE.md) | 14 |


