# OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW {
    int YEAR
    varchar_25 BUILD_TYPE_ID
    varchar_4 BUILD_TYPE_NAME
    varchar_12 UNIVERSITY_TYPE_NAME
    varchar_25 UNIVERSITY_TYPE_ID
    varchar_120 UNIVERSITY_NAME
    varchar_12 UNIVERSITY_KEY
    varchar_25 UNIVERSITY_STATE
    varchar_12 UNIVERSITY_GROUP_KEY
    varchar_12 UNIVERSITY_ID
    nvarchar_12 SYSTEM_NAME
    varchar_12 SYSTEM_TYPE
    int SORTING_CODE
    int TOTAL_SUSPENSION_BY_YEAR
    int STUDY_IN_ORIGINAL_SCHOOL
    int STUDY_IN_OTHER_SCHOOL
    int NOT_STUDY
    varchar_1 ACTIVE
    nvarchar_12 DATA_SOURCE
    }
```


## CREATE VIEW


```sql







/*=========表名========================================================
學13-3.日間學士班以下本國籍休學學生後續狀態-以「校(含學制班別)」統計(每年10月)

=========來源=======================================================
select * from STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT

=========欄位數：9==================================================


=========修改記錄：==================================================
2019/10/02 名真 - 新建View 

2019/10/2 宇傑 命名變更
SYSTEM_DET_KEY=>SYSTEM_ID
UNIVERSITY_CHT_NAME=>UNIVERSITY_NAME

2019/10/3 宇傑 命名變更簡寫
STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR=>STUDY_IN_ORIGINAL_SCHOOL
STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR=>STUDY_IN_OTHER_SCHOOL
NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEA=>NOT_STUDY

2019/11/19 宇傑
重串來源與學制

2019/11/20 宇傑
「碩士在職專班」濾掉
濾碩博

=========View=======================================================*/


CREATE VIEW [dbo].[OPENDATA_S_STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT_VIEW]
AS

select SIRD_DATA.YEAR --學年度

, OPEN_U.BUILD_TYPE AS BUILD_TYPE_ID --設立別代碼
 , case upper(OPEN_U.BUILD_TYPE) when 'PUBLIC' then '公立' 
                                 when 'PRIVATE' then '私立' end as BUILD_TYPE_NAME --設立別名稱
 , case OPEN_U.UNIVERSITY_TYPE when'Reg' then '一般大學'
                               when 'Rel' then '宗教研修學院'
                               when 'Tech' then '技專校院' end as UNIVERSITY_TYPE_NAME --學校類別名稱
, OPEN_U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID --UNIVERSITY 學校類別ID

, OPEN_U.UNIVERSITY_CHT_NAME as UNIVERSITY_NAME--學校名稱
 ,CASE WHEN open_U.UNIVERSITY_STATE!='Current' THEN open_U.UNIVERSITY_GROUP_KEY 
       ELSE open_U.UNIVERSITY_KEY END AS UNIVERSITY_KEY --當年度學校已被合併,則改顯示GROUP ID
,
open_U.UNIVERSITY_STATE,
UNIVERSITY_GROUP_KEY,
OPEN_U.STAT_UNIVERSITY_ID  as UNIVERSITY_ID
 , HEIP_EDU_SYSTEM_NAME as SYSTEM_NAME  --學制名稱
 , SYS_SYSTEM.SYSTEM_TYPE --學制類別[DAY/NIGHT]
 , SYS_HEIP_EDU.SORTING_CODE  --學制排序
 --, SYS_SYSTEM.UNIVERSITY_TYPE --學校型態
 , SIRD_DATA.TOTAL_SUSPENSION_BY_YEAR --該學年度至學期底總休學人數
 , SIRD_DATA.STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR as STUDY_IN_ORIGINAL_SCHOOL   --次學年度第1學期原校(仍)在學
 , SIRD_DATA.STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR as STUDY_IN_OTHER_SCHOOL   --次學年度第1學期他校(仍)在學
 , SIRD_DATA.NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR as NOT_STUDY   --次學年度第1學期目前未在學
 , SIRD_DATA.ACTIVE --狀態
 , SIRD_DATA.DATA_SOURCE  --資料來源

 --select * 
 from STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT as SIRD_DATA
 JOIN SYS_B_UNIVERSITY AS U ON SIRD_DATA.UNIVERSITY_KEY = U.UNIVERSITY_KEY
inner join OPENDATA_B_SBRD_UNIVERSITY_MTL OPEN_U on U.UNIVERSITY_ID = open_U.STAT_UNIVERSITY_ID --學校[判斷是否合併, 合併則改顯示新學校代號]

inner join dbo.SYS_HEIP_EDU_SYSTEM SYS_HEIP_EDU on SIRD_DATA.edu_system_id = SYS_HEIP_EDU.HEIP_EDU_SYSTEM--學制(2)
inner join  [dbo].[SYS_SYSTEM_DET] SYS_SYSTEM on SYS_HEIP_EDU.BASIC_EDU_SYSTEM = SYS_SYSTEM.SCHOOL_SYSTEM --學制(1)
                                             and SYS_SYSTEM.SYSTEM_TYPE = 'DAY' --只取日間部資料
where HEIP_EDU_SYSTEM not in ('MT','D','MR') --濾碩博
 group by SIRD_DATA.YEAR,OPEN_U.BUILD_TYPE,OPEN_U.BUILD_TYPE,OPEN_U.UNIVERSITY_TYPE,OPEN_U.UNIVERSITY_CHT_NAME,
