# SirdUniversityOutsideTeacherAndRate_NewController Structure

## Constructor 依賴

- `ISirdUniversityOutsideTeacherAndRate_NewService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityOutsideTeacherAndRate_NewService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityOutsideTeacherAndRate_NewService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityOutsideTeacherAndRate_NewViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityOutsideTeacherAndRate_NewViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityOutsideTeacherAndRate_NewViewModel>

## DefinitionCollection

- `SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityOutsideTeacherAndRate_New"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityOutsideTeacherAndRate_NewList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityOutsideTeacherAndRate_NewFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityOutsideTeacherAndRate_NewViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
