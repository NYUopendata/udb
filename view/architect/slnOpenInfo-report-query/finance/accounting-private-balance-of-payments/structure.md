# AccountingPrivateBalanceOfPaymentsController Structure

## Constructor 依賴

- `IAccountingPrivateBalanceOfPaymentsService`
  介面：IP_Web.Domain.Finance/ServiceLayer/Interface/IAccountingPrivateBalanceOfPaymentsService.cs
  實作：IP_Web.Domain.Finance/ServiceLayer/AccountingPrivateBalanceOfPaymentsService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<AccountingPrivateBalanceOfPaymentsViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<AccountingPrivateBalanceOfPaymentsViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<AccountingPrivateBalanceOfPaymentsViewModel>

## DefinitionCollection

- `AccountingPrivateBalanceOfPaymentsDefinitionCollection` -> IP_Web.Domain.Finance/ServiceLayer/StatDefinition/AccountingPrivateBalanceOfPaymentsDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"AccountingPrivateBalanceOfPayments"`
- `FormModel.DisplayForm` <- `"_PartialAccountingPrivateBalanceOfPaymentsList"`
- `FormModel.FilterForm` <- `"_PartialAccountingPrivateBalanceOfPaymentsFilter"`
- `FormModel.RptType` <- `"財務類"`
- `FormModel.DefinitionCollection` <- `accountingPrivateBalanceOfPaymentsDefinitionCollection`
- `FormModel.Entity` <- `new AccountingPrivateBalanceOfPaymentsViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
