# StatSystemRegistrationRateController Structure

## Constructor 依賴

- `IStatSystemRegistrationRateService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatSystemRegistrationRateService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatSystemRegistrationRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatSystemRegistrationRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatSystemRegistrationRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatSystemRegistrationRateViewModel>

## DefinitionCollection

- `StatSystemRegistrationRateDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatSystemRegistrationRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatSystemRegistrationRate"`
- `FormModel.DisplayForm` <- `"_PartialStatSystemRegistrationRateList"`
- `FormModel.FilterForm` <- `"_PartialStatSystemRegistrationRateFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statSystemRegistrationRateDefinitionCollection`
- `FormModel.Entity` <- `new StatSystemRegistrationRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
