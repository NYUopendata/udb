# SirdSpinOutAndCooperativeEmployeesController Structure

## Constructor 依賴

- `ISirdSpinOutAndCooperativeEmployeesService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdSpinOutAndCooperativeEmployeesService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdSpinOutAndCooperativeEmployeesService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdSpinOutAndCooperativeEmployeesViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdSpinOutAndCooperativeEmployeesViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdSpinOutAndCooperativeEmployeesViewModel>

## DefinitionCollection

- `SirdSpinOutAndCooperativeEmployeesDefinitionCollection` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdSpinOutAndCooperativeEmployeesDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdSpinOutAndCooperativeEmployees"`
- `FormModel.DisplayForm` <- `"_PartialSirdSpinOutAndCooperativeEmployeesList"`
- `FormModel.FilterForm` <- `"_PartialSirdSpinOutAndCooperativeEmployeesFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `sirdSpinOutAndCooperativeEmployeesDefinitionCollection`
- `FormModel.Entity` <- `new SirdSpinOutAndCooperativeEmployeesViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
