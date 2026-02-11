# EDUCATION_DEGREE_LIST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    EDUCATION_DEGREE_LIST {
        int id PK
        int year "NOT NULL"
        nvarchar_150 degree_chinese_name "NOT NULL"
        nvarchar_150 degree_english_name "NOT NULL"
        nvarchar_50 degree_english_short_name "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[EDUCATION_DEGREE_LIST] (
    [id] INT NOT NULL,
    [year] INT NOT NULL,
    [degree_chinese_name] NVARCHAR(150) NOT NULL,
    [degree_english_name] NVARCHAR(150) NOT NULL,
    [degree_english_short_name] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_EDUCATION_DEGREE_LIST] PRIMARY KEY ([id])
);
```
