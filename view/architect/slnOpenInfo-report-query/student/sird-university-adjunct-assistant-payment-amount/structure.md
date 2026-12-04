# SirdUniversityAdjunctAssistantPaymentAmountController Structure

## Constructor 依賴

- `ISirdUniversityAdjunctAssistantService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdUniversityAdjunctAssistantService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdUniversityAdjunctAssistantService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityAdjunctAssistantPaymentAmountViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityAdjunctAssistantPaymentAmountViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityAdjunctAssistantPaymentAmountViewModel>

## DefinitionCollection

- `SirdUniversityAdjunctAssistantPaymentAmountDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityAdjunctAssistantPaymentAmountDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityAdjunctAssistantPaymentAmount"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityAdjunctAssistantPaymentAmountList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityAdjunctAssistantPaymentAmountFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityAdjunctAssistantPaymentAmountViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.monthList` <- `SystemComboBoxList.GetMonthList()`

*最後更新：2026-07-09*
