# SIRD_PART_TIME_TEACHER_HOURLY_FARE

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_PART_TIME_TEACHER_HOURLY_FARE {
    int RptSeq PK
    varchar_12 PartTimeTeacherHourlyFareKey
    int PartTimeTeacherHourlyFareSerialKey
    varchar_12 PeriodKey
    varchar_12 DataSource
    varchar_12 UniversityKey
    varchar_80 Timings
    varchar_1 SameAsPublicUniversity
    varchar_10 Date
    varchar_20 Rank
    int Salary
    varchar_1 HAVE_DATA
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_PART_TIME_TEACHER_HOURLY_FARE] (
    [RptSeq] INT NOT NULL,
    [PartTimeTeacherHourlyFareKey] VARCHAR(12) NOT NULL,
    [PartTimeTeacherHourlyFareSerialKey] INT NOT NULL,
    [PeriodKey] VARCHAR(12) NOT NULL,
    [DataSource] VARCHAR(12) NOT NULL,
    [UniversityKey] VARCHAR(12) NOT NULL,
    [Timings] VARCHAR(80) NOT NULL,
    [SameAsPublicUniversity] VARCHAR(1) NOT NULL,
    [Date] VARCHAR(10) NOT NULL,
    [Rank] VARCHAR(20) NOT NULL,
    [Salary] INT NOT NULL,
    [HAVE_DATA] VARCHAR(1) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SIRD_PART_TIME_TEACHER_HOURLY_FARE] PRIMARY KEY ([RptSeq])
);
```

