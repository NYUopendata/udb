# AccountingPrivateFinancialStatusController Structure

## Constructor 依賴

- 無顯式 service 介面

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：未顯示
- `IReadOnlyReportModel<T>`：未顯示
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- 無可見 DefinitionCollection

## FormModel 指派

- `FormModel.Entity` <- `new AccountingPrivateFinancialStatusViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateUniversityList()`

*最後更新：2026-07-09*
