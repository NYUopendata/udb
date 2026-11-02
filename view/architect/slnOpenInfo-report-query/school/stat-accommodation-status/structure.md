# StatAccommodationStatusController Structure

## Constructor 依賴

- `IStatAccommodationStatusService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/IStatAccommodationStatusService.cs
  實作：IP_Web.Domain.School/ServiceLayer/StatAccommodationStatusService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatAccommodationStatusViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatAccommodationStatusViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatAccommodationStatusViewModel>

## DefinitionCollection

- `StatAccommodationStatusDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/StatAccommodationStatusDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatAccommodationStatus"`
- `FormModel.DisplayForm` <- `"_PartialStatAccommodationStatusList"`
- `FormModel.FilterForm` <- `"_PartialStatAccommodationStatusFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `statAccommodationStatusDefinitionCollection`
- `FormModel.Entity` <- `new StatAccommodationStatusViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.CountyList` <- `SystemComboBoxList.GetCountyList()`

*最後更新：2026-07-09*
