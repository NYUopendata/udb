# HISTORICAL_SIRDSTUDYSITUATIONINTERSCHOLASTICANDMINOR

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    HISTORICAL_SIRDSTUDYSITUATIONINTERSCHOLASTICANDMINOR {
    int YEAR
    nvarchar_2 SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_200 UNIVERSITY_NAME
    nvarchar_12 ISCED_ID
    nvarchar_200 ISCED_NAME
    nvarchar_200 SYSTEM_ID
    nvarchar_6 GENDER
    int INTERSCHOLASTIC
    int MINOR
    int DOUBLE_MAJOR
    int INTERPRETATION_PROGRAM
    }
```


## CREATE VIEW


```sql

CREATE view [dbo].[Historical_SirdStudySituationInterscholasticAndMinor] as
select
 [YEAR]
      ,[SEMESTER]
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_NAME]
      ,[ISCED_ID]
      ,[ISCED_NAME]
      ,[SYSTEM_ID]
      ,[GENDER]
      ,[INTERSCHOLASTIC]
      ,[MINOR]
      ,[DOUBLE_MAJOR]
      ,[INTERPRETATION_PROGRAM]
 from 
--[140.125.243.88].OpenInfo_Prod.dbo.SirdStudySituationInterscholasticAndMinor
OpenInfo_Prod.dbo.SirdStudySituationInterscholasticAndMinor

```



