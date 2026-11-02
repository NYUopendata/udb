# SirdUniversityRegularTeacherClassHourController Structure

## Constructor 依賴

- `ISirdUniversityRegularTeacherClassHourService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityRegularTeacherClassHourService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityRegularTeacherClassHourService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityRegularTeacherClassHourViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityRegularTeacherClassHourViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityRegularTeacherClassHourViewModel>

## DefinitionCollection

- `SirdUniversityRegularTeacherClassHourDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityRegularTeacherClassHourDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityRegularTeacherClassHour"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityRegularTeacherClassHourList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityRegularTeacherClassHourFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityRegularTeacherClassHourDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityRegularTeacherClassHourViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
