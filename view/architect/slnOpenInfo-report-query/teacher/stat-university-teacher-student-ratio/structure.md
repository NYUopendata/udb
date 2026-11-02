# StatUniversityTeacherStudentRatioController Structure

## Constructor 依賴

- `IStatUniversityTeacherStudentRatioService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityTeacherStudentRatioService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityTeacherStudentRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityTeacherStudentRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityTeacherStudentRatioViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatUniversityTeacherStudentRatioViewModel>

## DefinitionCollection

- `StatUniversityTeacherStudentRatioDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityTeacherStudentRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityTeacherStudentRatio"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityTeacherStudentRatioList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityTeacherStudentRatioFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statUniversityTeacherStudentRatioDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityTeacherStudentRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
