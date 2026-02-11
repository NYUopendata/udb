# ERD Cluster #52 — SBR_STIPEND

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_STIPEND_IMPLEMENTATION_EFFECT {
        int RPT_SEQ PK
        nvarchar_12 IMPLEMENTATION_EFFECT_KEY
        int IMPLEMENTATION_EFFECT_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_35 SUPPORT
        nvarchar_35 CONTRACT
        int ATTENDANCES
        int MONEY
        decimal_10_2 HOUR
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
| 1 | [SBR_STIPEND_IMPLEMENTATION_EFFECT](../tables/SBR_STIPEND_IMPLEMENTATION_EFFECT.md) | 15 |


