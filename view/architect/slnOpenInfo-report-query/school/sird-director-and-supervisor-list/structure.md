# SirdDirectorAndSupervisorListController Structure

## Constructor 依賴

- `ISirdDirectorAndSupervisorListService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdDirectorAndSupervisorListService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdDirectorAndSupervisorListService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdDirectorAndSupervisorListViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdDirectorAndSupervisorListViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdDirectorAndSupervisorListViewModel>

## DefinitionCollection

- `SirdDirectorAndSupervisorListDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdDirectorAndSupervisorListDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdDirectorAndSupervisorList"`
- `FormModel.DisplayForm` <- `"_PartialSirdDirectorAndSupervisorListList"`
- `FormModel.FilterForm` <- `"_PartialSirdDirectorAndSupervisorListFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `sirdDirectorAndSupervisorListDefinitionCollection`
- `FormModel.Entity` <- `new SirdDirectorAndSupervisorListViewModel()`

## ViewBag 指派

- `ViewBag.GenderList` <- `SystemComboBoxList.GetGenderList(true)`
- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`
- `ViewBag.TypeList` <- `DropDownList.GetTypeList()`

*最後更新：2026-07-09*
