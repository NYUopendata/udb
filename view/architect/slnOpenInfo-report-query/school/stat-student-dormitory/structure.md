# StatStudentDormitoryController Structure

## Constructor 依賴

- `IStatStudentDormitoryService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/IStatStudentDormitoryService.cs
  實作：IP_Web.Domain.School/ServiceLayer/StatStudentDormitoryService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatStudentDormitoryViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatStudentDormitoryViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatStudentDormitoryViewModel>

## DefinitionCollection

- `StatStudentDormitoryDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/StatStudentDormitoryDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatStudentDormitory"`
- `FormModel.DisplayForm` <- `"_PartialStatStudentDormitoryList"`
- `FormModel.FilterForm` <- `"_PartialStatStudentDormitoryFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `statStudentDormitoryDefinitionCollection`
- `FormModel.Entity` <- `new StatStudentDormitoryViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.CountyList` <- `SystemComboBoxList.GetCountyList()`

*最後更新：2026-07-09*
