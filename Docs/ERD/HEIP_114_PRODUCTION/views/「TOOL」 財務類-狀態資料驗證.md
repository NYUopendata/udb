# 「TOOL」 財務類-狀態資料驗證

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」 財務類-狀態資料驗證 {
    varchar_5 A11Tcount
    varchar_5 A11check
    varchar_5 A12Tcount
    varchar_5 A12check
    varchar_5 A13Tcount
    varchar_5 A13check
    varchar_5 A14Tcount
    varchar_5 A15Tcount
    varchar_5 A15check
    varchar_5 A16Tcount
    varchar_5 A16check
    varchar_5 A25Tcount
    varchar_5 A25check
    varchar_5 A26Tcount
    varchar_5 A26check
    varchar_5 A27Tcount
    varchar_5 A27check
    varchar_5 A28Tcount
    varchar_5 A28check
    varchar_5 A29Tcount
    varchar_5 A29check
    varchar_5 A210Tcount
    varchar_5 A210check
    }
```


## CREATE VIEW


```sql



create view [dbo].[「Tool」 財務類-狀態資料驗證]as 
select top(1)
--財1-1 國立學校可用資金、本年度現金增減情形-以「校」統計
--OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW
case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW where ACTIVE='Y') 
then 'ok:'  else 'false' end as 'A11Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW where ACTIVE='Y' )
then 'ok' else 'false' end as 'A11check'

--財1-2 國立學校學雜費收入占總收入比率-以「校」統計
--OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A12Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW where ACTIVE='N')=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW  where ACTIVE='Y')
then 'ok' else 'false' end as 'A12check'

--財1-3 國立學校負債占總資產比率-以「校」統計
--OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A13Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A13check'

--財1-4 .國立學校財務報表公告網址
--OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A14Tcount' 
--,case when 
--select * from OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW
--(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW where ACTIVE='N' )=
--(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW where ACTIVE='Y')
--then 'ok' else 'false' end as 'A13check'

--財1-5.國立學校財務相關比率-以「校」統計
--OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A15Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A15check'

--財1-6.查核國立各校財務狀況結果及追蹤辦理情形-以「校」統計
--OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A16Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A16check'

--財2-1.私立學校可用資金、本學年現金增減情形-以「校」統計
--OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW

--財2-2.私立學校學雜費收入占總收入比率-以「校」統計
--OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW

--財2-3.私立學校負債占總資產比率-以「校」統計
--OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW

--財2-4.私立學校財務報表公告網址
--OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW

--財2-5.私立學校財務相關比率-以「校」統計
--OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A25Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A25check'

--財2-6.私立學校各項收入情形-以「校」統計
--OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW
--select * from HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW where ACTIVE='N'
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW where ACTIVE='Y')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A26Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW where ACTIVE='Y' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A26check'

--財2-7.私立學校各項經常支出情形-以「校」統計
--OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW where ACTIVE='Y')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A27Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW where ACTIVE='Y' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A27check'

--財2-8.私立學校各項資本支出情形-以「校」統計
--OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW where ACTIVE='Y')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A28Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW where ACTIVE='Y' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A28check'


--財2-9.查核私立各校財務狀況結果及追蹤辦理情形-以「校」統計
--AccountingPrivateFinancialStatusFollowUp
--OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A29Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A29check'

--財2-10.私立學校收支餘絀情形表-以「校」統計
--AccountingPrivateBalanceOfPayments
--OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW
,case when 
(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW where ACTIVE='N')=
(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW where ACTIVE='Y') 
then 'ok'  else 'false' end as 'A210Tcount' 
,case when 
(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW where ACTIVE='N' )=
(select Sum(D_5_COUNT) from  HEIP_TEST.dbo.OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW where ACTIVE='Y')
then 'ok' else 'false' end as 'A210check'

from 
HEIP.[dbo].OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW



--Select @@version

--select * from SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS


--(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW where ACTIVE='N') as A11count
--,(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW where ACTIVE='Y') as A11Tcount 


----財1-3
--,(select count(*) from HEIP.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW where ACTIVE='N') as A13count
--,(select count(*) from HEIP_TEST.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW where ACTIVE='Y') as A13Tcount 
--,case when 
--(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW )=
--(select Sum(D_5_COUNT) from  HEIP.dbo.OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW )
--then 'ok' else 'false' end as 'A13check'

```



