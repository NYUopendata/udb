# ERD Cluster #100 — SIRD_STUDENT

> Tables: 5
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    EDUCATION_DEGREE_LIST {
        int id PK
        int year
        nvarchar_150 degree_chinese_name
        nvarchar_150 degree_english_name
        nvarchar_50 degree_english_short_name
    }

    SIRD_REGULAR_ADJUNCT_TEACHER_RATIO {
        int rpt_seq PK
        int serial_number
        varchar_50 id
        varchar_25 data_source
        varchar_12 period_key
        varchar_25 university_key
        decimal_10_2 full_time_teacher_teaching_ratio
        decimal_10_2 part_time_teacher_teaching_ratio
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_SPIN_OUT_AND_COOPERATIVE_INFO {
        int rpt_seq PK
        int serial_number
        int year
        varchar_20 id
        varchar_12 data_source
        varchar_12 university_key
        int category
        int count
        decimal_15_2 investment
        decimal_15_2 feedback_fund
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_STUDENT_INTERNSHIP_INSTITUTION {
        int rpt_seq PK
        int serial_number
        varchar_70 id
        int year
        varchar_12 data_source
        varchar_12 university_key
        varchar_12 isced_id
        varchar_100 department_name
        varchar_12 school_system_id
        nvarchar_100 industry
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_STUDENT_INTERNSHIP_SITUATION {
        int rpt_seq PK
        int serial_number
        varchar_50 id
        int year
        varchar_12 data_source
        varchar_12 university_key
        varchar_12 isced_id
        nvarchar_150 department_name
        varchar_12 school_system_id
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    EDUCATION_DEGREE_LIST }o--|| SIRD_REGULAR_ADJUNCT_TEACHER_RATIO : "id"
    EDUCATION_DEGREE_LIST }o--|| SIRD_SPIN_OUT_AND_COOPERATIVE_INFO : "id"
    EDUCATION_DEGREE_LIST }o--|| SIRD_STUDENT_INTERNSHIP_INSTITUTION : "id"
    EDUCATION_DEGREE_LIST }o--|| SIRD_STUDENT_INTERNSHIP_SITUATION : "id"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [EDUCATION_DEGREE_LIST](../tables/EDUCATION_DEGREE_LIST.md) | 5 |
| 2 | [SIRD_REGULAR_ADJUNCT_TEACHER_RATIO](../tables/SIRD_REGULAR_ADJUNCT_TEACHER_RATIO.md) | 12 |
| 3 | [SIRD_SPIN_OUT_AND_COOPERATIVE_INFO](../tables/SIRD_SPIN_OUT_AND_COOPERATIVE_INFO.md) | 14 |
| 4 | [SIRD_STUDENT_INTERNSHIP_INSTITUTION](../tables/SIRD_STUDENT_INTERNSHIP_INSTITUTION.md) | 15 |
| 5 | [SIRD_STUDENT_INTERNSHIP_SITUATION](../tables/SIRD_STUDENT_INTERNSHIP_SITUATION.md) | 13 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SIRD_REGULAR_ADJUNCT_TEACHER_RATIO | id | EDUCATION_DEGREE_LIST | inferred_uk |
| SIRD_SPIN_OUT_AND_COOPERATIVE_INFO | id | EDUCATION_DEGREE_LIST | inferred_uk |
| SIRD_STUDENT_INTERNSHIP_INSTITUTION | id | EDUCATION_DEGREE_LIST | inferred_uk |
| SIRD_STUDENT_INTERNSHIP_SITUATION | id | EDUCATION_DEGREE_LIST | inferred_uk |

