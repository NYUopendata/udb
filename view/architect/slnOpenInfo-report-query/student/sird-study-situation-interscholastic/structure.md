# SirdStudySituationInterscholasticController Structure

## Constructor 依賴

- `ISirdStudySituationInterscholasticService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdStudySituationInterscholasticService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdStudySituationInterscholasticService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdStudySituationInterscholasticViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdStudySituationInterscholasticViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdStudySituationInterscholasticViewModel>

## DefinitionCollection

- `SirdStudySituationInterscholasticDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdStudySituationInterscholasticDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdStudySituationInterscholastic"`
- `FormModel.DisplayForm` <- `"_PartialSirdStudySituationInterscholasticList"`
- `FormModel.FilterForm` <- `"_PartialSirdStudySituationInterscholasticFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdStudySituationInterscholasticDefinitionCollection`
- `FormModel.Entity` <- `new SirdStudySituationInterscholasticViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
