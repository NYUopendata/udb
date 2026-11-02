# AccountingPrivateCashFlowsStatementController Structure

## Constructor 依賴

- `IAccountingPrivateCashFlowsStatementService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateCashFlowsStatementService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateCashFlowsStatementService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateCashFlowsStatementViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateCashFlowsStatementViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateCashFlowsStatementViewModel>

## DefinitionCollection

- `AccountingPrivateCashFlowsStatementDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateCashFlowsStatementDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateCashFlowsStatement"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateCashFlowsStatementList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateCashFlowsStatementFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateCashFlowsStatementDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateCashFlowsStatementViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
