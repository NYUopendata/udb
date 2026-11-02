# SirdAssistancesForStudentResourceController Structure

## Constructor 依賴

- `ISirdAssistancesForStudentResourceService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdAssistancesForStudentResourceService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdAssistancesForStudentResourceService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdAssistancesForStudentResourceViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdAssistancesForStudentResourceViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdAssistancesForStudentResourceViewModel>

## DefinitionCollection

- `SirdAssistancesForStudentResourceDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdAssistancesForStudentResourceDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdAssistancesForStudentResource"`
- `FormModel.DisplayForm` <- `"_PartialSirdAssistancesForStudentResourceList"`
- `FormModel.FilterForm` <- `"_PartialSirdAssistancesForStudentResourceFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdAssistancesForStudentResourceDefinitionCollection`
- `FormModel.Entity` <- `new SirdAssistancesForStudentResourceViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
