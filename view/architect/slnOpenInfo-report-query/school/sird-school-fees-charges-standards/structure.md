# SirdSchoolFeesChargesStandardsController Structure

## Constructor 依賴

- `ISirdSchoolFeesChargesStandardsService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdSchoolFeesChargesStandardsService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdSchoolFeesChargesStandardsService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdSchoolFeesChargesStandardsViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdSchoolFeesChargesStandardsViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdSchoolFeesChargesStandardsViewModel>

## DefinitionCollection

- `SirdSchoolFeesChargesStandardsDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdSchoolFeesChargesStandardsDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdSchoolFeesChargesStandards"`
- `FormModel.DisplayForm` <- `"_PartialSirdSchoolFeesChargesStandardsList"`
- `FormModel.FilterForm` <- `"_PartialSirdSchoolFeesChargesStandardsFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdSchoolFeesChargesStandardsDefinitionCollection`
- `FormModel.Entity` <- `new SirdSchoolFeesChargesStandardsViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
