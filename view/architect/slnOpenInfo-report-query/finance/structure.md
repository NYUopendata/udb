# 財務類 Structure

## Summary

| 指標 | 數值 |
|---|---:|
| controller 數量 | 19 |
| `ReportBaseController` 家族 | 19 |
| `FilterBaseController` 家族 | 0 |
| 可見 `DefinitionCollection` 類型數 | 17 |
| 可見 domain service 介面數 | 17 |

## 共通結構

- constructor 通常注入：
  - 類別專屬 `I*Service`
  - `IReadOnlyAppService<TViewModel>`
  - `IStatCardAppService<TViewModel>`
  - `IReadOnlyReportModel<TViewModel>`
  - `*DefinitionCollection`
- 建構子通常設定：
  - `FormModel.ControllerName`
  - `FormModel.DisplayForm`
  - `FormModel.FilterForm`
  - `FormModel.RptType`
  - `FormModel.DefinitionCollection`

## 代表性 service 介面

- `IAccountingBalanceSheetService`
- `IAccountingCashFlowsStatementService`
- `IAccountingFinanceUrlService`
- `IAccountingPrivateBalanceOfPaymentsService`
- `IAccountingPrivateBalanceSheetService`
- `IAccountingPrivateCapitalExpendituresService`
- `IAccountingPrivateCashFlowsStatementService`
- `IAccountingPrivateCurrentExpenditureService`
- `IAccountingPrivateFinanceRatioAndMonitoringIndicatorService`
- `IAccountingPrivateFinanceRatioService`
- `IAccountingPrivateFinanceUrlService`
- `IAccountingPrivateFinancialStatusFollowUpService`
- `IAccountingPrivateIncomeService`
- `IAccountingPrivateTuitionsFeesIncomeService`
- `IAccountingPublicFinanceRatioService`
- `IAccountingPublicFinancialStatusFollowUpService`
- `IAccountingTuitionsFeesIncomeService`

## 代表性 DefinitionCollection

- `AccountingBalanceSheetDefinitionCollection`
- `AccountingCashFlowsStatementDefinitionCollection`
- `AccountingFinanceUrlDefinitionCollection`
- `AccountingPrivateBalanceOfPaymentsDefinitionCollection`
- `AccountingPrivateBalanceSheetDefinitionCollection`
- `AccountingPrivateCapitalExpendituresDefinitionCollection`
- `AccountingPrivateCashFlowsStatementDefinitionCollection`
- `AccountingPrivateCurrentExpenditureDefinitionCollection`
- `AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection`
- `AccountingPrivateFinanceRatioDefinitionCollection`
- `AccountingPrivateFinanceUrlDefinitionCollection`
- `AccountingPrivateFinancialStatusFollowUpDefinitionCollection`
- `AccountingPrivateIncomeDefinitionCollection`
- `AccountingPrivateTuitionsFeesIncomeDefinitionCollection`
- `AccountingPublicFinanceRatioDefinitionCollection`
- `AccountingPublicFinancialStatusFollowUpDefinitionCollection`
- `AccountingTuitionsFeesIncomeDefinitionCollection`

*最後更新：2026-07-09*
