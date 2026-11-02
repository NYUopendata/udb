# StatUniversitySuspendStudentController Structure

## Constructor 依賴

- `IStatUniversitySuspendStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversitySuspendStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversitySuspendStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversitySuspendStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversitySuspendStudentViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversitySuspendStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversitySuspendStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversitySuspendStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversitySuspendStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversitySuspendStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statUniversitySuspendStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversitySuspendStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
