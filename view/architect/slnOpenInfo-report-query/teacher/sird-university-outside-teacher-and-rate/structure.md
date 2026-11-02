# SirdUniversityOutsideTeacherAndRateController Structure

## Constructor 依賴

- `ISirdUniversityOutsideTeacherAndRateService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityOutsideTeacherAndRateService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityOutsideTeacherAndRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityOutsideTeacherAndRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityOutsideTeacherAndRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityOutsideTeacherAndRateViewModel>

## DefinitionCollection

- `SirdUniversityOutsideTeacherAndRateDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityOutsideTeacherAndRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityOutsideTeacherAndRate"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityOutsideTeacherAndRateList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityOutsideTeacherAndRateFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityOutsideTeacherAndRateDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityOutsideTeacherAndRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
