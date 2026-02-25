# STUDENT13_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT13_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_12 DISCIPLINE_ID
    varchar_12 CLASS_ID
    varchar_12 DEPARTMENT_ID
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    varchar_40 GENDER
    varchar_1 ISRACE
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    varchar_800 D_7_COUNT
    varchar_14 D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
    varchar_30 D_11_COUNT
    varchar_30 D_12_COUNT
    varchar_30 D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    int D_16_COUNT
    varchar_30 D_17_COUNT
    varchar_30 D_18_COUNT
    varchar_30 D_19_COUNT
    varchar_30 D_20_COUNT
    varchar_30 D_21_COUNT
    varchar_30 D_22_COUNT
    int D_23_COUNT
    int D_24_COUNT
    int D_25_COUNT
    int D_26_COUNT
    int D_27_COUNT
    varchar_30 D_28_COUNT
    int D_29_COUNT
    int D_30_COUNT
    int D_31_COUNT
    int D_32_COUNT
    varchar_30 D_33_COUNT
    varchar_30 D_34_COUNT
    varchar_30 D_35_COUNT
    int D_36_COUNT
    int D_37_COUNT
    int D_38_COUNT
    varchar_30 D_39_COUNT
    varchar_30 D_40_COUNT
    varchar_30 D_41_COUNT
    varchar_30 D_42_COUNT
    varchar_30 D_43_COUNT
    varchar_30 D_44_COUNT
    int D_45_COUNT
    int D_46_COUNT
    int SORTING_CODE
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql



















CREATE VIEW [dbo].[STUDENT13_VIEW]
AS


