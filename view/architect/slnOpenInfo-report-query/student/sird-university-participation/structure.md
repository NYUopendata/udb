# SirdUniversityParticipationController Structure

## Constructor 依賴

- `ISirdUniversityParticipationService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdUniversityParticipationService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdUniversityParticipationService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityParticipationViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityParticipationViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityParticipationViewModel>

## DefinitionCollection

- `SirdUniversityParticipationDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityParticipationDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityParticipation"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityParticipationList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityParticipationFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityParticipationDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityParticipationViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
