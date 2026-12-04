# StudbUniversityStudentSchoolAttendanceRateController Structure

## Constructor 依賴

- `IStudbUniversityStudentSchoolAttendanceRateService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStudbUniversityStudentSchoolAttendanceRateService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StudbUniversityStudentSchoolAttendanceRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StudbUniversityStudentSchoolAttendanceRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StudbUniversityStudentSchoolAttendanceRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StudbUniversityStudentSchoolAttendanceRateViewModel>

## DefinitionCollection

- `StudbUniversityStudentSchoolAttendanceRateDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StudbUniversityStudentSchoolAttendanceRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StudbUniversityStudentSchoolAttendanceRate"`
- `FormModel.DisplayForm` <- `"_PartialStudbUniversityStudentSchoolAttendanceRateList"`
- `FormModel.FilterForm` <- `"_PartialStudbUniversityStudentSchoolAttendanceRateFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `studbUniversityStudentSchoolAttendanceRateDefinitionCollection`
- `FormModel.Entity` <- `new StudbUniversityStudentSchoolAttendanceRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
