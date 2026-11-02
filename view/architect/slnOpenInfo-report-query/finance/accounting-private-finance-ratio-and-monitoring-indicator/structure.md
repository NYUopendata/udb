# AccountingPrivateFinanceRatioAndMonitoringIndicatorController Structure

## Constructor 依賴

- `IAccountingPrivateFinanceRatioAndMonitoringIndicatorService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateFinanceRatioAndMonitoringIndicatorService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateFinanceRatioAndMonitoringIndicatorService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateFinanceRatioAndMonitoringIndicator"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateFinanceRatioAndMonitoringIndicatorList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateFinanceRatioAndMonitoringIndicatorFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateFinanceRatioAndMonitoringIndicatorDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateFinanceRatioAndMonitoringIndicatorViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
