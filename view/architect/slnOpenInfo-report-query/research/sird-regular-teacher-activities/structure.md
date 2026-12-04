# SirdRegularTeacherActivitiesController Structure

## Constructor 依賴

- `ISirdRegularTeacherActivitiesService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdRegularTeacherActivitiesService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdRegularTeacherActivitiesService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdRegularTeacherActivitiesViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdRegularTeacherActivitiesViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdRegularTeacherActivitiesDefinitionCollection` -> 未解析

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdRegularTeacherActivities"`
- `FormModel.DisplayForm` <- `"_PartialSirdRegularTeacherActivitiesList"`
- `FormModel.FilterForm` <- `"_PartialSirdRegularTeacherActivitiesFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `; } public override string CardForm => string.Empty`
- `FormModel.Entity` <- `new SirdRegularTeacherActivitiesViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
