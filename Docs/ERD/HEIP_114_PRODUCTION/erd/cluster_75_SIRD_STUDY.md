# ERD Cluster #75 — SIRD_STUDY

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_STUDY_SITUATION_STATISTICS {
        int RPT_SEQ PK
        varchar_12 STUDY_SITUATION_KEY
        int STUDY_SITUATION_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 ISCED_ID
        varchar_12 EXTERNAL_DEPARTMENT_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 SYSTEM_ID
        varchar_30 STUDEY_KIND
        varchar_30 GENDER
        int COUNT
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
| 1 | [SIRD_STUDY_SITUATION_STATISTICS](../tables/SIRD_STUDY_SITUATION_STATISTICS.md) | 19 |


