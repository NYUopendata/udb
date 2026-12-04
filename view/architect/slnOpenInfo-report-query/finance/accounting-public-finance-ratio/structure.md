# AccountingPublicFinanceRatioController Structure

## Constructor 依賴

- `IAccountingPublicFinanceRatioService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPublicFinanceRatioService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPublicFinanceRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPublicFinanceRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPublicFinanceRatioViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPublicFinanceRatioViewModel>

## DefinitionCollection

- `AccountingPublicFinanceRatioDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPublicFinanceRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPublicFinanceRatio"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPublicFinanceRatioList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPublicFinanceRatioFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPublicFinanceRatioDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPublicFinanceRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPublicUniversityList()`

*最後更新：2026-07-09*
