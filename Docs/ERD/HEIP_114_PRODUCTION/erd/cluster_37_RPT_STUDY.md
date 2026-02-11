# ERD Cluster #37 — RPT_STUDY

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    RPT_STUDY_FOREIGN_LANGUAGE {
        int RPT_SEQ PK
        nvarchar_12 RPT_KEY
        int RPT_SERIAL_KEY
        nvarchar_12 FOREIGN_LANGUAGE_TEACHING_KEY
        nvarchar_50 NATIVE
        varchar_12 GENDER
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
| 1 | [RPT_STUDY_FOREIGN_LANGUAGE](../tables/RPT_STUDY_FOREIGN_LANGUAGE.md) | 12 |


