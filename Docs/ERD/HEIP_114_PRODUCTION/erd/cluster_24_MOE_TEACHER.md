# ERD Cluster #24 — MOE_TEACHER

> Tables: 4
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    MOE_TEACHER_AVG_SALARY {
        int RPT_SEQ PK
        varchar_12 NON_REGULAR_AVG_SALARY_KEY
        int NON_REGULAR_AVG_SALARY_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 OFFICIAL_POST
        varchar_35 TEACHER_KIND
        varchar_25 CONTRACT_RANK
        varchar_10 AVG_SALARY
        varchar_10 AVG_RATIO
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_TEACHER_AVG_SALARY_BAK_2019121711 {
        int RPT_SEQ
        varchar_12 NON_REGULAR_AVG_SALARY_KEY
        int NON_REGULAR_AVG_SALARY_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 OFFICIAL_POST
        varchar_35 TEACHER_KIND
        varchar_25 CONTRACT_RANK
        varchar_10 AVG_SALARY
        varchar_10 AVG_RATIO
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_TEACHER_AVG_SALARY_BAK_2019121712 {
        int RPT_SEQ
        varchar_12 NON_REGULAR_AVG_SALARY_KEY
        int NON_REGULAR_AVG_SALARY_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 OFFICIAL_POST
        varchar_35 TEACHER_KIND
        varchar_25 CONTRACT_RANK
        varchar_10 AVG_SALARY
        varchar_10 AVG_RATIO
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_TEACHER_AVG_SALARY_BAK_2019121716 {
        int RPT_SEQ
        varchar_12 NON_REGULAR_AVG_SALARY_KEY
        int NON_REGULAR_AVG_SALARY_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 OFFICIAL_POST
        varchar_35 TEACHER_KIND
        varchar_25 CONTRACT_RANK
        varchar_10 AVG_SALARY
        varchar_10 AVG_RATIO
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
| 1 | [MOE_TEACHER_AVG_SALARY](../tables/MOE_TEACHER_AVG_SALARY.md) | 16 |
| 2 | [MOE_TEACHER_AVG_SALARY_BAK_2019121711](../tables/MOE_TEACHER_AVG_SALARY_BAK_2019121711.md) | 16 |
| 3 | [MOE_TEACHER_AVG_SALARY_BAK_2019121712](../tables/MOE_TEACHER_AVG_SALARY_BAK_2019121712.md) | 16 |
| 4 | [MOE_TEACHER_AVG_SALARY_BAK_2019121716](../tables/MOE_TEACHER_AVG_SALARY_BAK_2019121716.md) | 16 |


