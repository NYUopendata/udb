# SirdActualTeachingMoreThanBasicTeachHoursController Structure

## Constructor 依賴

- `ISirdActualTeachingMoreThanBasicTeachHoursService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdActualTeachingMoreThanBasicTeachHoursService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdActualTeachingMoreThanBasicTeachHoursService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdActualTeachingMoreThanBasicTeachHoursViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdActualTeachingMoreThanBasicTeachHoursViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdActualTeachingMoreThanBasicTeachHoursViewModel>

## DefinitionCollection

- `SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdActualTeachingMoreThanBasicTeachHours"`
- `FormModel.DisplayForm` <- `"_PartialSirdActualTeachingMoreThanBasicTeachHoursList"`
- `FormModel.FilterForm` <- `"_PartialSirdActualTeachingMoreThanBasicTeachHoursFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection`
- `FormModel.Entity` <- `new SirdActualTeachingMoreThanBasicTeachHoursViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
