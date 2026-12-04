# SirdStudentOutsideSchoolTrainingController Structure

## Constructor 依賴

- `ISirdStudentOutsideSchoolTrainingService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdStudentOutsideSchoolTrainingService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdStudentOutsideSchoolTrainingService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdStudentOutsideSchoolTrainingViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdStudentOutsideSchoolTrainingViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- 無可見 DefinitionCollection

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdStudentOutsideSchoolTraining"`
- `FormModel.DisplayForm` <- `"_PartialSirdStudentOutsideSchoolTrainingList"`
- `FormModel.FilterForm` <- `"_PartialSirdStudentOutsideSchoolTrainingFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.Entity` <- `new SirdStudentOutsideSchoolTrainingViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
