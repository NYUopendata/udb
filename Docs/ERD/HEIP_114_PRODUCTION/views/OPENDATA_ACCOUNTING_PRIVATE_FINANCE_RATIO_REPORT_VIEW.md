# OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW {
    int YEAR
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_80 UNIVERSITY_NAME
    decimal_38_2 ACCUMULATED_DEFICIT
    varchar_20 ACCUMULATED_DEFICIT_LIGHT
    decimal_38_2 ASSET_EFFICIENCY
    varchar_20 ASSET_EFFICIENCY_LIGHT
    decimal_38_2 TUITION_INCOME
    varchar_20 TUITION_INCOME_LIGHT
    decimal_38_2 CASH_FLOW
    varchar_20 CASH_FLOW_LIGHT
    decimal_38_2 QUICK_RATIO
    varchar_20 QUICK_RATIO_LIGHT
    decimal_38_2 LIABILITIES
    varchar_20 LIABILITIES_LIGHT
    decimal_38_2 DEBT_INDEX
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    }
```


## CREATE VIEW


```sql



/*=========表========================================================
財2-5.私立學校財務相關比率-以「校」統計
AccountingPrivateFinanceRatio

=========來源=======================================================
select * from ACCOUNTING_FINANCIAL_RATIO

=========欄位數：-==================================================


=========修改記錄：==================================================
2018/11/21 宇傑
修改SBRD_UNIVERSITY_MTL來源取本地端sqlview OPENDATA_B_SBRD_UNIVERSITY_MTL
OPENDATA_B_SBRD_UNIVERSITY_MTL=>[IP].dbo.SBRD_UNIVERSITY_MTL 

2018/12/10 淙
學校類別新增宗教研修

2019/03/27 傑
修正命名D_5_COUNT~D_11_COUNT 
=========View=======================================================*/

Create  view [dbo].[OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW] as 
--select * 
--from [140.125.243.88].OpenInfo_Prod.[dbo].Tbl_Student_12


SELECT
x.YEAR
--,SEMESTER
,x.UNIVERSITY_ID
,x.BUILD_TYPE_ID
,x.UNIVERSITY_TYPE_ID
--, ISCED_ID
--, HEIP_SYSTEM_ID

, x.BUILD_TYPE_NAME
, x.UNIVERSITY_TYPE_NAME
, x.UNIVERSITY_NAME
--, ISCED_NAME
--, HEIP_SYSTEM_NAME

--,'項目' as D_5_COUNT
----累積餘絀比率(%)	資產效益率(%)	學雜費收入變動率(%)
--,'累積餘絀比率(%)' as D_6_COUNT
--,'資產效益率(%)' as D_7_COUNT
--,'學雜費收入變動率(%)' as D_8_COUNT

----現金流量比率(%)	速動比率(%)	負債變動率(%)	舉債指數
--,'現金流量比率(%)' as D_9_COUNT
--,'速動比率(%)' as D_10_COUNT
--,'負債變動率(%)' as D_11_COUNT
--,'舉債指數' as D_12_COUNT
,x.A as ACCUMULATED_DEFICIT--D_5_COUNT 
,y.A as ACCUMULATED_DEFICIT_LIGHT --D_5_COUNT_LIGHT
,x.B as ASSET_EFFICIENCY --D_6_COUNT
,y.B as ASSET_EFFICIENCY_LIGHT --D_6_COUNT_LIGHT
,x.C as TUITION_INCOME--D_7_COUNT
,y.C as TUITION_INCOME_LIGHT--D_7_COUNT_LIGHT
,x.D as CASH_FLOW--D_8_COUNT
,y.D as CASH_FLOW_LIGHT--D_8_COUNT_LIGHT
,x.E as QUICK_RATIO--D_9_COUNT
,y.E as QUICK_RATIO_LIGHT--D_9_COUNT_LIGHT
,x.F as LIABILITIES --D_10_COUNT
,y.F as LIABILITIES_LIGHT--D_10_COUNT_LIGHT
,x.G as DEBT_INDEX--D_11_COUNT
--,convert(decimal,0)as D_5_COUNT
--,'Red' as D_5_COUNT_LIGHT
--,convert(decimal,0)as D_6_COUNT
--,'Red' as D_6_COUNT_LIGHT
--,convert(decimal,0)as D_7_COUNT
--,'Red' as D_7_COUNT_LIGHT
--,convert(decimal,0)as D_8_COUNT
--,'Red' as D_8_COUNT_LIGHT
--,convert(decimal,0)as D_9_COUNT
--,'Red' as D_9_COUNT_LIGHT
--,convert(decimal,0)as D_10_COUNT
--,'Red' as D_10_COUNT_LIGHT
--,convert(decimal,0)as D_11_COUNT

