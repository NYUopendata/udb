# StatUniversityRegularTeacherController Structure

## Constructor 依賴

- `IStatUniversityRegularTeacherService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityRegularTeacherService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityRegularTeacherViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityRegularTeacherViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityRegularTeacherDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityRegularTeacherDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityRegularTeacher"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityRegularTeacherList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityRegularTeacherFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statUniversityRegularTeacherDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityRegularTeacherViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
