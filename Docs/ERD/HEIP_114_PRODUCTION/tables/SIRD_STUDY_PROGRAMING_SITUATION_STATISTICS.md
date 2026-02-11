# SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS {
        int RptSeq PK
        varchar_12 StudyProgramingKey PK
        int StudyProgramingSerialKey "NOT NULL"
        varchar_12 PeriodKey "NOT NULL"
        varchar_12 DataSource "NOT NULL"
        varchar_12 UniversityKey "NOT NULL"
        varchar_12 DepartmentId "NOT NULL"
        varchar_100 DepartmentName "NOT NULL"
        varchar_12 EduSystemId "NOT NULL"
        varchar_15 DataItem "NOT NULL"
        int Count
        varchar_1 HAVE_DATA "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS] (
    [RptSeq] INT NOT NULL,
    [StudyProgramingKey] VARCHAR(12) NOT NULL,
    [StudyProgramingSerialKey] INT NOT NULL,
    [PeriodKey] VARCHAR(12) NOT NULL,
    [DataSource] VARCHAR(12) NOT NULL,
    [UniversityKey] VARCHAR(12) NOT NULL,
    [DepartmentId] VARCHAR(12) NOT NULL,
    [DepartmentName] VARCHAR(100) NOT NULL,
    [EduSystemId] VARCHAR(12) NOT NULL,
    [DataItem] VARCHAR(15) NOT NULL,
    [Count] INT,
    [HAVE_DATA] VARCHAR(1) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS] PRIMARY KEY ([RptSeq], [StudyProgramingKey])
);
```
