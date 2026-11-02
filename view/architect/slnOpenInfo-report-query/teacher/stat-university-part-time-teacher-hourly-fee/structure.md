# StatUniversityPartTimeTeacherHourlyFeeController Structure

## Constructor 依賴

- `IStatUniversityPartTimeTeacherHourlyFeeService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IStatUniversityPartTimeTeacherHourlyFeeService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/StatUniversityPartTimeTeacherHourlyFeeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityPartTimeTeacherHourlyFeeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityPartTimeTeacherHourlyFeeViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatUniversityPartTimeTeacherHourlyFeeViewModel>

## DefinitionCollection

- `StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/StatUniversityPartTimeTeacherHourlyFeeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityPartTimeTeacherHourlyFee"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityPartTimeTeacherHourlyFeeList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityPartTimeTeacherHourlyFeeFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `DefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityPartTimeTeacherHourlyFeeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`
- `ViewBag.TimeType` <- `SystemComboBoxList.GetTimeTypeList()`

*最後更新：2026-07-09*
