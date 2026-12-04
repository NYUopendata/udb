# SirdUniversityAdjunctTeacherAppointedReasonsController Structure

## Constructor 依賴

- `IStatRegularTeacherService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatRegularTeacherService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatRegularTeacherService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityAdjunctTeacherAppointedReasonsViewModel>

## DefinitionCollection

- `SirdUniversityAdjunctTeacherAppointedReasonsDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityAdjunctTeacherAppointedReasonsDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityAdjunctTeacherAppointedReasons"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityAdjunctTeacherAppointedReasonsList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityAdjunctTeacherAppointedReasonsFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityAdjunctTeacherAppointedReasonsViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.TeachtypeList` <- `SystemComboBoxList.GetTeachTypeList()`

*最後更新：2026-07-09*
