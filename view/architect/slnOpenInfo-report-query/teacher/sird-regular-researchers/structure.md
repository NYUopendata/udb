# SirdRegularResearchersController Structure

## Constructor 依賴

- `ISirdRegularResearchersService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdRegularResearchersService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdRegularResearchersService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdRegularResearchersViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdRegularResearchersViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdRegularResearchersViewModel>

## DefinitionCollection

- 無可見 DefinitionCollection

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdRegularResearchers"`
- `FormModel.DisplayForm` <- `"_PartialSirdRegularResearchersList"`
- `FormModel.FilterForm` <- `"_PartialSirdRegularResearchersFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `; } public override string CardForm => throw new NotImplementedException()`
- `FormModel.Entity` <- `new SirdRegularResearchersViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
