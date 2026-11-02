# SirdUniversityRegularResearchersController Structure

## Constructor 依賴

- `ISirdUniversityRegularResearchersService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityRegularResearchersService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityRegularResearchersService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityRegularResearchersViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityRegularResearchersViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdUniversityRegularResearchersDefinitionCollection` -> 未解析

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityRegularResearchers"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityRegularResearchersList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityRegularResearchersFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityRegularResearchersDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityRegularResearchersViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
