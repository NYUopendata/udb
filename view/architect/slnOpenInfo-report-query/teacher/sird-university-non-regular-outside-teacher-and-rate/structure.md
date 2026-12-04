# SirdUniversityNonRegularOutsideTeacherAndRateController Structure

## Constructor 依賴

- `ISirdUniversityNonRegularOutsideTeacherAndRateService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityNonRegularOutsideTeacherAndRateService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityNonRegularOutsideTeacherAndRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityNonRegularOutsideTeacherAndRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityNonRegularOutsideTeacherAndRateViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdUniversityNonRegularOutsideTeacherAndRateDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityNonRegularOutsideTeacherAndRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityNonRegularOutsideTeacherAndRate"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityNonRegularOutsideTeacherAndRateList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityNonRegularOutsideTeacherAndRateFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityNonRegularOutsideTeacherAndRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
