# StatUniversityRegistrationRateController Structure

## Constructor 依賴

- `IStatUniversityRegistrationRateService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityRegistrationRateService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversityRegistrationRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityRegistrationRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityRegistrationRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatUniversityRegistrationRateViewModel>

## DefinitionCollection

- `StatUniversityRegistrationRateDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityRegistrationRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityRegistrationRate"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityRegistrationRateList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityRegistrationRateFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statUniversityRegistrationRateDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityRegistrationRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
