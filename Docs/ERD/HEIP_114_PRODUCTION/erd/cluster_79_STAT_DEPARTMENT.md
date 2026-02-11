# ERD Cluster #79 — STAT_DEPARTMENT

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS {
        int RPT_SEQ PK
        varchar_12 DEPARTMENT_REGISTRATION_KEY
        int DEPARTMENT_REGISTRATION_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 LEVEL
        varchar_12 DNS
        nvarchar_800 FEATURES
        nvarchar_800 WEB_SITE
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
| 1 | [STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS](../tables/STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS.md) | 22 |


