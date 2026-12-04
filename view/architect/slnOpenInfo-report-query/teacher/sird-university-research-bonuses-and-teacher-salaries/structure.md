# SirdUniversityResearchBonusesAndTeacherSalariesController Structure

## Constructor 依賴

- `ISirdUniversityResearchBonusesAndTeacherSalariesService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityResearchBonusesAndTeacherSalariesService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityResearchBonusesAndTeacherSalariesService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityResearchBonusesAndTeacherSalariesViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityResearchBonusesAndTeacherSalariesViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityResearchBonusesAndTeacherSalariesViewModel>

## DefinitionCollection

- `SirdUniversityResearchBonusesAndTeacherSalariesDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityResearchBonusesAndTeacherSalariesDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityResearchBonusesAndTeacherSalaries"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityResearchBonusesAndTeacherSalariesList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityResearchBonusesAndTeacherSalariesFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityResearchBonusesAndTeacherSalariesDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityResearchBonusesAndTeacherSalariesViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`

*最後更新：2026-07-09*
