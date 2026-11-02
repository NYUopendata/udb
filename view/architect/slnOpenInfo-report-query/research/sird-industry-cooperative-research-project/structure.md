# SirdIndustryCooperativeResearchProjectController Structure

## Constructor 依賴

- `ISirdIndustryCooperativeResearchProjectService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdIndustryCooperativeResearchProjectService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIndustryCooperativeResearchProjectService.cs
- `IUniversityMtlService`
  介面：IP_Web.Service.System/Interface/IUniversityMtlService.cs
  實作：IP_Web.Service.System/UniversityMtlService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdIndustryCooperativeResearchProjectViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdIndustryCooperativeResearchProjectViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdIndustryCooperativeResearchProjectViewModel>

## DefinitionCollection

- `SirdIndustryCooperativeResearchProjectDefinitionCollection` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdIndustryCooperativeResearchProjectDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdIndustryCooperativeResearchProject"`
- `FormModel.DisplayForm` <- `"_PartialSirdIndustryCooperativeResearchProjectList"`
- `FormModel.FilterForm` <- `"_PartialSirdIndustryCooperativeResearchProjectFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `sirdIndustryCooperativeResearchProjectDefinitionCollection`
- `FormModel.Entity` <- `new SirdIndustryCooperativeResearchProjectViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
