# AccountingPrivateCurrentExpenditureController Structure

## Constructor 依賴

- `IAccountingPrivateCurrentExpenditureService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateCurrentExpenditureService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateCurrentExpenditureService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateCurrentExpenditureViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateCurrentExpenditureViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateCurrentExpenditureViewModel>

## DefinitionCollection

- `AccountingPrivateCurrentExpenditureDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateCurrentExpenditureDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateCurrentExpenditure"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateCurrentExpenditureList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateCurrentExpenditureFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateCurrentExpenditureDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateCurrentExpenditureViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