/*學13-休學*/
select TOP (100) PERCENT *
from (
	SELECT  YEAR,
							 SEMESTER,
							 UNIVERSITY_ID,
							 UKIND,
							 UTYPE,
							 '統計處編碼中'                          AS DISCIPLINE_ID,
							 '統計處編碼中'                          AS CLASS_ID,
							 '統計處編碼中' AS DEPARTMENT_ID,
							 DEP_DET_TYPE,
							 HEIP_EDU_SYSTEM,
							 HEIP_EDU_SYSTEM_NAME,
							 GENDER1 AS GENDER,
							 STATUS                                                  AS ISRACE,
							 UNIVERSITY_KIND                                         AS D_1_COUNT,
							 UNIVERSITY_TYPE                                         AS D_2_COUNT,
							 UNIVERSITY_NAME                                         AS D_3_COUNT,
							 DEPARTMENT_NAME                                         AS D_5_COUNT,
							 DEP_DET_NAME                                            AS D_6_COUNT,
							 GENDER                                                  AS D_7_COUNT,
							 CASE
							   WHEN STATUS = 'Y' THEN '原住民族學生'
							   ELSE '非原住民族學生'
							 END                                                     AS D_8_COUNT,
							 Sum(Isnull(NEW_1_COUNT, 0))      AS D_9_COUNT,
							 Sum(Isnull(NEW_2_COUNT, 0))      AS D_10_COUNT,
							 cast(Sum(Isnull(NEW_3_COUNT, 0)) as CHAR)      AS D_11_COUNT,                         
							 '該期未蒐集'      AS D_12_COUNT,
							 '該期未蒐集'      AS D_13_COUNT,
							 Sum(Isnull(NEW_6_COUNT, 0))      AS D_14_COUNT,
							 Sum(Isnull(NEW_7_COUNT, 0))      AS D_15_COUNT,
							 Sum(Isnull(NEW_8_COUNT, 0))      AS D_16_COUNT,							 
							 '該期未蒐集'      AS D_17_COUNT,
							 '該期未蒐集'      AS D_18_COUNT,
							 '該期未蒐集'      AS D_19_COUNT,
							 '該期未蒐集'      AS D_20_COUNT,
							 '該期未蒐集'      AS D_21_COUNT,
							 '該期未蒐集'      AS D_22_COUNT,
							 Sum(Isnull(NEW_9_COUNT, 0))      AS D_23_COUNT,
							 Sum(Isnull(NEW_1_COUNT, 0)
													   + Isnull(NEW_2_COUNT, 0)
													   + Isnull(NEW_3_COUNT, 0)
													   + Isnull(NEW_4_COUNT, 0)
													   + Isnull(NEW_5_COUNT, 0)
													   + Isnull(NEW_6_COUNT, 0)
													   + Isnull(NEW_7_COUNT, 0)
													   + Isnull(NEW_8_COUNT, 0)
													   + Isnull(NEW_9_COUNT, 0))    AS D_24_COUNT,
							 Sum(Isnull(CHANGE_1_COUNT, 0))   AS D_25_COUNT,
							 Sum(Isnull(CHANGE_2_COUNT, 0))   AS D_26_COUNT,
							 Sum(Isnull(CHANGE_3_COUNT, 0))   AS D_27_COUNT,
							 '該期未蒐集'   AS D_28_COUNT,
							 Sum(Isnull(CHANGE_4_COUNT, 0))      AS D_29_COUNT,
							 Sum(Isnull(CHANGE_1_COUNT, 0)
													   + Isnull(CHANGE_2_COUNT, 0)
													   + Isnull(CHANGE_3_COUNT, 0)
													   + Isnull(CHANGE_4_COUNT, 0)) AS D_30_COUNT,
							 Sum(Isnull(TOTAL_1_COUNT, 0))    AS D_31_COUNT,
							 Sum(Isnull(TOTAL_2_COUNT, 0))    AS D_32_COUNT,
							 cast(Sum(Isnull(TOTAL_3_COUNT, 0)) as CHAR)    AS D_33_COUNT,
							 '該期未蒐集'      AS D_34_COUNT,
							 '該期未蒐集'      AS D_35_COUNT,                         
							 Sum(Isnull(TOTAL_6_COUNT, 0))    AS D_36_COUNT,
							 Sum(Isnull(TOTAL_7_COUNT, 0))    AS D_37_COUNT,
							 Sum(Isnull(TOTAL_8_COUNT, 0))    AS D_38_COUNT,							 
							 '該期未蒐集'      AS D_39_COUNT,
							 '該期未蒐集'      AS D_40_COUNT,
							 '該期未蒐集'      AS D_41_COUNT,
							 '該期未蒐集'      AS D_42_COUNT,
							 '該期未蒐集'      AS D_43_COUNT,
							 '該期未蒐集'      AS D_44_COUNT,
							 Sum(Isnull(TOTAL_9_COUNT, 0))    AS D_45_COUNT,
							 Sum(Isnull(TOTAL_1_COUNT, 0)
													   + Isnull(TOTAL_2_COUNT, 0)
													   + Isnull(TOTAL_3_COUNT, 0)
													   + Isnull(TOTAL_4_COUNT, 0)
													   + Isnull(TOTAL_5_COUNT, 0)
													   + Isnull(TOTAL_6_COUNT, 0)
													   + Isnull(TOTAL_7_COUNT, 0)
													   + Isnull(TOTAL_8_COUNT, 0)
													   + Isnull(TOTAL_9_COUNT, 0))  AS D_46_COUNT
													   ,SORTING_CODE
							 ,ACTIVE							 
	FROM   (SELECT RM.YEAR,
				   RM.SEMESTER,
				   S9.GENDER         AS GENDER1,
				   U.UNIVERSITY_ID,
				   U.UNIVERSITY_KIND AS UKIND,
				   CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
				   S9.DEPARTMENT_ID,
				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
				   HES.HEIP_EDU_SYSTEM,
				   HES.HEIP_EDU_SYSTEM_NAME,
				   SL1.DATA_NAME     AS UNIVERSITY_KIND,
				   --SL2.DATA_NAME     AS UNIVERSITY_TYPE,
				   CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS UNIVERSITY_TYPE, 
				   U.UNIVERSITY_NAME,
				   S9.DEPARTMENT_NAME,
				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
				   SL.DATA_NAME      AS GENDER,
				   S9.STATUS,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT) END               AS NEW_1_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)  END               AS NEW_2_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT) END               AS NEW_3_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)  END               AS NEW_4_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT) END               AS NEW_5_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)  END               AS NEW_6_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)  END               AS NEW_7_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT) END               AS NEW_8_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END               AS NEW_9_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '因辦理復學' THEN Sum(S9.COUNT)  END               AS CHANGE_1_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT) END               AS CHANGE_2_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT) END               AS CHANGE_3_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END               AS CHANGE_4_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT) END               AS TOTAL_1_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT) END               AS TOTAL_2_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT) END               AS TOTAL_3_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT) END               AS TOTAL_4_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT) END               AS TOTAL_5_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)  END               AS TOTAL_6_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)  END               AS TOTAL_7_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT) END               AS TOTAL_8_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END               AS TOTAL_9_COUNT,
				   S9.ACTIVE
				   ,HES.SORTING_CODE
			FROM   dbo.SYS_RPT_STUDENT9 AS S9 INNER JOIN dbo.SYS_RPT_MST AS RM  ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U  ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON S9.GENDER = SL.DATA_ID AND SL.DATA_TYPE = 'GENDER'
				   INNER JOIN dbo.SYS_FACTOR AS SF  ON S9.FACTOR = SF.FACTOR_ID  AND SF.FACTOR_TYPE = 'Rest'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1  ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
						   ON U.UNIVERSITY_TYPE = SL2.DATA_ID
							  AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD
						   ON S9.DEP_DET_ID = SD.SYSTEM_DET_KEY
				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
						   ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
			WHERE  ( U.ACTIVE = 'Y' ) AND ( SL.ACTIVE = 'Y' )  AND ( SF.ACTIVE = 'Y' )  AND ( SL1.ACTIVE = 'Y' )
				   AND ( SL2.ACTIVE = 'Y' )  AND ( SD.ACTIVE = 'Y' )
				   AND U.UNIVERSITY_TYPE NOT IN ('Air') AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
			GROUP  BY S9.DEPARTMENT_ID,
					  SD.SCHOOL_SYSTEM,
					  U.UNIVERSITY_ID,
					  U.UNIVERSITY_KIND,
					  U.UNIVERSITY_TYPE,
					  SL1.DATA_NAME,
					  SL2.DATA_NAME,
					  U.UNIVERSITY_NAME,
					  S9.DEPARTMENT_NAME,
					  SD.SYSTEM_NAME,
					  HES.HEIP_EDU_SYSTEM,
					  HES.HEIP_EDU_SYSTEM_NAME,
					  SL.DATA_NAME,
					  S9.STATUS,
					  S9.TERM,
					  SF.FACTOR_NAME,
					  S9.GENDER,
					  RM.YEAR,
					  RM.SEMESTER,
					  HES.SORTING_CODE
					  ,S9.ACTIVE) AS A
					  where year between 99 and 104
	GROUP  BY DEPARTMENT_ID,
			  DEP_DET_TYPE,
			  UNIVERSITY_ID,
			  UKIND,
			  UTYPE,
			  UNIVERSITY_KIND,
			  UNIVERSITY_TYPE,
			  UNIVERSITY_NAME,
			  DEPARTMENT_NAME,
			  DEP_DET_NAME,
			  HEIP_EDU_SYSTEM,
			  HEIP_EDU_SYSTEM_NAME,
			  GENDER,
			  STATUS,
			  GENDER1,
			  YEAR,
			  SEMESTER,
			  ACTIVE
			  ,SORTING_CODE
			  	
	UNION ALL


	SELECT TOP (100) PERCENT YEAR,
							 SEMESTER,
							 UNIVERSITY_ID,
							 UKIND,
							 UTYPE,
							 CASE WHEN SEMESTER = 1 THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 2) END AS DID,
							 CASE WHEN SEMESTER = 1 THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 4) END AS DID1,
							 CASE WHEN SEMESTER = 1 THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 5) END AS DEPARTMENT_ID,
							 DEP_DET_TYPE,
							 HEIP_EDU_SYSTEM,
							 HEIP_EDU_SYSTEM_NAME,
							 GENDER1,
							 STATUS                                                  AS ISRACE,
							 UNIVERSITY_KIND                                         AS D_1_COUNT,
							 UNIVERSITY_TYPE                                         AS D_2_COUNT,
							 UNIVERSITY_NAME                                         AS D_3_COUNT,
							 DEPARTMENT_NAME                                         AS D_5_COUNT,
							 DEP_DET_NAME                                            AS D_6_COUNT,
							 GENDER                                                  AS D_7_COUNT,
							 CASE
							   WHEN STATUS = 'Y' THEN '原住民族學生'
							   ELSE '非原住民族學生'
							 END                                                     AS D_8_COUNT,
							 Sum(Isnull(NEW_1_COUNT, 0))      AS D_9_COUNT,
							 Sum(Isnull(NEW_2_COUNT, 0))      AS D_10_COUNT,							 
							 '該期未蒐集'      AS D_11_COUNT,
							 CAST(Sum(Isnull(NEW_4_COUNT, 0)) as char)      AS D_12_COUNT,
							 CAST(Sum(Isnull(NEW_5_COUNT, 0)) as char)      AS D_13_COUNT,							         
							 Sum(Isnull(NEW_6_COUNT, 0))      AS D_14_COUNT,
							 Sum(Isnull(NEW_7_COUNT, 0))      AS D_15_COUNT,
							 Sum(Isnull(NEW_8_COUNT, 0))      AS D_16_COUNT,							 
							 '該期未蒐集'      AS D_17_COUNT,
							 '該期未蒐集'      AS D_18_COUNT,
							 '該期未蒐集'      AS D_19_COUNT,
							 '該期未蒐集'      AS D_20_COUNT,
							 '該期未蒐集'      AS D_21_COUNT,
							 '該期未蒐集'      AS D_22_COUNT,
							 Sum(Isnull(NEW_9_COUNT, 0))      AS D_23_COUNT,
							 Sum(Isnull(NEW_1_COUNT, 0)
													   + Isnull(NEW_2_COUNT, 0)
													   + Isnull(NEW_3_COUNT, 0)
													   + Isnull(NEW_4_COUNT, 0)
													   + Isnull(NEW_5_COUNT, 0)
													   + Isnull(NEW_6_COUNT, 0)
													   + Isnull(NEW_7_COUNT, 0)
													   + Isnull(NEW_8_COUNT, 0)
													   + Isnull(NEW_9_COUNT, 0))    AS D_24_COUNT,
							 Sum(Isnull(CHANGE_1_COUNT, 0))   AS D_25_COUNT,
							 Sum(Isnull(CHANGE_2_COUNT, 0))   AS D_26_COUNT,
							 Sum(Isnull(CHANGE_3_COUNT, 0))   AS D_27_COUNT,
							 '該期未蒐集'  AS D_28_COUNT,
							 Sum(Isnull(CHANGE_4_COUNT, 0))      AS D_29_COUNT,
							 Sum(Isnull(CHANGE_1_COUNT, 0)
													   + Isnull(CHANGE_2_COUNT, 0)
													   + Isnull(CHANGE_3_COUNT, 0)
													   + Isnull(CHANGE_4_COUNT, 0)) AS D_30_COUNT,
							 Sum(Isnull(TOTAL_1_COUNT, 0))    AS D_31_COUNT,
							 Sum(Isnull(TOTAL_2_COUNT, 0))    AS D_32_COUNT,
							 '該期未蒐集' AS D_33_COUNT,							 
							 cast(Sum(Isnull(TOTAL_4_COUNT, 0)) as char)    AS D_34_COUNT,
							 cast(Sum(Isnull(TOTAL_5_COUNT, 0)) as char)    AS D_35_COUNT,
							 Sum(Isnull(TOTAL_6_COUNT, 0))    AS D_36_COUNT,
							 Sum(Isnull(TOTAL_7_COUNT, 0))    AS D_37_COUNT,
							 Sum(Isnull(TOTAL_8_COUNT, 0))    AS D_38_COUNT,							 
							 '該期未蒐集'      AS D_39_COUNT,
							 '該期未蒐集'      AS D_40_COUNT,
							 '該期未蒐集'      AS D_41_COUNT,
							 '該期未蒐集'      AS D_42_COUNT,
							 '該期未蒐集'      AS D_43_COUNT,
							 '該期未蒐集'      AS D_44_COUNT,
							 Sum(Isnull(TOTAL_9_COUNT, 0))    AS D_45_COUNT,
							 Sum(Isnull(TOTAL_1_COUNT, 0)
													   + Isnull(TOTAL_2_COUNT, 0)
													   + Isnull(TOTAL_3_COUNT, 0)
													   + Isnull(TOTAL_4_COUNT, 0)
													   + Isnull(TOTAL_5_COUNT, 0)
													   + Isnull(TOTAL_6_COUNT, 0)
													   + Isnull(TOTAL_7_COUNT, 0)
													   + Isnull(TOTAL_8_COUNT, 0)
													   + Isnull(TOTAL_9_COUNT, 0))  AS D_46_COUNT
													   ,SORTING_CODE
							 ,ACTIVE
							 
							 
	FROM   (SELECT RM.YEAR,
				   RM.SEMESTER,
				   S9.GENDER         AS GENDER1,
				   U.UNIVERSITY_ID,
				   U.UNIVERSITY_KIND AS UKIND,				   
				   CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
				   S9.ISCED_ID AS DEPARTMENT_ID,
				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
				   HES.HEIP_EDU_SYSTEM,
				   HES.HEIP_EDU_SYSTEM_NAME,
				   SL1.DATA_NAME     AS UNIVERSITY_KIND,				   
				   --SL2.DATA_NAME     AS UNIVERSITY_TYPE,
				   CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS UNIVERSITY_TYPE, 
				   U.UNIVERSITY_NAME,
				   S9.DEPARTMENT_NAME,
				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
				   SL.DATA_NAME      AS GENDER,
				   S9.STATUS,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT) END AS NEW_1_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT) END AS NEW_2_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT) END               AS NEW_3_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT) END               AS NEW_4_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)  END               AS NEW_5_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)  END               AS NEW_6_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT) END               AS NEW_7_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)  END               AS NEW_8_COUNT,
				   CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT)  END               AS NEW_9_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '因辦理復學' THEN Sum(S9.COUNT) END               AS CHANGE_1_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT) END               AS CHANGE_2_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)  END               AS CHANGE_3_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END               AS CHANGE_4_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT)  END               AS TOTAL_1_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)  END               AS TOTAL_2_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT)  END               AS TOTAL_3_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)  END               AS TOTAL_4_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)  END               AS TOTAL_5_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)  END               AS TOTAL_6_COUNT,
				   CASE
					 WHEN S9.TERM = 'TOTAL'
						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
				   END               AS TOTAL_7_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT) END AS TOTAL_8_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END AS TOTAL_9_COUNT,
				   S9.ACTIVE
				   ,HES.SORTING_CODE
			FROM   dbo.SYS_RPT_STUDENT9 AS S9 INNER JOIN dbo.SYS_RPT_MST AS RM  ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON S9.GENDER = SL.DATA_ID AND SL.DATA_TYPE = 'GENDER'
				   INNER JOIN dbo.SYS_FACTOR AS SF ON S9.FACTOR = SF.FACTOR_ID AND SF.FACTOR_TYPE = 'Rest'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S9.DEP_DET_ID = SD.SYSTEM_DET_KEY
				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
			where RM.year = 105 AND U.UNIVERSITY_TYPE NOT IN ('Air') AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
			GROUP  BY S9.ISCED_ID, SD.SCHOOL_SYSTEM, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL1.DATA_NAME,
					  SL2.DATA_NAME, U.UNIVERSITY_NAME, S9.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,
					  SL.DATA_NAME, S9.STATUS,S9.TERM, SF.FACTOR_NAME, S9.GENDER, RM.YEAR, RM.SEMESTER,
					  HES.SORTING_CODE
					  ,S9.ACTIVE) AS A					  
	GROUP  BY DEPARTMENT_ID, DEP_DET_TYPE, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME,
			  DEPARTMENT_NAME, DEP_DET_NAME, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME, GENDER, STATUS, GENDER1, YEAR, SEMESTER, ACTIVE
			  ,SORTING_CODE
			  
			  UNION ALL


	SELECT TOP (100) PERCENT YEAR,
							 SEMESTER,
							 UNIVERSITY_ID,
							 UKIND,
							 UTYPE,
							 Substring(DEPARTMENT_ID, 1, 2)                          AS DID,
							 Substring(DEPARTMENT_ID, 1, 4)                          AS DID1,
							 Substring(DEPARTMENT_ID, 1, 5)                          AS DEPARTMENT_ID,
							 DEP_DET_TYPE,
							 HEIP_EDU_SYSTEM,
							 HEIP_EDU_SYSTEM_NAME,
							 GENDER1,
							 STATUS                                                  AS ISRACE,
							 UNIVERSITY_KIND                                         AS D_1_COUNT,
							 UNIVERSITY_TYPE                                         AS D_2_COUNT,
							 UNIVERSITY_NAME                                         AS D_3_COUNT,
							 DEPARTMENT_NAME                                         AS D_5_COUNT,
							 DEP_DET_NAME                                            AS D_6_COUNT,
							 GENDER                                                  AS D_7_COUNT,
							 CASE WHEN STATUS = 'Y' THEN '原住民族學生' ELSE '非原住民族學生' END AS D_8_COUNT,
							 Sum(Isnull(NEW_1_COUNT, 0))      AS D_9_COUNT,
							 Sum(Isnull(NEW_2_COUNT, 0))      AS D_10_COUNT,
							 '該期未蒐集'      AS D_11_COUNT,
							 CAST(Sum(Isnull(NEW_4_COUNT, 0)) as char)      AS D_12_COUNT,
							 cast(Sum(Isnull(NEW_5_COUNT, 0)) as char)      AS D_13_COUNT,							         
							 Sum(Isnull(NEW_6_COUNT, 0))      AS D_14_COUNT,
							 Sum(Isnull(NEW_7_COUNT, 0))      AS D_15_COUNT,
							 Sum(Isnull(NEW_8_COUNT, 0))      AS D_16_COUNT,							 
							 CAST(Sum(Isnull(NEW_10_COUNT, 0)) AS CHAR)      AS D_17_COUNT,
							 CAST(Sum(Isnull(NEW_11_COUNT, 0)) AS CHAR)      AS D_18_COUNT,
							 CAST(Sum(Isnull(NEW_12_COUNT, 0)) AS CHAR)      AS D_19_COUNT,
							 CAST(Sum(Isnull(NEW_13_COUNT, 0)) AS CHAR)      AS D_20_COUNT,
							 CAST(Sum(Isnull(NEW_14_COUNT, 0)) AS CHAR)      AS D_21_COUNT,
							 CAST(Sum(Isnull(NEW_15_COUNT, 0)) AS CHAR)      AS D_22_COUNT,
							 Sum(Isnull(NEW_9_COUNT, 0))      AS D_23_COUNT,
							 Sum(Isnull(NEW_1_COUNT, 0)
													   + Isnull(NEW_2_COUNT, 0)
													   + Isnull(NEW_3_COUNT, 0)
													   + Isnull(NEW_4_COUNT, 0)
													   + Isnull(NEW_5_COUNT, 0)
													   + Isnull(NEW_6_COUNT, 0)
													   + Isnull(NEW_7_COUNT, 0)
													   + Isnull(NEW_8_COUNT, 0)
													   + Isnull(NEW_9_COUNT, 0)
													   + Isnull(NEW_10_COUNT, 0)
													   + Isnull(NEW_11_COUNT, 0)
													   + Isnull(NEW_12_COUNT, 0)
													   + Isnull(NEW_13_COUNT, 0)
													   + Isnull(NEW_14_COUNT, 0)
													   + Isnull(NEW_15_COUNT, 0))    AS D_24_COUNT,
							 Sum(Isnull(CHANGE_1_COUNT, 0))   AS D_25_COUNT,
							 Sum(Isnull(CHANGE_2_COUNT, 0))   AS D_26_COUNT,
							 Sum(Isnull(CHANGE_3_COUNT, 0))   AS D_27_COUNT,
							 cast(Sum(Isnull(CHANGE_5_COUNT, 0)) as char)   AS D_28_COUNT,
							 Sum(Isnull(CHANGE_4_COUNT, 0))   AS D_29_COUNT,
							 Sum(Isnull(CHANGE_1_COUNT, 0)
													   + Isnull(CHANGE_2_COUNT, 0)
													   + Isnull(CHANGE_3_COUNT, 0)
													   + Isnull(CHANGE_4_COUNT, 0)
													   + Isnull(CHANGE_5_COUNT, 0)) AS D_30_COUNT,
							 Sum(Isnull(TOTAL_1_COUNT, 0))    AS D_31_COUNT,
							 Sum(Isnull(TOTAL_2_COUNT, 0))    AS D_32_COUNT,
							 '該期未蒐集'    AS D_33_COUNT,							 
							 cast(Sum(Isnull(TOTAL_4_COUNT, 0)) as char)    AS D_34_COUNT,
							 cast(Sum(Isnull(TOTAL_5_COUNT, 0)) as char)    AS D_35_COUNT,
							 Sum(Isnull(TOTAL_6_COUNT, 0))    AS D_36_COUNT,
							 Sum(Isnull(TOTAL_7_COUNT, 0))    AS D_37_COUNT,
							 Sum(Isnull(TOTAL_8_COUNT, 0))    AS D_38_COUNT,							 
							 CAST(Sum(Isnull(TOTAL_10_COUNT, 0)) AS CHAR)    AS D_39_COUNT,
							 CAST(Sum(Isnull(TOTAL_11_COUNT, 0)) AS CHAR)    AS D_40_COUNT,
							 CAST(Sum(Isnull(TOTAL_12_COUNT, 0)) AS CHAR)    AS D_41_COUNT,
							 CAST(Sum(Isnull(TOTAL_13_COUNT, 0)) AS CHAR)    AS D_42_COUNT,
							 CAST(Sum(Isnull(TOTAL_14_COUNT, 0)) AS CHAR)    AS D_43_COUNT,
							 CAST(Sum(Isnull(TOTAL_15_COUNT, 0)) AS CHAR)    AS D_44_COUNT,
							 Sum(Isnull(TOTAL_9_COUNT, 0))    AS D_45_COUNT,
							 Sum(Isnull(TOTAL_1_COUNT, 0)
													   + Isnull(TOTAL_2_COUNT, 0)
													   + Isnull(TOTAL_3_COUNT, 0)
													   + Isnull(TOTAL_4_COUNT, 0)
													   + Isnull(TOTAL_5_COUNT, 0)
													   + Isnull(TOTAL_6_COUNT, 0)
													   + Isnull(TOTAL_7_COUNT, 0)
													   + Isnull(TOTAL_8_COUNT, 0)
													   + Isnull(TOTAL_9_COUNT, 0)
													   + Isnull(TOTAL_10_COUNT, 0)
													   + Isnull(TOTAL_11_COUNT, 0)
													   + Isnull(TOTAL_12_COUNT, 0)
													   + Isnull(TOTAL_13_COUNT, 0)
													   + Isnull(TOTAL_14_COUNT, 0)
													   + Isnull(TOTAL_15_COUNT, 0))  AS D_46_COUNT
							 ,SORTING_CODE, ACTIVE
	FROM   (SELECT RM.YEAR,
				   RM.SEMESTER,
				   S9.GENDER         AS GENDER1,
				   U.UNIVERSITY_ID,
				   U.UNIVERSITY_KIND AS UKIND,				   
				   CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
				   S9.ISCED_ID AS DEPARTMENT_ID,
				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
				   HES.HEIP_EDU_SYSTEM,
				   HES.HEIP_EDU_SYSTEM_NAME,
				   SL1.DATA_NAME     AS UNIVERSITY_KIND,				   
				   --SL2.DATA_NAME     AS UNIVERSITY_TYPE,
				   CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS UNIVERSITY_TYPE, 
				   U.UNIVERSITY_NAME,
				   S9.DEPARTMENT_NAME,
				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
				   SL.DATA_NAME      AS GENDER,
				   S9.STATUS,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT)
				   END               AS NEW_1_COUNT,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)
				   END               AS NEW_2_COUNT,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT)
				   END               AS NEW_3_COUNT,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)
				   END               AS NEW_4_COUNT,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)
				   END               AS NEW_5_COUNT,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)
				   END               AS NEW_6_COUNT,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
				   END               AS NEW_7_COUNT,
				   CASE
					 WHEN S9.TERM = 'NEW'
						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
				   END               AS NEW_8_COUNT
				   ,CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因兵役因素' THEN Sum(S9.COUNT) END AS NEW_10_COUNT
				   ,CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因出國因素' THEN Sum(S9.COUNT) END AS NEW_11_COUNT
				   ,CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因論文因素' THEN Sum(S9.COUNT) END AS NEW_12_COUNT
				   ,CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因適應不良因素' THEN Sum(S9.COUNT) END AS NEW_13_COUNT
				   ,CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因家人傷病因素' THEN Sum(S9.COUNT) END AS NEW_14_COUNT
				   ,CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '因考試訓練因素' THEN Sum(S9.COUNT) END AS NEW_15_COUNT
				   ,CASE WHEN S9.TERM = 'NEW' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END AS NEW_9_COUNT
				   ,CASE
					 WHEN S9.TERM = 'CHANGE'
						  AND SF.FACTOR_NAME = '因辦理復學' THEN Sum(S9.COUNT)
				   END               AS CHANGE_1_COUNT,
				   CASE
					 WHEN S9.TERM = 'CHANGE'
						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
				   END               AS CHANGE_2_COUNT,
				   CASE
					 WHEN S9.TERM = 'CHANGE'
						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
				   END               AS CHANGE_3_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '因退學因素' THEN Sum(S9.COUNT) END AS CHANGE_5_COUNT,
				   CASE WHEN S9.TERM = 'CHANGE' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END AS CHANGE_4_COUNT,				   
				   CASE
					 WHEN S9.TERM = 'TOTAL'
						  AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT)
				   END               AS TOTAL_1_COUNT,
				   CASE
					 WHEN S9.TERM = 'TOTAL'
						  AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)
				   END               AS TOTAL_2_COUNT,
				   CASE
					 WHEN S9.TERM = 'TOTAL'
						  AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT)
				   END               AS TOTAL_3_COUNT,
				   CASE
					 WHEN S9.TERM = 'TOTAL'
						  AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)
				   END               AS TOTAL_4_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)   END               AS TOTAL_5_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT) END               AS TOTAL_6_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)  END               AS TOTAL_7_COUNT,
				   CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)  END               AS TOTAL_8_COUNT
				   ,CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因兵役因素' THEN Sum(S9.COUNT) END AS TOTAL_10_COUNT
				   ,CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因出國因素' THEN Sum(S9.COUNT) END AS TOTAL_11_COUNT
				   ,CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因論文因素' THEN Sum(S9.COUNT) END AS TOTAL_12_COUNT
				   ,CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因適應不良因素' THEN Sum(S9.COUNT) END AS TOTAL_13_COUNT
				   ,CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因家人傷病因素' THEN Sum(S9.COUNT) END AS TOTAL_14_COUNT
				   ,CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '因考試訓練因素' THEN Sum(S9.COUNT) END AS TOTAL_15_COUNT
				   ,CASE WHEN S9.TERM = 'TOTAL' AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT) END AS TOTAL_9_COUNT
				   ,S9.ACTIVE
				   ,HES.SORTING_CODE
			FROM   dbo.SYS_RPT_STUDENT9 AS S9
				   INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON S9.GENDER = SL.DATA_ID AND SL.DATA_TYPE = 'GENDER'
				   INNER JOIN dbo.SYS_FACTOR AS SF ON S9.FACTOR = SF.FACTOR_ID AND SF.FACTOR_TYPE = 'Rest'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S9.DEP_DET_ID = SD.SYSTEM_DET_KEY
				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
			WHERE  ( U.ACTIVE = 'Y' ) AND ( SL.ACTIVE = 'Y' ) AND ( SF.ACTIVE = 'Y' ) AND ( SL1.ACTIVE = 'Y' ) AND ( SL2.ACTIVE = 'Y' ) AND ( SD.ACTIVE = 'Y' )
			AND U.UNIVERSITY_TYPE NOT IN ('Air') AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
			GROUP  BY S9.ISCED_ID, SD.SCHOOL_SYSTEM, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
					  SL1.DATA_NAME, SL2.DATA_NAME, U.UNIVERSITY_NAME, S9.DEPARTMENT_NAME, SD.SYSTEM_NAME,
					  HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME, SL.DATA_NAME, S9.STATUS, S9.TERM,
					  SF.FACTOR_NAME, S9.GENDER, RM.YEAR, RM.SEMESTER
					  ,HES.SORTING_CODE,S9.ACTIVE) AS A
					  where year not between 99 and 105
	GROUP  BY DEPARTMENT_ID, DEP_DET_TYPE, UNIVERSITY_ID, UKIND, UTYPE,
			  UNIVERSITY_KIND, UNIVERSITY_TYPE,  UNIVERSITY_NAME,  DEPARTMENT_NAME,
			  DEP_DET_NAME, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME, GENDER, STATUS,
			  GENDER1, YEAR, SEMESTER, ACTIVE,SORTING_CODE
)top1
ORDER  BY top1.YEAR,top1.SEMESTER, top1.UNIVERSITY_ID

