# SirdIntellectualPropertyUseController Structure

## Constructor 依賴

- `ISirdIntellectualPropertyUseService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdIntellectualPropertyUseService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdIntellectualPropertyUseService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdIntellectualPropertyUseViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdIntellectualPropertyUseViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdIntellectualPropertyUseViewModel>

## DefinitionCollection

- `SirdIntellectualPropertyUseDefinitionCollection` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdIntellectualPropertyUseDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdIntellectualPropertyUse"`
- `FormModel.DisplayForm` <- `"_PartialSirdIntellectualPropertyUseList"`
- `FormModel.FilterForm` <- `"_PartialSirdIntellectualPropertyUseFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `sirdIntellectualPropertyUseDefinitionCollection`
- `FormModel.Entity` <- `new SirdIntellectualPropertyUseViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
