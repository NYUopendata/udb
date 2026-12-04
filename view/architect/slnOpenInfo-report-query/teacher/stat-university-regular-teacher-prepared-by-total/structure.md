# StatUniversityRegularTeacherPreparedByTotalController Structure

## Constructor 依賴

- `IStatUniversityRegularTeacherPreparedByTotalService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityRegularTeacherPreparedByTotalService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherPreparedByTotalService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityRegularTeacherPreparedByTotalViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityRegularTeacherPreparedByTotalViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityRegularTeacherPreparedByTotalDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityRegularTeacherPreparedByTotalDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityRegularTeacherPreparedByTotal"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityRegularTeacherPreparedByTotalList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityRegularTeacherPreparedByTotalFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `statUniversityRegularTeacherPreparedByTotalDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityRegularTeacherPreparedByTotalViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.PreparedByList` <- `SystemComboBoxList.GetPreparedByList()`

*最後更新：2026-07-09*
