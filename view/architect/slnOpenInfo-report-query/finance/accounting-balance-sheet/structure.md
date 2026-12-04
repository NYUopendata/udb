# AccountingBalanceSheetController Structure

## Constructor 依賴

- `IAccountingBalanceSheetService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingBalanceSheetService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingBalanceSheetService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingBalanceSheetViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingBalanceSheetViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingBalanceSheetViewModel>

## DefinitionCollection

- `AccountingBalanceSheetDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingBalanceSheetDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingBalanceSheet"`
- `FormModel.DisplayForm` <- `"_PartialAccountingBalanceSheetList"`
- `FormModel.FilterForm` <- `"_PartialAccountingBalanceSheetFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingBalanceSheetDefinitionCollection`
- `FormModel.Entity` <- `new AccountingBalanceSheetViewModel()`

## ViewBag 指派

- `ViewBag.universityList` <- `DropDownList.GetUniversityList()`
- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPublicUniversityList()`

*最後更新：2026-07-09*
