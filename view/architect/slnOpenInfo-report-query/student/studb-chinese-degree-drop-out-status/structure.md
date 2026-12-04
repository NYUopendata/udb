# StudbChineseDegreeDropOutStatusController Structure

## Constructor 依賴

- `IStudbChineseDegreeDropOutStatusService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStudbChineseDegreeDropOutStatusService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StudbChineseDegreeDropOutStatusService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StudbChineseDegreeDropOutStatusViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StudbChineseDegreeDropOutStatusViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StudbChineseDegreeDropOutStatusDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StudbChineseDegreeDropOutStatusDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StudbChineseDegreeDropOutStatus"`
- `FormModel.DisplayForm` <- `"_PartialStudbChineseDegreeDropOutStatusList"`
- `FormModel.FilterForm` <- `"_PartialStudbChineseDegreeDropOutStatusFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `studbChineseDegreeDropOutStatusDefinitionCollection`
- `FormModel.Entity` <- `new StudbChineseDegreeDropOutStatusViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
