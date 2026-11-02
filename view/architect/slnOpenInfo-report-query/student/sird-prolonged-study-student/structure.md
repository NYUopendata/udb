# SirdProlongedStudyStudentController Structure

## Constructor 依賴

- `ISirdProlongedStudyStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdProlongedStudyStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdProlongedStudyStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdProlongedStudyStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdProlongedStudyStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdProlongedStudyStudentViewModel>

## DefinitionCollection

- `SirdProlongedStudyStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdProlongedStudyStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdProlongedStudyStudent"`
- `FormModel.DisplayForm` <- `"_PartialSirdProlongedStudyStudentList"`
- `FormModel.FilterForm` <- `"_PartialSirdProlongedStudyStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdProlongedStudyStudentDefinitionCollection`
- `FormModel.Entity` <- `new SirdProlongedStudyStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
