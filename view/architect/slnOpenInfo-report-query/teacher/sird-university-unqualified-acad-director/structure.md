# SirdUniversityUnqualifiedAcadDirectorController Structure

## Constructor 依賴

- `ISirdUniversityUnqualifiedAcadDirectorService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityUnqualifiedAcadDirectorService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityUnqualifiedAcadDirectorService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityUnqualifiedAcadDirectorViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityUnqualifiedAcadDirectorViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityUnqualifiedAcadDirectorViewModel>

## DefinitionCollection

- `SirdUniversityUnqualifiedAcadDirectorDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityUnqualifiedAcadDirectorDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityUnqualifiedAcadDirector"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityUnqualifiedAcadDirectorList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityUnqualifiedAcadDirectorFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityUnqualifiedAcadDirectorDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityUnqualifiedAcadDirectorViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
