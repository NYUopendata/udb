# ERD Cluster #72 — SIRD_RESEARCH

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_RESEARCH_AUTHORIZATION_STATISTICS {
        int RPT_SEQ PK
        varchar_12 RESEARCH_AUTH_KEY
        int RESEARCH_AUTH_SERIAL_KEY
        varchar_12 DATA_SOURCE
        int YEAR
        varchar_12 UNIVERSITY_KEY
        varchar_12 INVESTIGATE
        varchar_12 TYPE
        int COUNT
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
| 1 | [SIRD_RESEARCH_AUTHORIZATION_STATISTICS](../tables/SIRD_RESEARCH_AUTHORIZATION_STATISTICS.md) | 15 |


