# AccountingPrivateIncomeController Structure

## Constructor 依賴

- `IAccountingPrivateIncomeService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateIncomeService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateIncomeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateIncomeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateIncomeViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateIncomeViewModel>

## DefinitionCollection

- `AccountingPrivateIncomeDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateIncomeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateIncome"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateIncomeList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateIncomeFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateIncomeDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateIncomeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
