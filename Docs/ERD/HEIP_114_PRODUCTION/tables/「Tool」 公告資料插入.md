# 「TOOL」 公告資料插入

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    「TOOL」 公告資料插入 {
        int Code "NOT NULL"
        varchar_12 NOTICE_KEY "NOT NULL"
        int NOTICE_SERIAL_KEY "NOT NULL"
        nvarchar_200 NOTICE_TITLE "NOT NULL"
        nvarchar_200 CONTENT_TITLE
        nvarchar_600 NOTICE_CONTENT
        nvarchar_600 REGARDS
        nvarchar_600 UNIT
        nvarchar_12 NOTICE_GROUP
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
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
