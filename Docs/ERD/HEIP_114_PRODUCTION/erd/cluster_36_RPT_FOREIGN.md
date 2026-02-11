# ERD Cluster #36 — RPT_FOREIGN

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    RPT_FOREIGN_LANGUAGE_RESOURCE {
        int RPT_SEQ PK
        nvarchar_12 RPT_KEY
        int RPT_SERIAL_KEY
        nvarchar_12 FOREIGN_LANGUAGE_TEACHING_KEY
        nvarchar_12 REGULAR_TYPE
        int COUNT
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
| 1 | [RPT_FOREIGN_LANGUAGE_RESOURCE](../tables/RPT_FOREIGN_LANGUAGE_RESOURCE.md) | 11 |


