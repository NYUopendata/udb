# SirdMemberOfTheBoardRelativesByBloodController Structure

## Constructor 依賴

- `ISirdMemberOfTheBoardRelativesByBloodService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdMemberOfTheBoardRelativesByBloodService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdMemberOfTheBoardRelativesByBloodService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdMemberOfTheBoardRelativesByBloodViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdMemberOfTheBoardRelativesByBloodViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdMemberOfTheBoardRelativesByBloodViewModel>

## DefinitionCollection

- `SirdMemberOfTheBoardRelativesByBloodDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdMemberOfTheBoardRelativesByBloodDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdMemberOfTheBoardRelativesByBlood"`
- `FormModel.DisplayForm` <- `"_PartialSirdMemberOfTheBoardRelativesByBloodList"`
- `FormModel.FilterForm` <- `"_PartialSirdMemberOfTheBoardRelativesByBloodFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `SirdMemberOfTheBoardRelativesByBloodDefinitionCollection`
- `FormModel.Entity` <- `new SirdMemberOfTheBoardRelativesByBloodViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`

*最後更新：2026-07-09*
