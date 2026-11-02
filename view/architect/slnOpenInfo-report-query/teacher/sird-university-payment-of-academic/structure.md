# SirdUniversityPaymentOfAcademicController Structure

## Constructor 依賴

- `ISirdUniversityPaymentOfAcademicService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityPaymentOfAcademicService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityPaymentOfAcademicService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityPaymentOfAcademicViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityPaymentOfAcademicViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityPaymentOfAcademicViewModel>

## DefinitionCollection

- `SirdUniversityPaymentOfAcademicDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityPaymentOfAcademicDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityPaymentOfAcademic"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityPaymentOfAcademicList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityPaymentOfAcademicFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityResearchBonusesAndTeacherSalariesDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityPaymentOfAcademicViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`

*最後更新：2026-07-09*
