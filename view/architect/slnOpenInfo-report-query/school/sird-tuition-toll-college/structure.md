# SirdTuitionTollCollegeController Structure

## Constructor 依賴

- `ISirdTuitionTollCollegeService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdTuitionTollCollegeService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdTuitionTollCollegeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdTuitionTollCollegeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdTuitionTollCollegeViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdTuitionTollCollegeViewModel>

## DefinitionCollection

- `SirdTuitionTollCollegeDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdTuitionTollCollegeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdTuitionTollCollege"`
- `FormModel.DisplayForm` <- `"_PartialSirdTuitionTollCollegeList"`
- `FormModel.FilterForm` <- `"_PartialSirdTuitionTollCollegeFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdTuitionTollCollegeDefinitionCollection`
- `FormModel.Entity` <- `new SirdTuitionTollCollegeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
