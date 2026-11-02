# SirdUniversityPartTimeTeacherEmploymentSituationController Structure

## Constructor 依賴

- `ISirdUniversityPartTimeTeacherEmploymentSituationService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityPartTimeTeacherEmploymentSituationService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityPartTimeTeacherEmploymentSituationService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityPartTimeTeacherEmploymentSituationViewModel>

## DefinitionCollection

- `SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityPartTimeTeacherEmploymentSituation"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityPartTimeTeacherEmploymentSituationList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityPartTimeTeacherEmploymentSituationFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityPartTimeTeacherEmploymentSituationViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
