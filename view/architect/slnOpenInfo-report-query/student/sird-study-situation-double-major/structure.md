# SirdStudySituationDoubleMajorController Structure

## Constructor 依賴

- `ISirdStudySituationDoubleMajorService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdStudySituationDoubleMajorService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdStudySituationDoubleMajorService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdStudySituationDoubleMajorViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdStudySituationDoubleMajorViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdStudySituationDoubleMajorViewModel>

## DefinitionCollection

- `SirdStudySituationDoubleMajorDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdStudySituationDoubleMajorDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdStudySituationDoubleMajor"`
- `FormModel.DisplayForm` <- `"_PartialSirdStudySituationDoubleMajorList"`
- `FormModel.FilterForm` <- `"_PartialSirdStudySituationDoubleMajorFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdStudySituationDoubleMajorDefinitionCollection`
- `FormModel.Entity` <- `new SirdStudySituationDoubleMajorViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
