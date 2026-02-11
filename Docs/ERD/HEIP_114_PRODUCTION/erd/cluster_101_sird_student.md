# ERD Cluster #101 — sird_student

> Tables: 5
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    education_degree_list {
        int id PK
        int year
        nvarchar_150 degree_chinese_name
        nvarchar_150 degree_english_name
        nvarchar_50 degree_english_short_name
    }

    sird_regular_adjunct_teacher_ratio {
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

    sird_spin_out_and_cooperative_info {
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

    sird_student_internship_institution {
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

    sird_student_internship_situation {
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

    education_degree_list }o--|| sird_regular_adjunct_teacher_ratio : "id"
    education_degree_list }o--|| sird_spin_out_and_cooperative_info : "id"
    education_degree_list }o--|| sird_student_internship_institution : "id"
    education_degree_list }o--|| sird_student_internship_situation : "id"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [education_degree_list](../tables/education_degree_list.md) | 5 |
| 2 | [sird_regular_adjunct_teacher_ratio](../tables/sird_regular_adjunct_teacher_ratio.md) | 12 |
| 3 | [sird_spin_out_and_cooperative_info](../tables/sird_spin_out_and_cooperative_info.md) | 14 |
| 4 | [sird_student_internship_institution](../tables/sird_student_internship_institution.md) | 15 |
| 5 | [sird_student_internship_situation](../tables/sird_student_internship_situation.md) | 13 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| sird_regular_adjunct_teacher_ratio | id | education_degree_list | inferred_uk |
| sird_spin_out_and_cooperative_info | id | education_degree_list | inferred_uk |
| sird_student_internship_institution | id | education_degree_list | inferred_uk |
| sird_student_internship_situation | id | education_degree_list | inferred_uk |

