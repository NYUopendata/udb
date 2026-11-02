# StatSuspendStudent_NewController Structure

## Constructor 依賴

- `IStatSuspendStudent_NewService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatSuspendStudent_NewService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatSuspendStudent_NewService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatSuspendStudent_NewViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatSuspendStudent_NewViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatSuspendStudent_NewViewModel>

## DefinitionCollection

- `StatSuspendStudent_NewDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatSuspendStudent_NewDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatSuspendStudent_New"`
- `FormModel.DisplayForm` <- `"_PartialStatSuspendStudent_NewList"`
- `FormModel.FilterForm` <- `"_PartialStatSuspendStudent_NewFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `StatSuspendStudent_NewDefinitionCollection`
- `FormModel.Entity` <- `new StatSuspendStudent_NewViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
