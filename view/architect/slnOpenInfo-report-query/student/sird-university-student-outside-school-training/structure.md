# SirdUniversityStudentOutsideSchoolTrainingController Structure

## Constructor 依賴

- `ISirdUniversityStudentOutsideSchoolTrainingService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdUniversityStudentOutsideSchoolTrainingService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdUniversityStudentOutsideSchoolTrainingService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityStudentOutsideSchoolTrainingViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityStudentOutsideSchoolTrainingViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdUniversityStudentOutsideSchoolTrainingDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityStudentOutsideSchoolTrainingDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityStudentOutsideSchoolTraining"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityStudentOutsideSchoolTrainingList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityStudentOutsideSchoolTrainingFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityStudentOutsideSchoolTrainingDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityStudentOutsideSchoolTrainingViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
