# StatLibaryBookInforMationFundingController Structure

## Constructor 依賴

- `IStatLibaryBookInforMationFundingService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/IStatLibaryBookInforMationFundingService.cs
  實作：IP_Web.Domain.School/ServiceLayer/StatLibaryBookInforMationFundingService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatLibaryBookInforMationFundingViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatLibaryBookInforMationFundingViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatLibaryBookInforMationFundingDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/StatLibaryBookInforMationFundingDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatLibaryBookInforMationFunding"`
- `FormModel.DisplayForm` <- `"_PartialStatLibaryBookInforMationFundingList"`
- `FormModel.FilterForm` <- `"_PartialStatLibaryBookInforMationFundingFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `statLibaryBookInforMationFundingDefinitionCollection`
- `FormModel.Entity` <- `new StatLibaryBookInforMationFundingViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(new List<int>() { 109 }, "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