open_U.UNIVERSITY_STATE,
UNIVERSITY_GROUP_KEY,open_U.UNIVERSITY_KEY,UNIVERSITY_STATE,
OPEN_U.STAT_UNIVERSITY_ID 
, HEIP_EDU_SYSTEM_NAME   --學制名稱
 , SYS_SYSTEM.SYSTEM_TYPE --學制類別[DAY/NIGHT]
 , SYS_HEIP_EDU.SORTING_CODE  --學制排序
 --, SYS_SYSTEM.UNIVERSITY_TYPE --學校型態
 , SIRD_DATA.TOTAL_SUSPENSION_BY_YEAR  --該學年度至學期底總休學人數
 , SIRD_DATA.STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR   --次學年度第1學期原校(仍)在學
 , SIRD_DATA.STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR   --次學年度第1學期他校(仍)在學
 , SIRD_DATA.NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR   --次學年度第1學期目前未在學
 , SIRD_DATA.ACTIVE --狀態
 , SIRD_DATA.DATA_SOURCE  --資料來源

--select SIRD_DATA.YEAR --學年度
--, OPEN_U.BUILD_TYPE AS BUILD_TYPE_ID --設立別代碼
-- , case upper(OPEN_U.BUILD_TYPE) when 'PUBLIC' then '公立' 
--                                 when 'PRIVATE' then '私立' end as BUILD_TYPE_NAME --設立別名稱
-- , case OPEN_U.UNIVERSITY_TYPE when'Reg' then '一般大學'
--                               when 'Rel' then '宗教研修學院'
--                               when 'Tech' then '技專校院' end as UNIVERSITY_TYPE_NAME --學校類別名稱
--, OPEN_U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID --UNIVERSITY 學校類別ID

--, OPEN_U.UNIVERSITY_CHT_NAME as UNIVERSITY_NAME--學校名稱
-- ,CASE WHEN open_U.UNIVERSITY_STATE!='Current' THEN open_U.UNIVERSITY_GROUP_KEY 
--       ELSE open_U.UNIVERSITY_KEY END AS UNIVERSITY_KEY --當年度學校已被合併,則改顯示GROUP ID
-- , OPEN_U.STAT_UNIVERSITY_ID UNIVERSITY_ID --學校ID
-- , SYS_SYSTEM.SCHOOL_SYSTEM --學制代碼
-- , SYS_SYSTEM.SYSTEM_DET_KEY as SYSTEM_ID--學制KEY
-- , HEIP_EDU_SYSTEM_NAME as SYSTEM_NAME  --學制名稱
-- , SYS_SYSTEM.SYSTEM_TYPE --學制類別[DAY/NIGHT]
-- , SYS_HEIP_EDU.SORTING_CODE  --學制排序
-- , SYS_SYSTEM.UNIVERSITY_TYPE --學校型態
-- , SIRD_DATA.TOTAL_SUSPENSION_BY_YEAR  --該學年度至學期底總休學人數
-- , SIRD_DATA.STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR as STUDY_IN_ORIGINAL_SCHOOL  --次學年度第1學期原校(仍)在學
-- , SIRD_DATA.STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR as STUDY_IN_OTHER_SCHOOL  --次學年度第1學期他校(仍)在學
-- , SIRD_DATA.NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR as NOT_STUDY  --次學年度第1學期目前未在學
-- , SIRD_DATA.ACTIVE --狀態
-- , SIRD_DATA.DATA_SOURCE  --資料來源
 
-- --select * 
-- from STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT as SIRD_DATA
-- JOIN SYS_B_UNIVERSITY AS U ON SIRD_DATA.UNIVERSITY_KEY = U.UNIVERSITY_KEY
--inner join OPENDATA_B_SBRD_UNIVERSITY_MTL OPEN_U on U.UNIVERSITY_ID = open_U.STAT_UNIVERSITY_ID --學校[判斷是否合併, 合併則改顯示新學校代號]

--inner join dbo.SYS_HEIP_EDU_SYSTEM SYS_HEIP_EDU on SIRD_DATA.edu_system_id = SYS_HEIP_EDU.HEIP_EDU_SYSTEM--學制(2)
--inner join  [dbo].[SYS_SYSTEM_DET] SYS_SYSTEM on SYS_HEIP_EDU.BASIC_EDU_SYSTEM = SYS_SYSTEM.SCHOOL_SYSTEM --學制(1)
--                                             and SYS_SYSTEM.SYSTEM_TYPE = 'DAY' --只取日間部資料

--group by STUDB_DATA.YEAR,OPEN_U.BUILD_TYPE,OPEN_U.BUILD_TYPE,OPEN_U.UNIVERSITY_TYPE,OPEN_U.UNIVERSITY_CHT_NAME,
--open_U.UNIVERSITY_STATE,
--UNIVERSITY_GROUP_KEY,open_U.UNIVERSITY_KEY,UNIVERSITY_STATE,
--OPEN_U.STAT_UNIVERSITY_ID 
----, SYS_SYSTEM.SCHOOL_SYSTEM --學制代碼
---- , SYS_SYSTEM.SYSTEM_DET_KEY--學制KEY
-- , HEIP_EDU_SYSTEM_NAME   --學制名稱
-- , SYS_SYSTEM.SYSTEM_TYPE --學制類別[DAY/NIGHT]
-- , SYS_HEIP_EDU.SORTING_CODE  --學制排序
-- --, SYS_SYSTEM.UNIVERSITY_TYPE --學校型態
-- , SIRD_DATA.TOTAL_SUSPENSION_BY_YEAR  --該學年度至學期底總休學人數
-- , SIRD_DATA.STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR   --次學年度第1學期原校(仍)在學
-- , SIRD_DATA.STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR   --次學年度第1學期他校(仍)在學
-- , SIRD_DATA.NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR   --次學年度第1學期目前未在學
-- , SIRD_DATA.ACTIVE --狀態
-- , SIRD_DATA.DATA_SOURCE  --資料來源
--GO

```



