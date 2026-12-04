# SirdFreshmanSourceController Structure

## Constructor 依賴

- `ISirdFreshmanSourceService`
  介面：未解析
  實作：IP_Web.Domain.Student/ServiceLayer/SirdFreshmanSourceService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdFreshmanSourceViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdFreshmanSourceViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdFreshmanSourceDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdFreshmanSourceDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdFreshmanSource"`
- `FormModel.DisplayForm` <- `"_PartialSirdFreshmanSourceList"`
- `FormModel.FilterForm` <- `"_PartialSirdFreshmanSourceFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdFreshmanSourceDefinition`
- `FormModel.Entity` <- `new SirdFreshmanSourceViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
