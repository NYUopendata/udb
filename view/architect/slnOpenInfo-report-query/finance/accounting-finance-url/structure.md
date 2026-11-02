# AccountingFinanceUrlController Structure

## Constructor 依賴

- `IAccountingFinanceUrlService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingFinanceUrlService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingFinanceUrlService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPublicFinanceUrlViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPublicFinanceUrlViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPublicFinanceUrlViewModel>

## DefinitionCollection

- `AccountingFinanceUrlDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingFinanceUrlDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingFinanceUrl"`
- `FormModel.DisplayForm` <- `"_PartialAccountingFinanceUrlList"`
- `FormModel.FilterForm` <- `"_PartialAccountingFinanceUrlFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingFinanceUrlDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPublicFinanceUrlViewModel()`

## ViewBag 指派

- `ViewBag.UpdateTime` <- `FinanceUrl.GetFinUrlUpdateTime()`
- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPublicUniversityList()`

*最後更新：2026-07-09*
