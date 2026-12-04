# SirdContinuingEducationAndExchangeStudent108Controller Structure

## Constructor 依賴

- `ISirdContinuingEducationAndExchangeStudent108Service`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdContinuingEducationAndExchangeStudent108Service.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdContinuingEducationAndExchangeStudent108Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdContinuingEducationAndExchangeStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdContinuingEducationAndExchangeStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdContinuingEducationAndExchangeStudentViewModel>

## DefinitionCollection

- `SirdContinuingEducationAndExchangeStudent108DefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdContinuingEducationAndExchangeStudent108DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdContinuingEducationAndExchangeStudent108"`
- `FormModel.DisplayForm` <- `"_PartialSirdContinuingEducationAndExchangeStudent108List"`
- `FormModel.FilterForm` <- `"_PartialSirdContinuingEducationAndExchangeStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdContinuingEducationAndExchangeStudentDefinition`
- `FormModel.Entity` <- `new SirdContinuingEducationAndExchangeStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.AreaNationList` <- `SystemComboBoxList.GetAreaNationList()`

*最後更新：2026-07-09*
