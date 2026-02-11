# ERD Cluster #66 — SIRD_INDUSTRY

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT {
        int RPT_SEQ PK
        varchar_12 RESEARCH_PROJECT_KEY
        int RESEARCH_PROJECT_SERIAL_KEY
        varchar_12 DATA_SOURCE
        int YEAR
        varchar_12 UNIVERSITY_KEY
        varchar_12 FUND_CATEGORY
        varchar_12 PROJECT_CATEGORY
        decimal_12_0 NT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_100 REPRESENTATIVE_UNIT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT](../tables/SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT.md) | 15 |


