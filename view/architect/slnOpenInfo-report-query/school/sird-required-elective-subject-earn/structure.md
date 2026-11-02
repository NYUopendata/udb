# SirdRequiredElectiveSubjectEarnController Structure

## Constructor 依賴

- `ISirdRequiredElectiveSubjectEarnService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdRequiredElectiveSubjectEarnService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdRequiredElectiveSubjectEarnService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdRequiredElectiveSubjectEarnViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdRequiredElectiveSubjectEarnViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdRequiredElectiveSubjectEarnViewModel>

## DefinitionCollection

- `SirdRequiredElectiveSubjectEarnDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdRequiredElectiveSubjectEarnDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdRequiredElectiveSubjectEarn"`
- `FormModel.DisplayForm` <- `"_PartialSirdRequiredElectiveSubjectEarnList"`
- `FormModel.FilterForm` <- `"_PartialSirdRequiredElectiveSubjectEarnFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdRequiredElectiveSubjectEarnDefinitionCollection`
- `FormModel.Entity` <- `new SirdRequiredElectiveSubjectEarnViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