, x.ACTIVE
--,'N'as ACTIVE

, x.SORTING_CODE
, x.UNIVERSITY_KEY

 from 

(
	SELECT *

	FROM
	(
	 select
	 YEAR,UNIVERSITY_ID, BUILD_TYPE_ID  
	 ,UNIVERSITY_TYPE_ID
	 ,BUILD_TYPE_NAME  
	 ,UNIVERSITY_TYPE_NAME
	 ,UNIVERSITY_NAME 
	 ,Ratio_TYPE
	 ,sum(A_Raio) as A_Raio
	 ,ACTIVE
	 ,SORTING_CODE
	 ,UNIVERSITY_KEY
	 from
	 (
	  SELECT
	  YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID  
	  , U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	  ,SL.DATA_NAME AS BUILD_TYPE_NAME  	  
	  ,SL1.DATA_NAME  AS UNIVERSITY_TYPE_NAME	  
	  , U.UNIVERSITY_NAME 
	  ,Ratio_TYPE
	  ,case when ITEM='RATIO' then ratio end  as A_Raio
	  --,case when item='LIGHT' and Ratio_TYPE='A' then value end as A_LIGHT 
	  ,AC.ACTIVE
	  ,0 as SORTING_CODE
	  , CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	  
	  FROM ACCOUNTING_FINANCIAL_RATIO AC
	  JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	  JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	  JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 	  
	  JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	  WHERE U.UNIVERSITY_TYPE !='Air'
	  GROUP BY
	  YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND
	  , U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
	  ,ac.ratio_type,ac.ITEM,ac.RATIO,ac.value
	  --, RATIO_TYPE
	  , AC.ACTIVE
	  , UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	 )top1
	 group by
	 YEAR,UNIVERSITY_ID, BUILD_TYPE_ID  
	 ,UNIVERSITY_TYPE_ID
	 ,BUILD_TYPE_NAME  
	 ,UNIVERSITY_TYPE_NAME
	 ,UNIVERSITY_NAME 
	 ,ACTIVE
	 ,SORTING_CODE
	 ,UNIVERSITY_KEY
	 ,Ratio_TYPE
	) AS p
	PIVOT
	(
	  MAX(A_Raio) FOR Ratio_TYPE IN ([A],[B],[C],[D],[E],[F],[G])
	) AS pt

)as x


,(
	SELECT *

	FROM
	(
	 SELECT 
	 YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID  
	 ,U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	 ,SL.DATA_NAME AS BUILD_TYPE_NAME  
	 ,SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	 , U.UNIVERSITY_NAME  
	 --,case when ITEM='LIGHT' and Ratio_TYPE='A'then value end  as A_LIGHT
	 --,case when item='LIGHT' and Ratio_TYPE='B' then value end as B_LIGHT
	 ,Ratio_TYPE
	 ,value
	 ,AC.ACTIVE
	 ,0 as SORTING_CODE
	 , CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	 FROM ACCOUNTING_FINANCIAL_RATIO AC
	 JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	 JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	 JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
	 JOIN SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	 WHERE U.UNIVERSITY_TYPE !='Air' and ITEM = 'LIGHT' --AND Ratio_TYPE='A'
	 GROUP BY
	 YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND
	 , U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
	 ,ac.ratio_type,ac.ITEM,ac.RATIO,ac.value
	 --, RATIO_TYPE
	 , AC.ACTIVE
	 , UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	 --ORDER BY UNIVERSITY_ID
	) AS p
	PIVOT
	(
	  MAX(VALUE) FOR Ratio_TYPE IN ([A],[B],[C],[D],[E],[F])
	) AS pt

)as y

where x.UNIVERSITY_ID=y.UNIVERSITY_ID and x.YEAR=y.YEAR


```



