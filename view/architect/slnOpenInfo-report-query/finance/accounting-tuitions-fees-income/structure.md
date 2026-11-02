# AccountingTuitionsFeesIncomeController Structure

## Constructor 依賴

- `IAccountingTuitionsFeesIncomeService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingTuitionsFeesIncomeService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingTuitionsFeesIncomeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingTuitionsFeesIncomeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingTuitionsFeesIncomeViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingTuitionsFeesIncomeViewModel>

## DefinitionCollection

- `AccountingTuitionsFeesIncomeDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingTuitionsFeesIncomeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingTuitionsFeesIncome"`
- `FormModel.DisplayForm` <- `"_PartialAccountingTuitionsFeesIncomeList"`
- `FormModel.FilterForm` <- `"_PartialAccountingTuitionsFeesIncomeFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingTuitionsFeesIncomeDefinitionCollection`
- `FormModel.Entity` <- `new AccountingTuitionsFeesIncomeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPublicUniversityList()`

*最後更新：2026-07-09*
