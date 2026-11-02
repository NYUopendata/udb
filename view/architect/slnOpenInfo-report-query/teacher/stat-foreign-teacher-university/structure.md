# StatForeignTeacherUniversityController Structure

## Constructor 依賴

- `IStatForeignTeacherUniversityService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatForeignTeacherUniversityService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatForeignTeacherUniversityService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatForeignTeacherUniversityViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatForeignTeacherUniversityViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatForeignTeacherUniversityDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatForeignTeacherUniversityDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatForeignTeacherUniversity"`
- `FormModel.DisplayForm` <- `"_PartialStatForeignTeacherUniversityList"`
- `FormModel.FilterForm` <- `"_PartialStatForeignTeacherUniversityFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statUniversityForeignTeacherDefinitionCollection`
- `FormModel.Entity` <- `new StatForeignTeacherUniversityViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
