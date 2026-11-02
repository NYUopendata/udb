# StatStudentChinaController Structure

## Constructor 依賴

- `IStatStudentChinaService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatStudentChinaService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatStudentChinaService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatStudentChinaViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatStudentChinaViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatStudentChinaViewModel>

## DefinitionCollection

- `StatStudentChinaDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatStudentChinaDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatStudentChina"`
- `FormModel.DisplayForm` <- `"_PartialStatStudentChinaList"`
- `FormModel.FilterForm` <- `"_PartialStatStudentChinaFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statStudentChinaDefinitionCollection`
- `FormModel.Entity` <- `new StatStudentChinaViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
