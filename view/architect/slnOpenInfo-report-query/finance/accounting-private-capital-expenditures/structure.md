# AccountingPrivateCapitalExpendituresController Structure

## Constructor 依賴

- `IAccountingPrivateCapitalExpendituresService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateCapitalExpendituresService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateCapitalExpendituresService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateCapitalExpendituresViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateCapitalExpendituresViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateCapitalExpendituresViewModel>

## DefinitionCollection

- `AccountingPrivateCapitalExpendituresDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateCapitalExpendituresDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateCapitalExpenditures"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateCapitalExpendituresList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateCapitalExpendituresFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateCapitalExpendituresDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateCapitalExpendituresViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
