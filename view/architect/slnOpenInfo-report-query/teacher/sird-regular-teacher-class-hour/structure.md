# SirdRegularTeacherClassHourController Structure

## Constructor 依賴

- `ISirdRegularTeacherClassHourService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdRegularTeacherClassHourService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdRegularTeacherClassHourService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdRegularTeacherClassHourViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdRegularTeacherClassHourViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdRegularTeacherClassHourDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdRegularTeacherClassHourDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdRegularTeacherClassHour"`
- `FormModel.DisplayForm` <- `"_PartialSirdRegularTeacherClassHourList"`
- `FormModel.FilterForm` <- `"_PartialSirdRegularTeacherClassHourFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdRegularTeacherClassHourDefinitionCollection`
- `FormModel.Entity` <- `new SirdRegularTeacherClassHourViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
