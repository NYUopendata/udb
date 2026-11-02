# StatDropOutStudent_NewController Structure

## Constructor 依賴

- `IStatDropOutStudent_NewService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatDropOutStudent_NewService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatDropOutStudent_NewService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatDropOutStudent_NewViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatDropOutStudent_NewViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatDropOutStudent_NewViewModel>

## DefinitionCollection

- `StatDropOutStudent_NewDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatDropOutStudent_NewDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatDropOutStudent_New"`
- `FormModel.DisplayForm` <- `"_PartialStatDropOutStudent_NewList"`
- `FormModel.FilterForm` <- `"_PartialStatDropOutStudent_NewFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `StatDropOutStudent_NewDefinitionCollection`
- `FormModel.Entity` <- `new StatDropOutStudent_NewViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
