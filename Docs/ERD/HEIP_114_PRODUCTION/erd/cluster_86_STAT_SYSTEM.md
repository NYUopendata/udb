# ERD Cluster #86 — STAT_SYSTEM

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_SYSTEM_REGISTRATION_RATE_STATISTICS {
        int RPT_SEQ PK
        varchar_12 SYSTEM_REGISTRATION_KEY
        int SYSTEM_REGISTRATION_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 LEVEL
        varchar_12 DNS
        nvarchar_600 FEATURES
        nvarchar_400 WEB_SITE
        int NEW_STUDENT_ALLOWED_COUNT
        int KEEP_QUALIFICATION_COUNT
        int REGISTER_COUNT
        decimal_10_4 REGISTER_PERCENT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int FOREIGN_REGISTER_COUNT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [STAT_SYSTEM_REGISTRATION_RATE_STATISTICS](../tables/STAT_SYSTEM_REGISTRATION_RATE_STATISTICS.md) | 20 |


