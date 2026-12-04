# SirdUniversityAdjunctTeacherNotRenewingReasonsController Structure

## Constructor 依賴

- `IStatRegularTeacherService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatRegularTeacherService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatRegularTeacherService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>

## DefinitionCollection

- `SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityAdjunctTeacherNotRenewingReasons"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityAdjunctTeacherNotRenewingReasonsList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityAdjunctTeacherNotRenewingReasonsFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.TeachtypeList` <- `SystemComboBoxList.GetTeachTypeList()`

*最後更新：2026-07-09*
