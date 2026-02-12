# OPENDATA_B_SBRD_UNIVERSITY_MTL

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_B_SBRD_UNIVERSITY_MTL {
    varchar_12 UNIVERSITY_KEY
    varchar_12 UNIVERSITY_GROUP_KEY
    varchar_25 BUILD_TYPE
    varchar_25 UNIVERSITY_TYPE
    varchar_12 STAT_UNIVERSITY_ID
    varchar_120 UNIVERSITY_CHT_NAME
    varchar_25 UNIVERSITY_STATE
    varchar_1 ACTIVE
    varchar_1 IS_OLD
    }
```


## CREATE VIEW


```sql










Create view [dbo].[OPENDATA_B_SBRD_UNIVERSITY_MTL] as
select 
UNIVERSITY_KEY
,UNIVERSITY_GROUP_KEY
,BUILD_TYPE
,UNIVERSITY_TYPE
,STAT_UNIVERSITY_ID
,UNIVERSITY_CHT_NAME
,UNIVERSITY_STATE
,ACTIVE
,case when UNIVERSITY_STATE !='Current' then 'Y' else 'N' end as IS_OLD
from [IP_114_PRODUCTION].dbo.SBRD_UNIVERSITY_MTL

```



