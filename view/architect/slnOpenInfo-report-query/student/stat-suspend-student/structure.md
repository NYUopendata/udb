# StatSuspendStudentController Structure

## Constructor 依賴

- `IStatSuspendStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatSuspendStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatSuspendStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatSuspendStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatSuspendStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatSuspendStudentViewModel>

## DefinitionCollection

- `StatSuspendStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatSuspendStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatSuspendStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatSuspendStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatSuspendStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statSuspendStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatSuspendStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
