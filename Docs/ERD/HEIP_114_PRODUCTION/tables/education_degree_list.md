# EDUCATION_DEGREE_LIST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    EDUCATION_DEGREE_LIST {
    int id PK
    int year
    nvarchar_150 degree_chinese_name
    nvarchar_150 degree_english_name
    nvarchar_50 degree_english_short_name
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

