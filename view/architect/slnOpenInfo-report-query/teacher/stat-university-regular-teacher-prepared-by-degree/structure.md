# StatUniversityRegularTeacherPreparedByDegreeController Structure

## Constructor 依賴

- `IStatUniversityRegularTeacherPreparedByDegreeService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityRegularTeacherPreparedByDegreeService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityRegularTeacherPreparedByDegreeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityRegularTeacherPreparedByDegreeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityRegularTeacherPreparedByDegreeViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityRegularTeacherPreparedByDegreeDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityRegularTeacherPreparedByDegreeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityRegularTeacherPreparedByDegree"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityRegularTeacherPreparedByDegreeList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityRegularTeacherPreparedByDegreeFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityRegularTeacherPreparedByDegreeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.PreparedByList` <- `SystemComboBoxList.GetPreparedByList()`
- `ViewBag.DegreeList` <- `SystemComboBoxList.GetDegreeList()`

*最後更新：2026-07-09*