/*舊學13*/
--select TOP (100) PERCENT *
--from (
--	SELECT  YEAR,
--							 SEMESTER,
--							 UNIVERSITY_ID,
--							 UKIND,
--							 UTYPE,
--							 Substring(DEPARTMENT_ID, 1, 2)                          AS DISCIPLINE_ID,
--							 Substring(DEPARTMENT_ID, 1, 4)                          AS CLASS_ID,
--							 DEPARTMENT_ID,
--							 DEP_DET_TYPE,
--							 HEIP_EDU_SYSTEM,
--							 HEIP_EDU_SYSTEM_NAME,
--							 GENDER1 AS GENDER,
--							 STATUS                                                  AS ISRACE,
--							 UNIVERSITY_KIND                                         AS D_1_COUNT,
--							 UNIVERSITY_TYPE                                         AS D_2_COUNT,
--							 UNIVERSITY_NAME                                         AS D_3_COUNT,
--							 DEPARTMENT_NAME                                         AS D_5_COUNT,
--							 DEP_DET_NAME                                            AS D_6_COUNT,
--							 GENDER                                                  AS D_7_COUNT,
--							 CASE
--							   WHEN STATUS = 'Y' THEN '原住民族學生'
--							   ELSE '非原住民族學生'
--							 END                                                     AS D_8_COUNT,
--							 Sum(Isnull(NEW_1_COUNT, 0))      AS D_9_COUNT,
--							 Sum(Isnull(NEW_2_COUNT, 0))      AS D_10_COUNT,
--							 Sum(Isnull(NEW_3_COUNT, 0))      AS D_11_COUNT,                         
--							 '該期未蒐集'      AS D_12_COUNT,
--							 '該期未蒐集'      AS D_13_COUNT,				                                 
--							 Sum(Isnull(NEW_6_COUNT, 0))      AS D_14_COUNT,
--							 Sum(Isnull(NEW_7_COUNT, 0))      AS D_15_COUNT,
--							 Sum(Isnull(NEW_8_COUNT, 0))      AS D_16_COUNT,
--							 Sum(Isnull(NEW_9_COUNT, 0))      AS D_17_COUNT,
--							 Sum(Isnull(NEW_1_COUNT, 0)
--													   + Isnull(NEW_2_COUNT, 0)
--													   + Isnull(NEW_3_COUNT, 0)
--													   + Isnull(NEW_4_COUNT, 0)
--													   + Isnull(NEW_5_COUNT, 0)
--													   + Isnull(NEW_6_COUNT, 0)
--													   + Isnull(NEW_7_COUNT, 0)
--													   + Isnull(NEW_8_COUNT, 0)
--													   + Isnull(NEW_9_COUNT, 0))    AS D_18_COUNT,
--							 Sum(Isnull(CHANGE_1_COUNT, 0))   AS D_19_COUNT,
--							 Sum(Isnull(CHANGE_2_COUNT, 0))   AS D_20_COUNT,
--							 Sum(Isnull(CHANGE_3_COUNT, 0))   AS D_21_COUNT,
--							 Sum(Isnull(CHANGE_4_COUNT, 0))   AS D_22_COUNT,
--							 Sum(Isnull(CHANGE_1_COUNT, 0)
--													   + Isnull(CHANGE_2_COUNT, 0)
--													   + Isnull(CHANGE_3_COUNT, 0)
--													   + Isnull(CHANGE_4_COUNT, 0)) AS D_23_COUNT,
--							 Sum(Isnull(TOTAL_1_COUNT, 0))    AS D_24_COUNT,
--							 Sum(Isnull(TOTAL_2_COUNT, 0))    AS D_25_COUNT,
--							 Sum(Isnull(TOTAL_3_COUNT, 0))    AS D_26_COUNT,
--							 '該期未蒐集'      AS D_27_COUNT,
--							 '該期未蒐集'      AS D_28_COUNT,                         
--							 Sum(Isnull(TOTAL_6_COUNT, 0))    AS D_29_COUNT,
--							 Sum(Isnull(TOTAL_7_COUNT, 0))    AS D_30_COUNT,
--							 Sum(Isnull(TOTAL_8_COUNT, 0))    AS D_31_COUNT,
--							 Sum(Isnull(TOTAL_9_COUNT, 0))    AS D_32_COUNT,
--							 Sum(Isnull(TOTAL_1_COUNT, 0)
--													   + Isnull(TOTAL_2_COUNT, 0)
--													   + Isnull(TOTAL_3_COUNT, 0)
--													   + Isnull(TOTAL_4_COUNT, 0)
--													   + Isnull(TOTAL_5_COUNT, 0)
--													   + Isnull(TOTAL_6_COUNT, 0)
--													   + Isnull(TOTAL_7_COUNT, 0)
--													   + Isnull(TOTAL_8_COUNT, 0)
--													   + Isnull(TOTAL_9_COUNT, 0))  AS D_33_COUNT,
--							 ACTIVE
--	FROM   (SELECT RM.YEAR,
--				   RM.SEMESTER,
--				   S9.GENDER         AS GENDER1,
--				   U.UNIVERSITY_ID,
--				   U.UNIVERSITY_KIND AS UKIND,
--				   U.UNIVERSITY_TYPE AS UTYPE,
--				   S9.DEPARTMENT_ID,
--				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
--				   HES.HEIP_EDU_SYSTEM,
--				   HES.HEIP_EDU_SYSTEM_NAME,
--				   SL1.DATA_NAME     AS UNIVERSITY_KIND,
--				   SL2.DATA_NAME     AS UNIVERSITY_TYPE,
--				   U.UNIVERSITY_NAME,
--				   S9.DEPARTMENT_NAME,
--				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
--				   SL.DATA_NAME      AS GENDER,
--				   S9.STATUS,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_1_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_2_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_3_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_4_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_5_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_6_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_7_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_8_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_9_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '因辦理復學' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_1_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_2_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_3_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_4_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_1_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_2_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_3_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_4_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_5_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_6_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_7_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_8_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_9_COUNT,
--				   S9.ACTIVE
--			FROM   dbo.SYS_RPT_STUDENT9 AS S9
--				   INNER JOIN dbo.SYS_RPT_MST AS RM
--						   ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
--				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U
--						   ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
--				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
--						   ON S9.GENDER = SL.DATA_ID
--							  AND SL.DATA_TYPE = 'GENDER'
--				   INNER JOIN dbo.SYS_FACTOR AS SF
--						   ON S9.FACTOR = SF.FACTOR_ID
--							  AND SF.FACTOR_TYPE = 'Rest'
--				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
--						   ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID
--							  AND SL1.DATA_TYPE = 'BUILD_TYPE'
--				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
--						   ON U.UNIVERSITY_TYPE = SL2.DATA_ID
--							  AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
--				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD
--						   ON S9.DEP_DET_ID = SD.SYSTEM_DET_KEY
--				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
--						   ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
--			WHERE  ( U.ACTIVE = 'Y' )
--				   AND ( SL.ACTIVE = 'Y' )
--				   AND ( SF.ACTIVE = 'Y' )
--				   AND ( SL1.ACTIVE = 'Y' )
--				   AND ( SL2.ACTIVE = 'Y' )
--				   AND ( SD.ACTIVE = 'Y' )
--			GROUP  BY S9.DEPARTMENT_ID,
--					  SD.SCHOOL_SYSTEM,
--					  U.UNIVERSITY_ID,
--					  U.UNIVERSITY_KIND,
--					  U.UNIVERSITY_TYPE,
--					  SL1.DATA_NAME,
--					  SL2.DATA_NAME,
--					  U.UNIVERSITY_NAME,
--					  S9.DEPARTMENT_NAME,
--					  SD.SYSTEM_NAME,
--					  HES.HEIP_EDU_SYSTEM,
--					  HES.HEIP_EDU_SYSTEM_NAME,
--					  SL.DATA_NAME,
--					  S9.STATUS,
--					  S9.TERM,
--					  SF.FACTOR_NAME,
--					  S9.GENDER,
--					  RM.YEAR,
--					  RM.SEMESTER,
--					  S9.ACTIVE) AS A
--					  where year between 99 and 104
--	GROUP  BY DEPARTMENT_ID,
--			  DEP_DET_TYPE,
--			  UNIVERSITY_ID,
--			  UKIND,
--			  UTYPE,
--			  UNIVERSITY_KIND,
--			  UNIVERSITY_TYPE,
--			  UNIVERSITY_NAME,
--			  DEPARTMENT_NAME,
--			  DEP_DET_NAME,
--			  HEIP_EDU_SYSTEM,
--			  HEIP_EDU_SYSTEM_NAME,
--			  GENDER,
--			  STATUS,
--			  GENDER1,
--			  YEAR,
--			  SEMESTER,
--			  ACTIVE
--	--ORDER  BY UNIVERSITY_ID 
--	UNION ALL


--	SELECT TOP (100) PERCENT YEAR,
--							 SEMESTER,
--							 UNIVERSITY_ID,
--							 UKIND,
--							 UTYPE,
--							 Substring(DEPARTMENT_ID, 1, 2)                          AS DID,
--							 Substring(DEPARTMENT_ID, 1, 4)                          AS DID1,
--							 Substring(DEPARTMENT_ID, 1, 5)                          AS DEPARTMENT_ID,
--							 DEP_DET_TYPE,
--							 HEIP_EDU_SYSTEM,
--							 HEIP_EDU_SYSTEM_NAME,
--							 GENDER1,
--							 STATUS                                                  AS ISRACE,
--							 UNIVERSITY_KIND                                         AS D_1_COUNT,
--							 UNIVERSITY_TYPE                                         AS D_2_COUNT,
--							 UNIVERSITY_NAME                                         AS D_3_COUNT,
--							 DEPARTMENT_NAME                                         AS D_5_COUNT,
--							 DEP_DET_NAME                                            AS D_6_COUNT,
--							 GENDER                                                  AS D_7_COUNT,
--							 CASE
--							   WHEN STATUS = 'Y' THEN '原住民族學生'
--							   ELSE '非原住民族學生'
--							 END                                                     AS D_8_COUNT,
--							 Sum(Isnull(NEW_1_COUNT, 0))      AS D_9_COUNT,
--							 Sum(Isnull(NEW_2_COUNT, 0))      AS D_10_COUNT,
--							 Sum(Isnull(NEW_3_COUNT, 0))      AS D_11_COUNT,
--							 CAST(Sum(Isnull(NEW_4_COUNT, 0)) as char)      AS D_12_COUNT,
--							 cast(Sum(Isnull(NEW_5_COUNT, 0)) as char)      AS D_13_COUNT,
--							 --case when NEW_4_COUNT is null then '該期未蒐集' else convert(Sum(NEW_4_COUNT),varchar) end AS D_12_COUNT,
--							 --case when NEW_5_COUNT is null then '該期未蒐集' else Sum(NEW_5_COUNT) end AS D_13_COUNT,                         
--							 Sum(Isnull(NEW_6_COUNT, 0))      AS D_14_COUNT,
--							 Sum(Isnull(NEW_7_COUNT, 0))      AS D_15_COUNT,
--							 Sum(Isnull(NEW_8_COUNT, 0))      AS D_16_COUNT,
--							 Sum(Isnull(NEW_9_COUNT, 0))      AS D_17_COUNT,
--							 Sum(Isnull(NEW_1_COUNT, 0)
--													   + Isnull(NEW_2_COUNT, 0)
--													   + Isnull(NEW_3_COUNT, 0)
--													   + Isnull(NEW_4_COUNT, 0)
--													   + Isnull(NEW_5_COUNT, 0)
--													   + Isnull(NEW_6_COUNT, 0)
--													   + Isnull(NEW_7_COUNT, 0)
--													   + Isnull(NEW_8_COUNT, 0)
--													   + Isnull(NEW_9_COUNT, 0))    AS D_18_COUNT,
--							 Sum(Isnull(CHANGE_1_COUNT, 0))   AS D_19_COUNT,
--							 Sum(Isnull(CHANGE_2_COUNT, 0))   AS D_20_COUNT,
--							 Sum(Isnull(CHANGE_3_COUNT, 0))   AS D_21_COUNT,
--							 Sum(Isnull(CHANGE_4_COUNT, 0))   AS D_22_COUNT,
--							 Sum(Isnull(CHANGE_1_COUNT, 0)
--													   + Isnull(CHANGE_2_COUNT, 0)
--													   + Isnull(CHANGE_3_COUNT, 0)
--													   + Isnull(CHANGE_4_COUNT, 0)) AS D_23_COUNT,
--							 Sum(Isnull(TOTAL_1_COUNT, 0))    AS D_24_COUNT,
--							 Sum(Isnull(TOTAL_2_COUNT, 0))    AS D_25_COUNT,
--							 Sum(Isnull(TOTAL_3_COUNT, 0))    AS D_26_COUNT,
--							 --'該期未蒐集'      AS D_27_COUNT,
--							 --'該期未蒐集'      AS D_28_COUNT,
--							 cast(Sum(Isnull(TOTAL_4_COUNT, 0)) as char)    AS D_27_COUNT,
--							 cast(Sum(Isnull(TOTAL_5_COUNT, 0)) as char)    AS D_28_COUNT,
--							 Sum(Isnull(TOTAL_6_COUNT, 0))    AS D_29_COUNT,
--							 Sum(Isnull(TOTAL_7_COUNT, 0))    AS D_30_COUNT,
--							 Sum(Isnull(TOTAL_8_COUNT, 0))    AS D_31_COUNT,
--							 Sum(Isnull(TOTAL_9_COUNT, 0))    AS D_32_COUNT,
--							 Sum(Isnull(TOTAL_1_COUNT, 0)
--													   + Isnull(TOTAL_2_COUNT, 0)
--													   + Isnull(TOTAL_3_COUNT, 0)
--													   + Isnull(TOTAL_4_COUNT, 0)
--													   + Isnull(TOTAL_5_COUNT, 0)
--													   + Isnull(TOTAL_6_COUNT, 0)
--													   + Isnull(TOTAL_7_COUNT, 0)
--													   + Isnull(TOTAL_8_COUNT, 0)
--													   + Isnull(TOTAL_9_COUNT, 0))  AS D_33_COUNT,
--							 ACTIVE
--	FROM   (SELECT RM.YEAR,
--				   RM.SEMESTER,
--				   S9.GENDER         AS GENDER1,
--				   U.UNIVERSITY_ID,
--				   U.UNIVERSITY_KIND AS UKIND,
--				   U.UNIVERSITY_TYPE AS UTYPE,
--				   S9.ISCED_ID AS DEPARTMENT_ID,
--				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
--				   HES.HEIP_EDU_SYSTEM,
--				   HES.HEIP_EDU_SYSTEM_NAME,
--				   SL1.DATA_NAME     AS UNIVERSITY_KIND,
--				   SL2.DATA_NAME     AS UNIVERSITY_TYPE,
--				   U.UNIVERSITY_NAME,
--				   S9.DEPARTMENT_NAME,
--				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
--				   SL.DATA_NAME      AS GENDER,
--				   S9.STATUS,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_1_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_2_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_3_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_4_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_5_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_6_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_7_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_8_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'NEW'
--						  AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT)
--				   END               AS NEW_9_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '因辦理復學' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_1_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_2_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_3_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'CHANGE'
--						  AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT)
--				   END               AS CHANGE_4_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因病因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_1_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_2_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因學業志趣因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_3_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_4_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_5_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_6_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_7_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_8_COUNT,
--				   CASE
--					 WHEN S9.TERM = 'TOTAL'
--						  AND SF.FACTOR_NAME = '其他因素' THEN Sum(S9.COUNT)
--				   END               AS TOTAL_9_COUNT,
--				   S9.ACTIVE
--			FROM   dbo.SYS_RPT_STUDENT9 AS S9
--				   INNER JOIN dbo.SYS_RPT_MST AS RM
--						   ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
--				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U
--						   ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
--				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL
--						   ON S9.GENDER = SL.DATA_ID
--							  AND SL.DATA_TYPE = 'GENDER'
--				   INNER JOIN dbo.SYS_FACTOR AS SF
--						   ON S9.FACTOR = SF.FACTOR_ID
--							  AND SF.FACTOR_TYPE = 'Rest'
--				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1
--						   ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID
--							  AND SL1.DATA_TYPE = 'BUILD_TYPE'
--				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2
--						   ON U.UNIVERSITY_TYPE = SL2.DATA_ID
--							  AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
--				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD
--						   ON S9.DEP_DET_ID = SD.SYSTEM_DET_KEY
--				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES
--						   ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
--			WHERE  ( U.ACTIVE = 'Y' )
--				   AND ( SL.ACTIVE = 'Y' )
--				   AND ( SF.ACTIVE = 'Y' )
--				   AND ( SL1.ACTIVE = 'Y' )
--				   AND ( SL2.ACTIVE = 'Y' )
--				   AND ( SD.ACTIVE = 'Y' )
--			GROUP  BY S9.ISCED_ID,
--					  SD.SCHOOL_SYSTEM,
--					  U.UNIVERSITY_ID,
--					  U.UNIVERSITY_KIND,
--					  U.UNIVERSITY_TYPE,
--					  SL1.DATA_NAME,
--					  SL2.DATA_NAME,
--					  U.UNIVERSITY_NAME,
--					  S9.DEPARTMENT_NAME,
--					  SD.SYSTEM_NAME,
--					  HES.HEIP_EDU_SYSTEM,
--					  HES.HEIP_EDU_SYSTEM_NAME,
--					  SL.DATA_NAME,
--					  S9.STATUS,
--					  S9.TERM,
--					  SF.FACTOR_NAME,
--					  S9.GENDER,
--					  RM.YEAR,
--					  RM.SEMESTER,
--					  S9.ACTIVE) AS A
--					  where year not between 99 and 104
--	GROUP  BY DEPARTMENT_ID,
--			  DEP_DET_TYPE,
--			  UNIVERSITY_ID,
--			  UKIND,
--			  UTYPE,
--			  UNIVERSITY_KIND,
--			  UNIVERSITY_TYPE,
--			  UNIVERSITY_NAME,
--			  DEPARTMENT_NAME,
--			  DEP_DET_NAME,
--			  HEIP_EDU_SYSTEM,
--			  HEIP_EDU_SYSTEM_NAME,
--			  GENDER,
--			  STATUS,
--			  GENDER1,
--			  YEAR,
--			  SEMESTER,
--			  ACTIVE
--)top1
--ORDER  BY top1.UNIVERSITY_ID 


 















```



