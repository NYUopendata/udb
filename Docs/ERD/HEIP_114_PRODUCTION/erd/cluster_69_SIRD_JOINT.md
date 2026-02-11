# ERD Cluster #69 — SIRD_JOINT

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS {
        int RPT_SEQ PK
        varchar_12 JOINT_DUAL_KEY
        int JOINT_DUAL_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_100 COLLEGE_NAME
        varchar_12 ISCED_ID
        varchar_12 EXTERNAL_DEPARTMENT_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 SYSTEM_ID
        varchar_12 AREA
        nvarchar_250 COOPERATION_NAME
        nvarchar_250 COOPERATION_E_NAME
        varchar_12 DEGREE
        varchar_12 GENDER
        int NATIVE_COUNT
        int OPPOSITE_COUNT
        int T_NATIVE_COUNT
        int T_OPPOSITE_COUNT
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
| 1 | [SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS](../tables/SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS.md) | 26 |


