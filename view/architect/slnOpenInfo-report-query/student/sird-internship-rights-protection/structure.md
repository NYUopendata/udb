# SirdInternshipRightsProtectionController Structure

## Constructor 依賴

- `ISirdInternshipRightsProtectionService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdInternshipRightsProtectionService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdInternshipRightsProtectionService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdInternshipRightsProtectionViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdInternshipRightsProtectionViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdInternshipRightsProtectionDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdInternshipRightsProtectionDefinitionCollection.cs, IP_Web.Domain.Student/ServiceLayer/ToruCard/SirdInternshipRightsProtectionDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdInternshipRightsProtection"`
- `FormModel.DisplayForm` <- `"_PartialSirdInternshipRightsProtectionList"`
- `FormModel.FilterForm` <- `"_PartialSirdInternshipRightsProtectionFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `SirdInternshipRightsProtectionDefinition`
- `FormModel.Entity` <- `new SirdInternshipRightsProtectionViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
