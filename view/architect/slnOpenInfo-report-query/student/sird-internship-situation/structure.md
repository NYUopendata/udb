# SirdInternshipSituationController Structure

## Constructor 依賴

- `ISirdInternshipSituationService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdInternshipSituationService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdInternshipSituationService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdInternshipSituationViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdInternshipSituationViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdInternshipSituationViewModel>

## DefinitionCollection

- `SirdInternshipSituationDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdInternshipSituationDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdInternshipSituation"`
- `FormModel.DisplayForm` <- `"_PartialSirdInternshipSituationList"`
- `FormModel.FilterForm` <- `"_PartialSirdInternshipSituationFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `SirdInternshipSituationDefinition`
- `FormModel.Entity` <- `new SirdInternshipSituationViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
