# SirdIndustryCooperativeResearchProjectRatioController Structure

## Constructor 依賴

- `ISirdIndustryCooperativeResearchProjectRatioService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdIndustryCooperativeResearchProjectRatioService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIndustryCooperativeResearchProjectRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdIndustryCooperativeResearchProjectRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdIndustryCooperativeResearchProjectRatioViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdIndustryCooperativeResearchProjectRatioViewModel>

## DefinitionCollection

- `SirdIndustryCooperativeResearchProjectRatioDefinitionCollection` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdIndustryCooperativeResearchProjectRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdIndustryCooperativeResearchProjectRatio"`
- `FormModel.DisplayForm` <- `"_PartialSirdIndustryCooperativeResearchProjectRatioList"`
- `FormModel.FilterForm` <- `"_PartialSirdIndustryCooperativeResearchProjectRatioFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `sirdIndustryCooperativeResearchProjectRatioDefinitionCollection`
- `FormModel.Entity` <- `new SirdIndustryCooperativeResearchProjectRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
