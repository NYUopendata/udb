# SIRD_PART_TIME_TEACHER_HOURLY_FARE

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_PART_TIME_TEACHER_HOURLY_FARE {
        int RptSeq PK
        varchar_12 PartTimeTeacherHourlyFareKey "NOT NULL"
        int PartTimeTeacherHourlyFareSerialKey "NOT NULL"
        varchar_12 PeriodKey "NOT NULL"
        varchar_12 DataSource "NOT NULL"
        varchar_12 UniversityKey "NOT NULL"
        varchar_80 Timings "NOT NULL"
        varchar_1 SameAsPublicUniversity "NOT NULL"
        varchar_10 Date "NOT NULL"
        varchar_20 Rank "NOT NULL"
        int Salary "NOT NULL"
        varchar_1 HAVE_DATA "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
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
