# StatUniversityDropOutStudentController Structure

## Constructor 依賴

- `IStatUniversityDropOutStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityDropOutStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversityDropOutStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityDropOutStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityDropOutStudentViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityDropOutStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityDropOutStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityDropOutStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityDropOutStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityDropOutStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statUniversityDropOutStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityDropOutStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
