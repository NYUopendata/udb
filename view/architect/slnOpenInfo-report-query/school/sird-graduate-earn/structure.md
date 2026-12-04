# SirdGraduateEarnController Structure

## Constructor 依賴

- `ISirdGraduateEarnService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdGraduateEarnService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdGraduateEarnService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdGraduateEarnViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdGraduateEarnViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdGraduateEarnViewModel>

## DefinitionCollection

- `SirdGraduateEarnDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdGraduateEarnDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdGraduateEarn"`
- `FormModel.DisplayForm` <- `$"_Partial{FormModel.ControllerName }List"`
- `FormModel.FilterForm` <- `$"_Partial{FormModel.ControllerName}Filter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdGraduateEarnDefinitionCollection`
- `FormModel.Entity` <- `new SirdGraduateEarnViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
