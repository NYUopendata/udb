# StatUniversityPartTimeTeacherController Structure

## Constructor 依賴

- `IStatUniversityPartTimeTeacherService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityPartTimeTeacherService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityPartTimeTeacherService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityPartTimeTeacherViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityPartTimeTeacherViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityPartTimeTeacherDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityPartTimeTeacherDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityPartTimeTeacher"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityPartTimeTeacherList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityPartTimeTeacherFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statUniversityPartTimeTeacherDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityPartTimeTeacherViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
