# OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    nvarchar_12 ISCED_ID
    nvarchar_12 HEIP_SYSTEM_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_100 ISCED_NAME
    nvarchar_12 HEIP_SYSTEM_NAME
    int D_5_COUNT
    int D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    int D_12_COUNT
    int D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    int D_16_COUNT
    int D_17_COUNT
    int D_18_COUNT
    int D_19_COUNT
    varchar_1 NATION_ID
    varchar_1 NATION_CHT_NAME
    varchar_1 AREA_ID
    varchar_1 AREA_CHT_NAME
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql


















CREATE VIEW [dbo].[OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW]
AS


/*=========表==========================================================
--學3-5.境外學生畢業生數-以「系(所)」統計(每年10月) 
StatForeignGraduate
=========來源===========================================================
--select * from STAT_FOREIGN_STUDENT_STATISTICS

=========欄位數：21======================================================
學年度	設立別	學校類別	學校名稱	系所名稱	學制班別
畢業生數	畢業僑生	畢業大陸地區學生	畢業港澳地區學生	畢業外國學生
					小計	男	女	小計	男	女	小計	男	女	小計	男	女	小計	男	女

=========修改記錄：=====================================================
2018/11/21 宇傑
修改SBRD_UNIVERSITY_MTL來源取本地端sqlview OPENDATA_B_SBRD_UNIVERSITY_MTL
OPENDATA_B_SBRD_UNIVERSITY_MTL=>[IP].dbo.SBRD_UNIVERSITY_MTL 

2018/12/08 淙
修改資料表來源：從STAT_STUDENT_STATISTICS換成STAT_FOREIGN_STUDENT_STATISTICS

2018/12/10 淙
移除進修學制

--2018/12/10 嘉揚
--學校類別新增宗教研修學院

2019/11/08 宇傑
加入地區 國別 

2019/11/11 宇傑
排除空大

2019/11/12 宇傑
建立107&108表 因應轉換
OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_107_STATISTICS_REPORT_VIEW
OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW

=========View===========================================================*/
select 
YEAR
--,SEMESTER
,UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, ISCED_ID
, HEIP_SYSTEM_ID
, BUILD_TYPE_NAME
, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
, ISCED_NAME
, HEIP_SYSTEM_NAME

, D_5_COUNT
, D_6_COUNT
, D_7_COUNT

, D_8_COUNT
, D_9_COUNT
, D_10_COUNT

, D_11_COUNT
, D_12_COUNT
, D_13_COUNT

, D_14_COUNT
, D_15_COUNT
, D_16_COUNT

, D_17_COUNT
, D_18_COUNT
, D_19_COUNT
, NATION_ID
 , NATION_CHT_NAME
 ,  AREA_ID
 , AREA_CHT_NAME

, ACTIVE
, SORTING_CODE
, UNIVERSITY_KEY


 from (
select YEAR--,SEMESTER
,UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, ISCED_ID, HEIP_SYSTEM_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME, ISCED_NAME, HEIP_SYSTEM_NAME, D_5_COUNT, D_6_COUNT, D_7_COUNT, D_8_COUNT, D_9_COUNT, D_10_COUNT
, D_11_COUNT, D_12_COUNT, D_13_COUNT, D_14_COUNT, D_15_COUNT, D_16_COUNT, D_17_COUNT, D_18_COUNT, D_19_COUNT
,'' as NATION_ID ,'' as NATION_CHT_NAME ,'' as AREA_ID ,'' as AREA_CHT_NAME
, ACTIVE, SORTING_CODE, UNIVERSITY_KEY
 from OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_107_STATISTICS_REPORT_VIEW

--select * from OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW

)A



```



