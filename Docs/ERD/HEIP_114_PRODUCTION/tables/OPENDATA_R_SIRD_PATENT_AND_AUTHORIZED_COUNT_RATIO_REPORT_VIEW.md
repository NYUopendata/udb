# OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW {
        int YEAR "NOT NULL"
        varchar_800 BUILD_TYPE
        varchar_800 UNIVERSITY_TYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        int Roc_Total
        varchar_30 Roc_New_Item
        int Us_Total
        int Other_Total
        varchar_30 Other_New_Item
        int Authorised_Total
        varchar_30 Authorised_New_Item
        varchar_80 UNIVERSITY_TYPE_ID
        varchar_80 BUILD_TYPE_ID
        varchar_30 Roc_Patent
        varchar_30 Other_Patent
        varchar_30 Authorised_Patent
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [BUILD_TYPE] VARCHAR(800),
    [UNIVERSITY_TYPE] VARCHAR(800),
    [UNIVERSITY_ID] NVARCHAR(12),
    [UNIVERSITY_NAME] NVARCHAR(80),
    [Roc_Total] INT,
    [Roc_New_Item] VARCHAR(30),
    [Us_Total] INT,
    [Other_Total] INT,
    [Other_New_Item] VARCHAR(30),
    [Authorised_Total] INT,
    [Authorised_New_Item] VARCHAR(30),
    [UNIVERSITY_TYPE_ID] VARCHAR(80),
    [BUILD_TYPE_ID] VARCHAR(80),
    [Roc_Patent] VARCHAR(30),
    [Other_Patent] VARCHAR(30),
    [Authorised_Patent] VARCHAR(30),
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
