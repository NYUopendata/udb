# SirdStudySituationMinorController Structure

## Constructor 依賴

- `ISirdStudySituationMinorService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdStudySituationMinorService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdStudySituationMinorService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdStudySituationMinorViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdStudySituationMinorViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdStudySituationMinorViewModel>

## DefinitionCollection

- `SirdStudySituationMinorDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdStudySituationMinorDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdStudySituationMinor"`
- `FormModel.DisplayForm` <- `"_PartialSirdStudySituationMinorList"`
- `FormModel.FilterForm` <- `"_PartialSirdStudySituationMinorFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdStudySituationMinorDefinitionCollection`
- `FormModel.Entity` <- `new SirdStudySituationMinorViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
