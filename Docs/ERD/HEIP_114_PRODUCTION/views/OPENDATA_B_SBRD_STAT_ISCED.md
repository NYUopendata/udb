# OPENDATA_B_SBRD_STAT_ISCED

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_B_SBRD_STAT_ISCED {
    int RPT_SEQ
    varchar_12 ISCED_F_KEY
    int ISCED_F_SERIAL_KEY
    nvarchar_50 ISCED_CURRENT_ID
    nvarchar_50 ISCED_PARENT_ID
    nvarchar_50 ISCED_PATH
    nvarchar_50 ISCED_LEVEL
    nvarchar_12 ISCED_ID
    nvarchar_35 CHT_NAME
    nvarchar_70 ENG_NAME
    nvarchar_25 FILED_TYPE
    nvarchar_400 COMMENT
    int ISCED_VER
    varchar_40 GENCODE
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
    varbinary_892 LEVEL_BIN
    }
```


## CREATE VIEW


```sql





CREATE view [dbo].[OPENDATA_B_SBRD_STAT_ISCED] as 
select * from [IP_114_PRODUCTION].dbo.STAT_ISCED 

```



