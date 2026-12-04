# SirdCoursesAndRatioController Structure

## Constructor 依賴

- `ISirdCoursesAndRatioService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdCoursesAndRatioService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdCoursesAndRatioService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdCoursesAndRatioViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdCoursesAndRatioViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdCoursesAndRatioViewModel>

## DefinitionCollection

- `SirdCoursesAndRatioDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdCoursesAndRatioDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdCoursesAndRatio"`
- `FormModel.DisplayForm` <- `"_PartialSirdCoursesAndRatioList"`
- `FormModel.FilterForm` <- `"_PartialSirdCoursesAndRatioFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdCoursesAndRatioDefinitionCollection`
- `FormModel.Entity` <- `new SirdCoursesAndRatioViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.semesterList` <- `DropDownList.GetSemesterList()`
- `ViewBag.SubjectCategory` <- `subjectCategory`
- `ViewBag.CourseCategory` <- `courseCategory`

*最後更新：2026-07-09*
