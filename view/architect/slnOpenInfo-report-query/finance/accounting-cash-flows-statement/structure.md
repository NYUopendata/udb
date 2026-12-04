# AccountingCashFlowsStatementController Structure

## Constructor 依賴

- `IAccountingCashFlowsStatementService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingCashFlowsStatementService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingCashFlowsStatementService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingCashFlowsStatementViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingCashFlowsStatementViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingCashFlowsStatementViewModel>

## DefinitionCollection

- `AccountingCashFlowsStatementDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingCashFlowsStatementDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingCashFlowsStatement"`
- `FormModel.DisplayForm` <- `"_PartialAccountingCashFlowsStatementList"`
- `FormModel.FilterForm` <- `"_PartialAccountingCashFlowsStatementFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingCashFlowsStatementDefinitionCollection`
- `FormModel.Entity` <- `new AccountingCashFlowsStatementViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPublicUniversityList()`

*最後更新：2026-07-09*
