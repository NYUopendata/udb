# SirdInternationalAndCorssStraitSeminarController Structure

## Constructor 依賴

- 無顯式 service 介面

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdInternationalAndCorssStraitSeminarViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdInternationalAndCorssStraitSeminarViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdInternationalAndCorssStraitSeminarDefinitionCollection` -> 未解析

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdInternationalAndCorssStraitSeminar"`
- `FormModel.DisplayForm` <- `"_PartialSirdInternationalAndCorssStraitSeminarList"`
- `FormModel.FilterForm` <- `"_PartialSirdInternationalAndCorssStraitSeminarFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `; } public override string CardForm => string.Empty`
- `FormModel.Entity` <- `new SirdInternationalAndCorssStraitSeminarViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
