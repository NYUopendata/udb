# SirdSchoolEstablishForeighnLanguageTeachingController Structure

## Constructor 依賴

- `ISirdDirectorAndSupervisorListService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/ISirdDirectorAndSupervisorListService.cs
  實作：IP_Web.Domain.School/ServiceLayer/SirdDirectorAndSupervisorListService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdSchoolEstablishForeighnLanguageTeachingViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdSchoolEstablishForeighnLanguageTeachingViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdSchoolEstablishForeighnLanguageTeachingViewModel>

## DefinitionCollection

- `SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdSchoolEstablishForeighnLanguageTeaching"`
- `FormModel.DisplayForm` <- `"_PartialSirdSchoolEstablishForeighnLanguageTeachingList"`
- `FormModel.FilterForm` <- `"_PartialSirdSchoolEstablishForeighnLanguageTeachingFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new SirdSchoolEstablishForeighnLanguageTeachingViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.TypeList` <- `DropDownList.GetTypeList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
