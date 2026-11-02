# SirdAssistancesForStudentController Structure

## Constructor 依賴

- `ISirdAssistancesForStudentService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdAssistancesForStudentService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdAssistancesForStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdAssistancesForStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdAssistancesForStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdAssistancesForStudentViewModel>

## DefinitionCollection

- `SirdAssistancesForStudentDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdAssistancesForStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdAssistancesForStudent"`
- `FormModel.DisplayForm` <- `"_PartialSirdAssistancesForStudentList"`
- `FormModel.FilterForm` <- `"_PartialSirdAssistancesForStudentFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdAssistancesForStudentDefinitionCollection`
- `FormModel.Entity` <- `new SirdAssistancesForStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
