# AccountingPublicFinancialStatusFollowUpController Structure

## Constructor 依賴

- `IAccountingPublicFinancialStatusFollowUpService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPublicFinancialStatusFollowUpService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPublicFinancialStatusFollowUpService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPublicFinancialStatusFollowUpViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPublicFinancialStatusFollowUpViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPublicFinancialStatusFollowUpViewModel>

## DefinitionCollection

- `AccountingPublicFinancialStatusFollowUpDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPublicFinancialStatusFollowUpDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPublicFinancialStatusFollowUp"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPublicFinancialStatusFollowUpList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPublicFinancialStatusFollowUpFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPublicFinancialStatusFollowUpDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPublicFinancialStatusFollowUpViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPublicUniversityList()`

*最後更新：2026-07-09*
