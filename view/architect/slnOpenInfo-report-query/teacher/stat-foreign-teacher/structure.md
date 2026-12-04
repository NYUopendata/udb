# StatForeignTeacherController Structure

## Constructor 依賴

- `IStatForeignTeacherService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatForeignTeacherService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatForeignTeacherService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatForeignTeacherViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatForeignTeacherViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatForeignTeacherViewModel>

## DefinitionCollection

- `StatForeignTeacherDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatForeignTeacherDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatForeignTeacher"`
- `FormModel.DisplayForm` <- `"_PartialStatForeignTeacherList"`
- `FormModel.FilterForm` <- `"_PartialStatForeignTeacherFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statForeignTeacherDefinitionCollection`
- `FormModel.Entity` <- `new StatForeignTeacherViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
