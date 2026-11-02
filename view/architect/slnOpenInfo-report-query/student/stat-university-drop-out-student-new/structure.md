# StatUniversityDropOutStudent_NewController Structure

## Constructor 依賴

- `IStatUniversityDropOutStudent_NewService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityDropOutStudent_NewService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversityDropOutStudent_NewService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityDropOutStudent_NewViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityDropOutStudent_NewViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityDropOutStudent_NewDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityDropOutStudent_NewDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityDropOutStudent_New"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityDropOutStudent_NewList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityDropOutStudent_NewFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `StatUniversityDropOutStudent_NewDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityDropOutStudent_NewViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
