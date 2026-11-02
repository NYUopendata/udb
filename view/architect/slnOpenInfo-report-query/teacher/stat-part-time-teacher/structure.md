# StatPartTimeTeacherController Structure

## Constructor 依賴

- `IStatPartTimeTeacherService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatPartTimeTeacherService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatPartTimeTeacherService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatPartTimeTeacherViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatPartTimeTeacherViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatPartTimeTeacherViewModel>

## DefinitionCollection

- `StatPartTimeTeacherDefinitionCollection` -> 未解析

## FormModel 指派

- `FormModel.ControllerName` <- `"StatPartTimeTeacher"`
- `FormModel.DisplayForm` <- `"_PartialStatPartTimeTeacherList"`
- `FormModel.FilterForm` <- `"_PartialStatPartTimeTeacherFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statPartTimeTeacherDefinitionCollection`
- `FormModel.Entity` <- `new StatPartTimeTeacherViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
