# StatUniversityRegularTeacherPreparedByAgeController Structure

## Constructor 依賴

- `IStatUniversityRegularTeacherPreparedByAgeService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityRegularTeacherPreparedByAgeService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherPreparedByAgeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityRegularTeacherPreparedByAgeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityRegularTeacherPreparedByAgeViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityRegularTeacherPreparedByAgeDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityRegularTeacherPreparedByAgeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityRegularTeacherPreparedByAge"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityRegularTeacherPreparedByAgeList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityRegularTeacherPreparedByAgeFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityRegularTeacherPreparedByAgeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.PreparedByList` <- `SystemComboBoxList.GetPreparedByList()`
- `ViewBag.AgeRangeList` <- `SystemComboBoxList.GetAgeRangeList()`

*最後更新：2026-07-09*
