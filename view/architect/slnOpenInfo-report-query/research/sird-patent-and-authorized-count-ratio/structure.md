# SirdPatentAndAuthorizedCountRatioController Structure

## Constructor 依賴

- `ISirdPatentAndAuthorizedCountRatioService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdPatentAndAuthorizedCountRatioService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdPatentAndAuthorizedCountRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdPatentAndAuthorizedCountRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdPatentAndAuthorizedCountRatioViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdPatentAndAuthorizedCountRatioViewModel>

## DefinitionCollection

- `SirdPatentAndAuthorizedCountRatioDefinitionCollection` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdPatentAndAuthorizedCountRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdPatentAndAuthorizedCountRatio"`
- `FormModel.DisplayForm` <- `"_PartialSirdPatentAndAuthorizedCountRatioList"`
- `FormModel.FilterForm` <- `"_PartialSirdPatentAndAuthorizedCountRatioFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `sirdPatentAndAuthorizedCountRatioDefinitionCollection`
- `FormModel.Entity` <- `new SirdPatentAndAuthorizedCountRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
