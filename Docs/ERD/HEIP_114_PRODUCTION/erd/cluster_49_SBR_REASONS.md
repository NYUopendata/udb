# ERD Cluster #49 — SBR_REASONS

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER {
        int RPT_SEQ PK
        nvarchar_12 REASONS_TO_NOT_REHIRE_KEY
        int REASONS_TO_NOT_REHIRE_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_1 QUALIFICATION
        nvarchar_50 REASON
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
| 1 | [SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER](../tables/SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER.md) | 13 |


