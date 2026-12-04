# StatUniversityRegularTeacherYearRatioController Structure

## Constructor 依賴

- `IStatUniversityRegularTeacherYearRatioService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityRegularTeacherYearRatioService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherYearRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityRegularTeacherYearRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityRegularTeacherYearRatioViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityRegularTeacherYearRatioDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityRegularTeacherYearRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityRegularTeacherYearRatio"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityRegularTeacherYearRatioList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityRegularTeacherYearRatioFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statUniversityRegularTeacherYearRatioDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityRegularTeacherYearRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(new List<int>() { 109 }, "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
