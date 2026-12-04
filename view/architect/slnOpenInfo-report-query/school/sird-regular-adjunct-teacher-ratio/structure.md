# SirdRegularAdjunctTeacherRatioController Structure

## Constructor 依賴

- `ISirdRegularAdjunctTeacherRatioService`
  介面：未解析
  實作：IP_Web.Domain.School/ServiceLayer/Interface/SirdRegularAdjunctTeacherRatioService.cs, IP_Web.Domain.School/ServiceLayer/SirdRegularAdjunctTeacherRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdRegularAdjunctTeacherRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdRegularAdjunctTeacherRatioViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdRegularAdjunctTeacherRatioViewModel>

## DefinitionCollection

- `SirdRegularAdjunctTeacherRatioDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdRegularAdjunctTeacherRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdRegularAdjunctTeacherRatio"`
- `FormModel.DisplayForm` <- `"_PartialSirdRegularAdjunctTeacherRatioList"`
- `FormModel.FilterForm` <- `"_PartialSirdRegularAdjunctTeacherRatioFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `SirdRegularAdjunctTeacherRatioDefinitionCollection`
- `FormModel.Entity` <- `new SirdRegularAdjunctTeacherRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.semesterList` <- `DropDownList.GetSemesterList()`

*最後更新：2026-07-09*
