# SCHOOLACTIVE

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SCHOOLACTIVE {
        int 年度 "NOT NULL"
        nvarchar_12 學校統計處代碼 "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        varchar_800 學校類別 "NOT NULL"
        varchar_800 學校體系 "NOT NULL"
        nvarchar_80 學校名稱 "NOT NULL"
        nvarchar_20 三分類
        varchar_12 學門代碼
        varchar_40 學門
        varchar_12 學類代碼
        varchar_40 學類
        varchar_200 單位名稱
        varchar_800 展演活動名稱
        varchar_800 展演主辦單位
        nvarchar_285 國別代碼
        varchar_100 ENGLISH_NAME "NOT NULL"
        varchar_100 展演活動辦理國別 "NOT NULL"
        varchar_19 展演活動開始日期
        varchar_19 展演活動結束日期
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SCHOOLACTIVE] (
    [年度] INT NOT NULL,
    [學校統計處代碼] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [學校類別] VARCHAR(800) NOT NULL,
    [學校體系] VARCHAR(800) NOT NULL,
    [學校名稱] NVARCHAR(80) NOT NULL,
    [三分類] NVARCHAR(20),
    [學門代碼] VARCHAR(12),
    [學門] VARCHAR(40),
    [學類代碼] VARCHAR(12),
    [學類] VARCHAR(40),
    [單位名稱] VARCHAR(200),
    [展演活動名稱] VARCHAR(800),
    [展演主辦單位] VARCHAR(800),
    [國別代碼] NVARCHAR(285),
    [ENGLISH_NAME] VARCHAR(100) NOT NULL,
    [展演活動辦理國別] VARCHAR(100) NOT NULL,
    [展演活動開始日期] VARCHAR(19),
    [展演活動結束日期] VARCHAR(19)
);
```
