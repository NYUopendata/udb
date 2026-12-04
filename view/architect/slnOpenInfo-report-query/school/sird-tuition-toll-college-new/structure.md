# SirdTuitionTollCollege_NewController Structure

## Constructor 依賴

- `ISirdTuitionTollCollege_NewService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdTuitionTollCollege_NewService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdTuitionTollCollege_NewService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdTuitionTollCollege_NewViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdTuitionTollCollege_NewViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdTuitionTollCollege_NewViewModel>

## DefinitionCollection

- `SirdTuitionTollCollege_NewDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdTuitionTollCollege_NewDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdTuitionTollCollege_New"`
- `FormModel.DisplayForm` <- `"_PartialSirdTuitionTollCollege_NewList"`
- `FormModel.FilterForm` <- `"_PartialSirdTuitionTollCollege_NewFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdTuitionTollCollege_NewDefinitionCollection`
- `FormModel.Entity` <- `new SirdTuitionTollCollege_NewViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
