# StatUniversitySuspendStudent_NewController Structure

## Constructor 依賴

- `IStatUniversitySuspendStudent_NewService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversitySuspendStudent_NewService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversitySuspendStudent_NewService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversitySuspendStudent_NewViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversitySuspendStudent_NewViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversitySuspendStudent_NewDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversitySuspendStudent_NewDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversitySuspendStudent_New"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversitySuspendStudent_NewList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversitySuspendStudent_NewFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `StatUniversitySuspendStudent_NewDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversitySuspendStudent_NewViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
