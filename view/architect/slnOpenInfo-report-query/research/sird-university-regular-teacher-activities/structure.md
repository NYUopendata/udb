# SirdUniversityRegularTeacherActivitiesController Structure

## Constructor 依賴

- `ISirdUniversityRegularTeacherActivitiesService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdUniversityRegularTeacherActivitiesService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdUniversityRegularTeacherActivitiesService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityRegularTeacherActivitiesViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityRegularTeacherActivitiesViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdUniversityRegularTeacherActivitiesDefinitionCollection` -> 未解析

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityRegularTeacherActivities"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityRegularTeacherActivitiesList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityRegularTeacherActivitiesFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `; } public override string CardForm => string.Empty`
- `FormModel.Entity` <- `new SirdUniversityRegularTeacherActivitiesViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
