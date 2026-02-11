# ERD Cluster #46 — SBR_GENDER

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_GENDER_EQUITY_EDUCATION_COMMITTEE {
        int RPT_SEQ PK
        nvarchar_12 GENDER_EQUITY_KEY PK
        int GENDER_EQUITY_SERIAL_KEY PK
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_50 METHODS_OF_HIRE
        varchar_25 DEPUTY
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
| 1 | [SBR_GENDER_EQUITY_EDUCATION_COMMITTEE](../tables/SBR_GENDER_EQUITY_EDUCATION_COMMITTEE.md) | 15 |


