# SirdUniversityReduceTeachingHoursController Structure

## Constructor 依賴

- `ISirdUniversityReduceTeachingHoursService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityReduceTeachingHoursService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityReduceTeachingHoursService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityReduceTeachingHoursViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityReduceTeachingHoursViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityReduceTeachingHoursViewModel>

## DefinitionCollection

- `SirdUniversityReduceTeachingHoursDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityReduceTeachingHoursDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityReduceTeachingHours"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityReduceTeachingHoursList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityReduceTeachingHoursFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityReduceTeachingHoursDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityReduceTeachingHoursViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
