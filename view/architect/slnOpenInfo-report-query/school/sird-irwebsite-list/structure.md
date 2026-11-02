# SirdIRWebsiteListController Structure

## Constructor 依賴

- `ISirdIRWebsiteListService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdIRWebsiteListService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdIRWebsiteListService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdIRWebsiteListViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdIRWebsiteListViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdIRWebsiteListViewModel>

## DefinitionCollection

- `SirdIRWebsiteListDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdIRWebsiteListDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdIRWebsiteList"`
- `FormModel.DisplayForm` <- `"_PartialSirdIRWebsiteListList"`
- `FormModel.FilterForm` <- `"_PartialSirdIRWebsiteListFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdIRWebsiteListDefinitionCollection`
- `FormModel.Entity` <- `new SirdIRWebsiteListViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
