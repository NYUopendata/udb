# SirdDerivativesController Structure

## Constructor 依賴

- `ISirdDerivativesService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdDerivativesService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdDerivativesService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdDerivativesViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdDerivativesViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdDerivativesViewModel>

## DefinitionCollection

- `SirdDerivativesDefinitionCollection` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdDerivativesDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdDerivatives"`
- `FormModel.DisplayForm` <- `"_PartialSirdDerivativesList"`
- `FormModel.FilterForm` <- `"_PartialSirdDerivativesFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `sirdDerivativesControllerDefinitionCollection`
- `FormModel.Entity` <- `new SirdDerivativesViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
