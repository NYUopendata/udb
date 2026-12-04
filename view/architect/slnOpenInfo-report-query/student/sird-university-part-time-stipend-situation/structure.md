# SirdUniversityPartTimeStipendSituationController Structure

## Constructor 依賴

- `ISirdUniversityPartTimeStipendSituationService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdUniversityPartTimeStipendSituationService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdUniversityPartTimeStipendSituationService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityPartTimeStipendSituationViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityPartTimeStipendSituationViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityPartTimeStipendSituationViewModel>

## DefinitionCollection

- `SirdUniversityPartTimeStipendSituationDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityPartTimeStipendSituationDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityPartTimeStipendSituation"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityPartTimeStipendSituationList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityPartTimeStipendSituationFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityPartTimeStipendSituationViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.StipendsCategoryList` <- `SystemComboBoxList.GetStipendsTypeList()`
- `ViewBag.StipendsTypeList` <- `SystemComboBoxList.GetStipendsMethodList()`

*最後更新：2026-07-09*
