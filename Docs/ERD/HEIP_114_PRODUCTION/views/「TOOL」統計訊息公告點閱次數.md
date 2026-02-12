# 「TOOL」統計訊息公告點閱次數

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T10:33:04

## Table Schema

```mermaid
erDiagram
    「TOOL」統計訊息公告點閱次數 {
    varchar_400 EVENT_NAME
    varchar_150 NOTICE_TITLE
    int CLICK_COUNT
    varchar_19 TRX_DATE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[「TOOL」統計訊息公告點閱次數] (
    [EVENT_NAME] VARCHAR(400),
    [NOTICE_TITLE] VARCHAR(150) NOT NULL,
    [CLICK_COUNT] INT,
    [TRX_DATE] VARCHAR(19) NOT NULL
);
```
