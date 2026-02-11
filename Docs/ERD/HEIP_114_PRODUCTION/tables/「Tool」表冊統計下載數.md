# 「TOOL」表冊統計下載數

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    「TOOL」表冊統計下載數 {
        varchar_40 USER_ID
        varchar_400 EVENT_NAME
        int count
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[「TOOL」表冊統計下載數] (
    [USER_ID] VARCHAR(40),
    [EVENT_NAME] VARCHAR(400),
    [count] INT
);
```
