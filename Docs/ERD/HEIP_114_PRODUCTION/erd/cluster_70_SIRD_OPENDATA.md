# ERD Cluster #70 — SIRD_OPENDATA

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_OPENDATA_WEBSITE_LIST {
        int RPT_SEQ PK
        nvarchar_12 OPENDATA_WEBSITE_KEY
        int OPENDATA_WEBSITE_SERIAL_KEY
        int YEAR
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_25 CATEGORY
        nvarchar_250 WEB_ADDRESS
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
| 1 | [SIRD_OPENDATA_WEBSITE_LIST](../tables/SIRD_OPENDATA_WEBSITE_LIST.md) | 13 |


