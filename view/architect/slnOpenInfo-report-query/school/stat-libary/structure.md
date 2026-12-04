# StatLibaryController Structure

## Constructor 依賴

- `IStatLibaryService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/IStatLibaryService.cs
  實作：IP_Web.Domain.School/ServiceLayer/StatLibaryService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatLibaryViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatLibaryViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatLibaryViewModel>

## DefinitionCollection

- `StatLibaryDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/StatLibaryDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatLibary"`
- `FormModel.DisplayForm` <- `"_PartialStatLibaryList"`
- `FormModel.FilterForm` <- `"_PartialStatLibaryFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `statLibaryDefinitionCollection`
- `FormModel.Entity` <- `new StatLibaryViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
