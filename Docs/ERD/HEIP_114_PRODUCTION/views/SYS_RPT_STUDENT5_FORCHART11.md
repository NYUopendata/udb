# SYS_RPT_STUDENT5_FORCHART11

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SYS_RPT_STUDENT5_FORCHART11 {
    int YEAR
    int SEMESTER
    nvarchar_12 UTYPE
    nvarchar_12 UKIND
    int SORTING_CODE
    varchar_1 TYPE_SORTING
    varchar_800 D_6_COUNT
    varchar_800 D_7_COUNT
    varchar_14 D_8_COUNT
    varchar_14 D_9_COUNT
    int D_10_COUNT
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

CREATE VIEW [dbo].[SYS_RPT_STUDENT5_ForChart11]
AS

SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_TYPE                                                                                        AS UTYPE,
       U.UNIVERSITY_KIND                                                                                        AS UKIND,
       SL.SORTING_CODE,
       '1'                                                                                                      AS TYPE_SORTING,
       /*CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,*/ SL2.DATA_NAME AS D_6_COUNT,
       SL.DATA_NAME                                                                                             AS D_7_COUNT,
       '修讀學生'                                                                                                   AS D_8_COUNT,
       '修讀學生'                                                                                                   AS D_9_COUNT,
       Sum(S5.NATIVE_COUNT)                                                                                     AS D_10_COUNT,
       S5.ACTIVE
FROM   SYS_RPT_STUDENT5 S5
       INNER JOIN SYS_RPT_MST RM
               ON S5.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON S5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN SYS_SYSTEM_DET AS SD
               ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
       INNER JOIN SSYS_COMBOBOX_LIST AS SL
               ON SL.DATA_ID = SD.DATA_ID
                  AND SL.DATA_TYPE = 'Level'
       INNER JOIN SSYS_COMBOBOX_LIST AS SL2
               ON SL2.DATA_ID = S5.GENDER
                  AND SL2.DATA_TYPE = 'GENDER'
       INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES
               ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
       AND SD.ACTIVE = 'Y'
       AND SL.ACTIVE = 'Y'
       AND SL2.ACTIVE = 'Y'
       AND HES.ACTIVE = 'Y'
       AND sd.SCHOOL_SYSTEM NOT IN ( 'TNB1', 'TNB4' )
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_TYPE,
          U.UNIVERSITY_KIND,
          SL.SORTING_CODE,
          SL2.DATA_NAME,
          SL.DATA_NAME,
          S5.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_TYPE AS UTYPE,
       U.UNIVERSITY_KIND AS UKIND,
       SL.SORTING_CODE,
       '2' AS TYPE_SORTING,
       /*CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,*/ SL2.DATA_NAME AS D_6_COUNT,
       SL.DATA_NAME AS D_7_COUNT,
       '已取得學位學生' AS D_8_COUNT,
       '已取得學位學生' AS D_9_COUNT,
       Sum(S5.T_NATIVE_COUNT) AS D_10_COUNT,
       S5.ACTIVE
FROM   SYS_RPT_STUDENT5 S5
       INNER JOIN SYS_RPT_MST RM
               ON S5.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON S5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN SYS_SYSTEM_DET AS SD
               ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
       INNER JOIN SSYS_COMBOBOX_LIST AS SL
               ON SL.DATA_ID = SD.DATA_ID
                  AND SL.DATA_TYPE = 'Level'
       INNER JOIN SSYS_COMBOBOX_LIST AS SL2
               ON SL2.DATA_ID = S5.GENDER
                  AND SL2.DATA_TYPE = 'GENDER'
       INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES
               ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
       AND SD.ACTIVE = 'Y'
       AND SL.ACTIVE = 'Y'
       AND SL2.ACTIVE = 'Y'
       AND HES.ACTIVE = 'Y'
       AND sd.SCHOOL_SYSTEM NOT IN ( 'TNB1', 'TNB4' )
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_TYPE,
          U.UNIVERSITY_KIND,
          SL.SORTING_CODE,
          SL2.DATA_NAME,
          SL.DATA_NAME,
          S5.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_TYPE                                                                                        AS UTYPE,
       U.UNIVERSITY_KIND                                                                                        AS UKIND,
       SL.SORTING_CODE,
       '1'                                                                                                      AS TYPE_SORTING,
       /*CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,*/ SL2.DATA_NAME AS D_6_COUNT,
       SL.DATA_NAME                                                                                             AS D_7_COUNT,
       '修讀學生'                                                                                                   AS D_8_COUNT,
       '修讀學生'                                                                                                   AS D_9_COUNT,
       Sum(S5.NATIVE_COUNT)                                                                                     AS D_10_COUNT,
       S5.ACTIVE
FROM   SYS_RPT_STUDENT5_1 S5
       INNER JOIN SYS_RPT_MST RM
               ON S5.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON S5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN SYS_SYSTEM_DET AS SD
               ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
       INNER JOIN SSYS_COMBOBOX_LIST AS SL
               ON SL.DATA_ID = SD.DATA_ID
                  AND SL.DATA_TYPE = 'Level'
       INNER JOIN SSYS_COMBOBOX_LIST AS SL2
               ON SL2.DATA_ID = S5.GENDER
                  AND SL2.DATA_TYPE = 'GENDER'
       INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES
               ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
       AND SD.ACTIVE = 'Y'
       AND SL.ACTIVE = 'Y'
       AND SL2.ACTIVE = 'Y'
       AND HES.ACTIVE = 'Y'
       AND sd.SCHOOL_SYSTEM NOT IN ( 'TNB1', 'TNB4' )
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_TYPE,
          U.UNIVERSITY_KIND,
          SL.SORTING_CODE,
          SL2.DATA_NAME,
          SL.DATA_NAME,
          S5.ACTIVE
UNION
SELECT RM.YEAR,
       RM.SEMESTER,
       U.UNIVERSITY_TYPE                                                                                        AS UTYPE,
       U.UNIVERSITY_KIND                                                                                        AS UKIND,
       SL.SORTING_CODE,
       '2'                                                                                                      AS TYPE_SORTING,
       /*CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,*/ SL2.DATA_NAME AS D_6_COUNT,
       SL.DATA_NAME                                                                                             AS D_7_COUNT,
       '已取得學位學生'                                                                                                AS D_8_COUNT,
       '已取得學位學生'                                                                                                AS D_9_COUNT,
       Sum(S5.T_NATIVE_COUNT)                                                                                   AS D_10_COUNT,
       S5.ACTIVE
FROM   SYS_RPT_STUDENT5_1 S5
       INNER JOIN SYS_RPT_MST RM
               ON S5.RPT_MST_KEY = RM.RPT_MST_KEY
       INNER JOIN SYS_B_UNIVERSITY U
               ON S5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
       INNER JOIN SYS_SYSTEM_DET AS SD
               ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
       INNER JOIN SSYS_COMBOBOX_LIST AS SL
               ON SL.DATA_ID = SD.DATA_ID
                  AND SL.DATA_TYPE = 'Level'
       INNER JOIN SSYS_COMBOBOX_LIST AS SL2
               ON SL2.DATA_ID = S5.GENDER
                  AND SL2.DATA_TYPE = 'GENDER'
       INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES
               ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE  RM.ACTIVE = 'Y'
       AND U.ACTIVE = 'Y'
       AND SD.ACTIVE = 'Y'
       AND SL.ACTIVE = 'Y'
       AND SL2.ACTIVE = 'Y'
       AND HES.ACTIVE = 'Y'
       AND sd.SCHOOL_SYSTEM NOT IN ( 'TNB1', 'TNB4' )
GROUP  BY RM.YEAR,
          RM.SEMESTER,
          U.UNIVERSITY_TYPE,
          U.UNIVERSITY_KIND,
          SL.SORTING_CODE,
          SL2.DATA_NAME,
          SL.DATA_NAME,
          S5.ACTIVE 




```



