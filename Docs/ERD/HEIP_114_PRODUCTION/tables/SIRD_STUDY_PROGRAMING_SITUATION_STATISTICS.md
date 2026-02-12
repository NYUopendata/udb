# SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS {
    int RptSeq PK
    varchar_12 StudyProgramingKey PK
    int StudyProgramingSerialKey
    varchar_12 PeriodKey
    varchar_12 DataSource
    varchar_12 UniversityKey
    varchar_12 DepartmentId
    varchar_100 DepartmentName
    varchar_12 EduSystemId
    varchar_15 DataItem
    int Count
    varchar_1 HAVE_DATA
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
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

