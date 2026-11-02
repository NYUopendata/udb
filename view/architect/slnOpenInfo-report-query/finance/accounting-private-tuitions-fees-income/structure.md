# AccountingPrivateTuitionsFeesIncomeController Structure

## Constructor 依賴

- `IAccountingPrivateTuitionsFeesIncomeService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateTuitionsFeesIncomeService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateTuitionsFeesIncomeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateTuitionsFeesIncomeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateTuitionsFeesIncomeViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateTuitionsFeesIncomeViewModel>

## DefinitionCollection

- `AccountingPrivateTuitionsFeesIncomeDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateTuitionsFeesIncomeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateTuitionsFeesIncome"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateTuitionsFeesIncomeList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateTuitionsFeesIncomeFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateTuitionsFeesIncomeDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateTuitionsFeesIncomeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
