# StatDepartmentRegistrationRateController Structure

## Constructor 依賴

- `IStatDepartmentRegistrationRateService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatDepartmentRegistrationRateService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatDepartmentRegistrationRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatDepartmentRegistrationRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatDepartmentRegistrationRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatDepartmentRegistrationRateViewModel>

## DefinitionCollection

- `StatDepartmentRegistrationRateDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatDepartmentRegistrationRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatDepartmentRegistrationRate"`
- `FormModel.DisplayForm` <- `"_PartialStatDepartmentRegistrationRateList"`
- `FormModel.FilterForm` <- `"_PartialStatDepartmentRegistrationRateFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statDepartmentRegistrationRateDefinitionCollection`
- `FormModel.Entity` <- `new StatDepartmentRegistrationRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
