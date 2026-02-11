# ERD Cluster #25 — MOE_TUITION

> Tables: 3
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION {
        int RPT_SEQ PK
        varchar_12 FEES_EXEMPTION_KEY PK
        int FEES_EXEMPTION_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_50 KIND
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_TUITION_FEE_STANDARD {
        int RPT_SEQ PK
        varchar_12 TUITION_FEE_STANDARD_KEY
        int TUITION_FEE_STANDARD_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_50 CLASSIFICATION
        varchar_50 FEE
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_TUITION_REMISSION {
        int RPT_SEQ PK
        varchar_12 TUITION_REMISSION_KEY PK
        int TUITION_REMISSION_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_100 KIND
        varchar_12 TYPE
        varchar_12 GENDER
        int COUNT
        int DOLLAR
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
| 1 | [MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION](../tables/MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION.md) | 13 |
| 2 | [MOE_TUITION_FEE_STANDARD](../tables/MOE_TUITION_FEE_STANDARD.md) | 13 |
| 3 | [MOE_TUITION_REMISSION](../tables/MOE_TUITION_REMISSION.md) | 16 |


