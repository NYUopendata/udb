# StatRegularTeacherController Structure

## Constructor 依賴

- `IStatRegularTeacherService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatRegularTeacherService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatRegularTeacherService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatRegularTeacherViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatRegularTeacherViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatRegularTeacherViewModel>

## DefinitionCollection

- `StatRegularTeacherDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatRegularTeacherDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatRegularTeacher"`
- `FormModel.DisplayForm` <- `"_PartialStatRegularTeacherList"`
- `FormModel.FilterForm` <- `"_PartialStatRegularTeacherFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statRegularTeacherDefinitionCollection`
- `FormModel.Entity` <- `new StatRegularTeacherViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
