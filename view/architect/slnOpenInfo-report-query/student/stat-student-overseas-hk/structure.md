# StatStudentOverseasHKController Structure

## Constructor 依賴

- `IStatStudentOverseasHKService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatStudentOverseasHKService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatStudentOverseasHKService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatStudentOverseasHKViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatStudentOverseasHKViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatStudentOverseasHKViewModel>

## DefinitionCollection

- `StatStudentOverseasHKDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatStudentOverseasHKDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatStudentOverseasHK"`
- `FormModel.DisplayForm` <- `"_PartialStatStudentOverseasHKList"`
- `FormModel.FilterForm` <- `"_PartialStatStudentOverseasHKFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statStudentOverseasHKDefinitionCollection`
- `FormModel.Entity` <- `new StatStudentOverseasHKViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
