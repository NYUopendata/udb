# StatStudentController Structure

## Constructor 依賴

- `IStatStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatStudentViewModel>

## DefinitionCollection

- `StatStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statStudentDefinition`
- `FormModel.Entity` <- `new StatStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
