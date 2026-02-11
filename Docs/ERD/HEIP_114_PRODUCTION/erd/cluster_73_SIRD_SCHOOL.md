# ERD Cluster #73 — SIRD_SCHOOL

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC {
        int RPT_SEQ PK
        nvarchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_300 TEACHING_UNIT_CHINESE_NAME
        varchar_50 ISCED_ID
        varchar_12 EDU_SYSTEM_ID
        varchar_100 TEACHING_LANGUAGE
        int DOMESTIC_STUDENT_MALE_COUNT
        int DOMESTIC_STUDENT_FEMALE_COUNT
        int FOREIGN_STUDENT_MALE_COUNT
        int FOREIGN_STUDENT_FEMALE_COUNT
        int FULL_TIME_TEACHER
        int PART_TIME_TEACHER
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        datetime TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS {
        int RPT_SEQ PK
        nvarchar_12 CHARGES_STANDARDS_KEY
        int CHARGES_STANDARDS_SERIAL_KEY
        varchar_12 YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 ISCED_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 SYSTEM_ID
        varchar_100 SCHOOL_FEES
        varchar_100 MISCELLANEOUS_FEES
        varchar_450 REMARK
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
| 1 | [SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC](../tables/SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_ONLY_PROGRAM_TEACHING_STASTIC.md) | 19 |
| 2 | [SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS](../tables/SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS.md) | 17 |


