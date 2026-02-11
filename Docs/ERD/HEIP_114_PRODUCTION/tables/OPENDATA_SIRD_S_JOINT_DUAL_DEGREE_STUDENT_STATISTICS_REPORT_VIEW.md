# OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        varchar_12 AREA "NOT NULL"
        varchar_3 AREA_ID "NOT NULL"
        varchar_12 ISCED_ID "NOT NULL"
        varchar_100 ISCED_NAME "NOT NULL"
        nvarchar_12 HEIP_SYSTEM_ID
        nvarchar_12 HEIP_SYSTEM_NAME
        int SORTING_CODE
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        int Study_Student
        int S1_COUNT "NOT NULL"
        int L_SubTotal
        int L_Male
        int L_Female
        int F_SubTotal
        int F_Male
        int F_Female
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_SIRD_S_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [AREA] VARCHAR(12) NOT NULL,
    [AREA_ID] VARCHAR(3) NOT NULL,
    [ISCED_ID] VARCHAR(12) NOT NULL,
    [ISCED_NAME] VARCHAR(100) NOT NULL,
    [HEIP_SYSTEM_ID] NVARCHAR(12),
    [HEIP_SYSTEM_NAME] NVARCHAR(12),
    [SORTING_CODE] INT,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [Study_Student] INT,
    [S1_COUNT] INT NOT NULL,
    [L_SubTotal] INT,
    [L_Male] INT,
    [L_Female] INT,
    [F_SubTotal] INT,
    [F_Male] INT,
    [F_Female] INT
);
```
