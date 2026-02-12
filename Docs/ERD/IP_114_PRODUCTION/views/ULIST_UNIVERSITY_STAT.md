# ULIST_UNIVERSITY_STAT

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T15:25:28

## Table Schema

```mermaid
erDiagram
    ULIST_UNIVERSITY_STAT {
    nvarchar_12 UNIVERSITY_KIND
    nvarchar_12 UNIVERSITY_TYPE
    nvarchar_12 UNIVERSITY_SORT
    int number
    }
```


## CREATE VIEW


```sql
create view ULIST_UNIVERSITY_STAT as

select UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_SORT,count(*) as number
from (
select  UNIVERSITY_KIND
,UNIVERSITY_TYPE
,case when UNIVERSITY_SORT='Col' then 'uni' else UNIVERSITY_SORT end as university_sort
,UNIVERSITY_ID
from ULIST_UNIVERSITY) a
group by UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_SORT
```



