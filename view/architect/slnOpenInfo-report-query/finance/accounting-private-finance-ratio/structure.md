# AccountingPrivateFinanceRatioController Structure

## Constructor 依賴

- `IAccountingPrivateFinanceRatioService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateFinanceRatioService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateFinanceRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateFinanceRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateFinanceRatioViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateFinanceRatioViewModel>

## DefinitionCollection

- `AccountingPrivateFinanceRatioDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateFinanceRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateFinanceRatio"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateFinanceRatioList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateFinanceRatioFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateFinanceRatioDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateFinanceRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
