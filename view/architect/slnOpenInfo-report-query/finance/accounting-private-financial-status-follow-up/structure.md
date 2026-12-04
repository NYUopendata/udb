# AccountingPrivateFinancialStatusFollowUpController Structure

## Constructor 依賴

- `IAccountingPrivateFinancialStatusFollowUpService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateFinancialStatusFollowUpService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateFinancialStatusFollowUpService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateFinancialStatusFollowUpViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateFinancialStatusFollowUpViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateFinancialStatusFollowUpViewModel>

## DefinitionCollection

- `AccountingPrivateFinancialStatusFollowUpDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateFinancialStatusFollowUpDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateFinancialStatusFollowUp"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateFinancialStatusFollowUpList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateFinancialStatusFollowUpFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateFinancialStatusFollowUpDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateFinancialStatusFollowUpViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
