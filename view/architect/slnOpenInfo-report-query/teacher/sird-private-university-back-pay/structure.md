# SirdPrivateUniversityBackPayController Structure

## Constructor 依賴

- `ISirdPrivateUniversityBackPayService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdPrivateUniversityBackPayService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdPrivateUniversityBackPayService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdPrivateUniversityBackPayViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdPrivateUniversityBackPayViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdPrivateUniversityBackPayViewModel>

## DefinitionCollection

- `SirdPrivateUniversityBackPayDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdPrivateUniversityBackPayDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdPrivateUniversityBackPay"`
- `FormModel.DisplayForm` <- `"_PartialSirdPrivateUniversityBackPayList"`
- `FormModel.FilterForm` <- `"_PartialSirdPrivateUniversityBackPayFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdPrivateUniversityBackPayDefinitionCollection`
- `FormModel.Entity` <- `new SirdPrivateUniversityBackPayViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`

*最後更新：2026-07-09*
