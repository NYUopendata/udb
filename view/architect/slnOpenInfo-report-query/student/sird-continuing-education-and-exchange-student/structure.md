# SirdContinuingEducationAndExchangeStudentController Structure

## Constructor 依賴

- `ISirdContinuingEducationAndExchangeStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdContinuingEducationAndExchangeStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdContinuingEducationAndExchangeStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdContinuingEducationAndExchangeStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdContinuingEducationAndExchangeStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdContinuingEducationAndExchangeStudentViewModel>

## DefinitionCollection

- `SirdContinuingEducationAndExchangeStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdContinuingEducationAndExchangeStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdContinuingEducationAndExchangeStudent"`
- `FormModel.DisplayForm` <- `"_PartialSirdContinuingEducationAndExchangeStudentList"`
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
