# StatDropOutStudentController Structure

## Constructor 依賴

- `IStatDropOutStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatDropOutStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatDropOutStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatDropOutStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatDropOutStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatDropOutStudentViewModel>

## DefinitionCollection

- `StatDropOutStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatDropOutStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatDropOutStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatDropOutStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatDropOutStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statDropOutStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatDropOutStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
