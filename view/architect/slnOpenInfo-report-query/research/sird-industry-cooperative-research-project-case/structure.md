# SirdIndustryCooperativeResearchProjectCaseController Structure

## Constructor 依賴

- 無顯式 service 介面

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdIndustryCooperativeResearchProjectCaseViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdIndustryCooperativeResearchProjectCaseViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdIndustryCooperativeResearchProjectCaseDefinitionCollection` -> 未解析

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdIndustryCooperativeResearchProjectCase"`
- `FormModel.DisplayForm` <- `"_PartialSirdIndustryCooperativeResearchProjectCaseList"`
- `FormModel.FilterForm` <- `"_PartialSirdIndustryCooperativeResearchProjectCaseFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `; } public override string CardForm => string.Empty`
- `FormModel.Entity` <- `new SirdIndustryCooperativeResearchProjectCaseViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
