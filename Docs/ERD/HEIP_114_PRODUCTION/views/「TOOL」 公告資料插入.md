# 「TOOL」 公告資料插入

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T10:33:04

## Table Schema

```mermaid
erDiagram
    「TOOL」 公告資料插入 {
    int Code
    varchar_12 NOTICE_KEY
    int NOTICE_SERIAL_KEY
    nvarchar_200 NOTICE_TITLE
    nvarchar_200 CONTENT_TITLE
    nvarchar_600 NOTICE_CONTENT
    nvarchar_600 REGARDS
    nvarchar_600 UNIT
    nvarchar_12 NOTICE_GROUP
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
    varchar_200 FILE_NAME
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[「TOOL」 公告資料插入] (
    [Code] INT NOT NULL,
    [NOTICE_KEY] VARCHAR(12) NOT NULL,
    [NOTICE_SERIAL_KEY] INT NOT NULL,
    [NOTICE_TITLE] NVARCHAR(200) NOT NULL,
    [CONTENT_TITLE] NVARCHAR(200),
    [NOTICE_CONTENT] NVARCHAR(600),
    [REGARDS] NVARCHAR(600),
    [UNIT] NVARCHAR(600),
    [NOTICE_GROUP] NVARCHAR(12),
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [FILE_NAME] VARCHAR(200)
);
```
