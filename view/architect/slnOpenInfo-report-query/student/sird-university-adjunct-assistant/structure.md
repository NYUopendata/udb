# SirdUniversityAdjunctAssistantController Structure

## Constructor 依賴

- `ISirdUniversityAdjunctAssistantService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdUniversityAdjunctAssistantService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdUniversityAdjunctAssistantService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityAdjunctAssistantViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityAdjunctAssistantViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityAdjunctAssistantViewModel>

## DefinitionCollection

- `SirdUniversityAdjunctAssistantDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityAdjunctAssistantDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityAdjunctAssistant"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityAdjunctAssistantList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityAdjunctAssistantFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityAdjunctAssistantViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
