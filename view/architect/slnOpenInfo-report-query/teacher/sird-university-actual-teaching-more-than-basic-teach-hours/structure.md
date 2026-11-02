# SirdUniversityActualTeachingMoreThanBasicTeachHoursController Structure

## Constructor 依賴

- `ISirdUniversityActualTeachingMoreThanBasicTeachHoursService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityActualTeachingMoreThanBasicTeachHoursService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityActualTeachingMoreThanBasicTeachHoursService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel>

## DefinitionCollection

- `SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityActualTeachingMoreThanBasicTeachHours"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityActualTeachingMoreThanBasicTeachHoursList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityActualTeachingMoreThanBasicTeachHoursFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityActualTeachingMoreThanBasicTeachHoursViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
