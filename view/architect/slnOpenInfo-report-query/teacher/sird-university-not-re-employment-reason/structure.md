# SirdUniversityNotReEmploymentReasonController Structure

## Constructor 依賴

- `ISirdUniversityNotReEmploymentReasonService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityNotReEmploymentReasonService.cs
  實作：未解析或由 DI/外部組態提供

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityNotReEmploymentReasonViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityNotReEmploymentReasonViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityNotReEmploymentReasonViewModel>

## DefinitionCollection

- `SirdUniversityNotReEmploymentReasonDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityNotReEmploymentReasonDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityNotReEmploymentReason"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityNotReEmploymentReasonList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityNotReEmploymentReasonFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityNotReEmploymentReasonDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityNotReEmploymentReasonViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`

*最後更新：2026-07-09*
