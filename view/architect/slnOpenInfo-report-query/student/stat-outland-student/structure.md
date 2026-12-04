# StatOutlandStudentController Structure

## Constructor 依賴

- `IStatOutlandStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatOutlandStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatOutlandStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatOutlandStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatOutlandStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatOutlandStudentViewModel>

## DefinitionCollection

- `StatOutlandStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatOutlandStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatOutlandStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatOutlandStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatOutlandStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statOutlandStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatOutlandStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
