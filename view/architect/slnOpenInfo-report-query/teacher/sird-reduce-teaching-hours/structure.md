# SirdReduceTeachingHoursController Structure

## Constructor 依賴

- `ISirdReduceTeachingHoursService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdReduceTeachingHoursService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdReduceTeachingHoursService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdReduceTeachingHoursViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdReduceTeachingHoursViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdReduceTeachingHoursViewModel>

## DefinitionCollection

- `SirdReduceTeachingHoursDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdReduceTeachingHoursDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdReduceTeachingHours"`
- `FormModel.DisplayForm` <- `"_PartialSirdReduceTeachingHoursList"`
- `FormModel.FilterForm` <- `"_PartialSirdReduceTeachingHoursFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdReduceTeachingHoursDefinitionCollection`
- `FormModel.Entity` <- `new SirdReduceTeachingHoursViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
