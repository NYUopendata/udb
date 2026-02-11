# ERD Cluster #61 — SIRD_DIRECTOR

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_DIRECTOR_AND_SUPERVISOR_LIST {
        int RPT_SEQ PK
        nvarchar_12 DIRECTOR_AND_SUPERVISOR_KEY
        int DIRECTOR_AND_SUPERVISOR_SERIAL_KEY
        nvarchar_12 YEAR
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_100 CORPORATE_NAME
        nvarchar_30 STATUS
        nvarchar_12 GENDER
        nvarchar_100 NAME
        nvarchar_3 PERIOD
        nvarchar_100 BEGIN_DATE
        nvarchar_100 END_DATE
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
| 1 | [SIRD_DIRECTOR_AND_SUPERVISOR_LIST](../tables/SIRD_DIRECTOR_AND_SUPERVISOR_LIST.md) | 18 |


