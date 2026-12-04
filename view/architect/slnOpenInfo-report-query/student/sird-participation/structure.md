# SirdParticipationController Structure

## Constructor 依賴

- `ISirdParticipationService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdParticipationService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdParticipationService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdParticipationViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdParticipationViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdParticipationViewModel>

## DefinitionCollection

- `SirdParticipationDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdParticipationDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdParticipation"`
- `FormModel.DisplayForm` <- `"_PartialSirdParticipationList"`
- `FormModel.FilterForm` <- `"_PartialSirdParticipationFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdParticipationDefinitionCollection`
- `FormModel.Entity` <- `new SirdParticipationViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
