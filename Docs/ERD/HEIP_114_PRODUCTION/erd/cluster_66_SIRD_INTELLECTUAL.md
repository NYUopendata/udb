# ERD Cluster #66 — SIRD_INTELLECTUAL

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_INTELLECTUAL_PROPERTY_STATISTICS {
        int RPT_SEQ PK
        varchar_12 INTELLECTUAL_KEY
        int INTELLECTUAL_SERIAL_KEY
        varchar_12 DATA_SOURCE
        int YEAR
        varchar_12 UNIVERSITY_KEY
        varchar_12 ORGANIZE
        numeric_20_2 DOLLAR
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_50 KIND
        varchar_400 COMMENT
        varchar_100 REPRESENTATIVE_UNIT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_INTELLECTUAL_PROPERTY_STATISTICS](../tables/SIRD_INTELLECTUAL_PROPERTY_STATISTICS.md) | 16 |


