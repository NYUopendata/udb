# AccountingPrivateFinanceUrlController Structure

## Constructor 依賴

- `IAccountingPrivateFinanceUrlService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateFinanceUrlService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateFinanceUrlService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateFinanceUrlViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateFinanceUrlViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateFinanceUrlViewModel>

## DefinitionCollection

- `AccountingPrivateFinanceUrlDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateFinanceUrlDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateFinanceUrl"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateFinanceUrlList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateFinanceUrlFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateFinanceUrlDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateFinanceUrlViewModel()`

## ViewBag 指派

- `ViewBag.UpdateTime` <- `_accountingFinanceUrlService.GetFinUrlUpdateTime()`
- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
