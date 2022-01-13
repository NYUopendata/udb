# university

提供一覽表學校基本資料，包含校區，沿革

## 資料來源

- 學校基本資料 轉為json提供測試: use IP_109_PRODUCTION

```sql
select 
RPT_SEQ as Id
,UNIVERSITY_KEY as UniversityKey
-- ,UNIVERSITY_SERIAL_KEY
,BUILD_TYPE as Category
,UNIVERSITY_TYPE as EducationSystemId
,STAT_UNIVERSITY_ID as StatId
,EXTERNAL_UNIVERSITY_ID as ExternalId
,UNIVERSITY_GROUP_KEY as ParentId
,UNIVERSITY_CHT_NAME as ChtName
,UNIVERSITY_ENG_NAME as EngName
,UNIVERSITY_STATE as StateId
from SBRD_UNIVERSITY_MTL
```


- 學校校區資料轉為json提供測試

```sql
select 
ROW_NUMBER() over (order by a.UNIVERSITY_AREA_KEY asc) as Id,
u.UNIVERSITY_KEY ,
u.UNIVERSITY_ID as UniversityStatId,
a.AREA_NAME as Name,
a.UNIVERSITY_TYPE as LocationType,
a.ADDRESS_NUMBER as ZipCode,
sl.DATA_NAME as CityName,
a.THIRD_DISTRICT as [Distinct],
a.ADDRESS as DetailAddress
from 
SYS_B_UNIVERSITY_AREA a 
left join SYS_B_UNIVERSITY u on u.UNIVERSITY_KEY=a.UNIVERSITY_KEY
left join SYS_B_PERIOD p on u.RPT_MST_KEY=p.PERIOD_KEY
left join SSYS_COMBOBOX_LIST sl on sl.DATA_TYPE='city' and sl.DATA_ID=a.COUNTY_ID
where u.IMPORT_TYPE='Second' and p.[YEAR]=109 and u.ACTIVE='y'

```