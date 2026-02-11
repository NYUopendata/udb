# SYS_RPT_TEACHER_QUERY

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T11:25:22

## Table Schema

```mermaid
erDiagram
    SYS_RPT_TEACHER_QUERY {
        nvarchar_12 TEACHER_QUERY_KEY PK
        int TEACHER_QUERY_SERIAL_KEY PK
        int YEAR
        nvarchar_12 UKIND
        nvarchar_12 UTYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_20 UNIVERSITY_KIND
        nvarchar_20 UNIVERSITY_TYPE
        nvarchar_100 UNIVERSITY_NAME
        nvarchar_6 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        nvarchar_12 TEACHER_KEY
        nvarchar_100 TEACHER_NAME
        nvarchar_8 REGULAR
        nvarchar_8 POSITION
        nvarchar_20 TRANSFER
        nvarchar_8 RANKNO
        nvarchar_20 RANK
        nvarchar_250 EXPERTISE
        nvarchar_200 WEB_ADDRESS
        nvarchar_20 IMPORT_TYPE
        nvarchar_1 CHECK_STATUS
        nvarchar_1 ACTIVE "NOT NULL"
        nvarchar_19 TRX_DATE "NOT NULL"
        nvarchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
        varchar_10 isced_id
        nvarchar_12 university_key
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_TEACHER_QUERY] (
    [TEACHER_QUERY_KEY] NVARCHAR(12) NOT NULL,
    [TEACHER_QUERY_SERIAL_KEY] INT NOT NULL,
    [YEAR] INT,
    [UKIND] NVARCHAR(12),
    [UTYPE] NVARCHAR(12),
    [UNIVERSITY_ID] NVARCHAR(12),
    [UNIVERSITY_KIND] NVARCHAR(20),
    [UNIVERSITY_TYPE] NVARCHAR(20),
    [UNIVERSITY_NAME] NVARCHAR(100),
    [DEPARTMENT_ID] NVARCHAR(6),
    [DEPARTMENT_NAME] NVARCHAR(200),
    [TEACHER_KEY] NVARCHAR(12),
    [TEACHER_NAME] NVARCHAR(100),
    [REGULAR] NVARCHAR(8),
    [POSITION] NVARCHAR(8),
    [TRANSFER] NVARCHAR(20),
    [RANKNO] NVARCHAR(8),
    [RANK] NVARCHAR(20),
    [EXPERTISE] NVARCHAR(250),
    [WEB_ADDRESS] NVARCHAR(200),
    [IMPORT_TYPE] NVARCHAR(20),
    [CHECK_STATUS] NVARCHAR(1),
    [ACTIVE] NVARCHAR(1) NOT NULL,
    [TRX_DATE] NVARCHAR(19) NOT NULL,
    [TRX_USER_KEY] NVARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [isced_id] VARCHAR(10),
    [university_key] NVARCHAR(12),
    CONSTRAINT [PK_SYS_RPT_TEACHER_QUERY] PRIMARY KEY ([TEACHER_QUERY_KEY], [TEACHER_QUERY_SERIAL_KEY])
);
```
