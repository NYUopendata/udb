# StatUniversityStudentController Structure

## Constructor 依賴

- `IStatUniversityStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversityStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatUniversityStudentViewModel>

## DefinitionCollection

- `StatUniversityStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statUniversityStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
