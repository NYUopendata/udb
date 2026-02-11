# ERD Cluster #88 — STAT_UNIVERSITY

> Tables: 8
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_UNIVERSITY_AREA_OF_LAND {
        int RPT_SEQ PK
        varchar_12 LAND_KEY
        int LAND_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 COUNTY_ID
        varchar_100 ARCHITECTRUE_TYPE
        decimal_10_2 AREA
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS {
        int RPT_SEQ PK
        varchar_12 DROP_OUT_KEY
        int DROP_OUT_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 LEVEL
        varchar_12 DNS
        varchar_12 FACTOR
        nvarchar_12 IDENTITY_STATUS
        varchar_40 GENDER
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_35 DROPOUT_STATUS
    }

    STAT_UNIVERSITY_LIBEARY {
        int RPT_SEQ PK
        varchar_12 UNIVERSITY_LIBEARY_KEY
        int UNIVERSITY_LIBEARY_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_100 MIDEA
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    STAT_UNIVERSITY_LIBEARY_AVG_FEE {
        int RPT_SEQ PK
        varchar_12 LIBEARY_AVG_FEE_KEY
        int LIBEARY_AVG_FEE_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        numeric_18_0 CURRENT_BOOK_FEE
        int CURRENT_STUDENT_COUNT
        numeric_18_0 CURRENT_STUDENT_AVG_FEE
        numeric_18_0 NEARLY_1_BOOK_FEE
        int NEARLY_1_STUDENT_COUNT
        numeric_18_0 NEARLY_1_STUDENT_AVG_FEE
        numeric_18_0 NEARLY_2_BOOK_FEE
        int NEARLY_2_STUDENT_COUNT
        numeric_18_0 NEARLY_2_STUDENT_AVG_FEE
        numeric_18_0 NEARLY_3_BOOK_FEE
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS {
        int RPT_SEQ PK
        varchar_12 UNIVERSITY_REGISTRATION_KEY
        int UNIVERSITY_REGISTRATION_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        nvarchar_800 FEATURES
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

    STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS {
        int RPT_SEQ PK
        varchar_12 SUSPEND_KEY
        int SUSPEND_SERIAL_KEY
        varchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 LEVEL
        varchar_12 DNS
        varchar_12 TERM
        varchar_12 FACTOR
        nvarchar_12 IDENTITY_STATUS
        varchar_40 GENDER
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_35 SUSPEND_STATUS
    }

    STAT_UNIVERSITY_TEACHER_STATISTICS {
        int RPT_SEQ PK
        varchar_12 STAT_TEACHER_KEY
        int STAT_TEACHER_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 REGULAR
        varchar_20 CONTRACT_RANK
        varchar_10 GENDER
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    STAT_UNIVERSITY_TEACHER_STUDENT_RATIO {
        int RPT_SEQ PK
        varchar_12 TEACHER_STUDENT_RATIO_KEY
        int TEACHER_STUDENT_RATIO_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        int STUDENT_COUNT
        int TEACHER_COUNT
        decimal_10_2 RATIO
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
| 1 | [STAT_UNIVERSITY_AREA_OF_LAND](../tables/STAT_UNIVERSITY_AREA_OF_LAND.md) | 14 |
| 2 | [STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS](../tables/STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS.md) | 18 |
| 3 | [STAT_UNIVERSITY_LIBEARY](../tables/STAT_UNIVERSITY_LIBEARY.md) | 13 |
| 4 | [STAT_UNIVERSITY_LIBEARY_AVG_FEE](../tables/STAT_UNIVERSITY_LIBEARY_AVG_FEE.md) | 21 |
| 5 | [STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS](../tables/STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS.md) | 17 |
| 6 | [STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS](../tables/STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS.md) | 19 |
| 7 | [STAT_UNIVERSITY_TEACHER_STATISTICS](../tables/STAT_UNIVERSITY_TEACHER_STATISTICS.md) | 15 |
| 8 | [STAT_UNIVERSITY_TEACHER_STUDENT_RATIO](../tables/STAT_UNIVERSITY_TEACHER_STUDENT_RATIO.md) | 14 |


