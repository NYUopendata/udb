# OPENDATA_T_SIRD_UNIVERSITY_NOT_RE_EMPLOYMENT_REASON_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_NOT_RE_EMPLOYMENT_REASON_REPORT_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        int Total
        int Oneplan
        int Need
        int Mismatch
        int Change_teacher
        int Change_other
        int Comment
        int Cam_Pos
        int Desire
        int Satisfy
        int Student
        int Oth_Pos
        int Agree
        int Coo_Time
        int Healthy
        int Career
        int Review
        int Deadly
        int Other
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        int seq "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_T_SIRD_UNIVERSITY_NOT_RE_EMPLOYMENT_REASON_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [Total] INT,
    [Oneplan] INT,
    [Need] INT,
    [Mismatch] INT,
    [Change_teacher] INT,
    [Change_other] INT,
    [Comment] INT,
    [Cam_Pos] INT,
    [Desire] INT,
    [Satisfy] INT,
    [Student] INT,
    [Oth_Pos] INT,
    [Agree] INT,
    [Coo_Time] INT,
    [Healthy] INT,
    [Career] INT,
    [Review] INT,
    [Deadly] INT,
    [Other] INT,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [seq] INT NOT NULL
);
```
