# ERD Cluster #78 — SIRD_UNQUALIFIED

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_UNQUALIFIED_ACAD_DIRECTOR {
        int RPT_SEQ PK
        varchar_12 UNQUALIFIED_DIRECTOR_KEY
        int UNQUALIFIED_DIRECTOR_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_200 UNIT_NAME
        varchar_12 MANAGER_TYPE
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_200 COMMENT
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_UNQUALIFIED_ACAD_DIRECTOR](../tables/SIRD_UNQUALIFIED_ACAD_DIRECTOR.md) | 14 |


