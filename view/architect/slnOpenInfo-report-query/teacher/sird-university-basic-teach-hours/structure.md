# SirdUniversityBasicTeachHoursController Structure

## Constructor 依賴

- `ISirdUniversityBasicTeachHoursService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityBasicTeachHoursService.cs
  實作：未解析或由 DI/外部組態提供

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityBasicTeachHoursViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityBasicTeachHoursViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityBasicTeachHoursViewModel>

## DefinitionCollection

- `SirdUniversityBasicTeachHoursDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityBasicTeachHoursDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityBasicTeachHours"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityBasicTeachHoursList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityBasicTeachHoursFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityBasicTeachHoursDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityBasicTeachHoursViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
