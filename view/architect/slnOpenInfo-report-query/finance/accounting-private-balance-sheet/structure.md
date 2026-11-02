# AccountingPrivateBalanceSheetController Structure

## Constructor 依賴

- `IAccountingPrivateBalanceSheetService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateBalanceSheetService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateBalanceSheetService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateBalanceSheetViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateBalanceSheetViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateBalanceSheetViewModel>

## DefinitionCollection

- `AccountingPrivateBalanceSheetDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateBalanceSheetDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateBalanceSheet"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateBalanceSheetList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateBalanceSheetFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `AccountingPrivateBalanceSheetDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateBalanceSheetViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
