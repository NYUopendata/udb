# StatSchoolBuildingsAndAreaController Structure

## Constructor 依賴

- `IStatSchoolBuildingsAndAreaService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/IStatSchoolBuildingsAndAreaService.cs
  實作：IP_Web.Domain.School/ServiceLayer/StatSchoolBuildingsAndAreaService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatSchoolBuildingsAndAreaViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatSchoolBuildingsAndAreaViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatSchoolBuildingsAndAreaViewModel>

## DefinitionCollection

- `StatSchoolBuildingsAndAreaDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/StatSchoolBuildingsAndAreaDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatSchoolBuildingsAndArea"`
- `FormModel.DisplayForm` <- `"_PartialStatSchoolBuildingsAndAreaList"`
- `FormModel.FilterForm` <- `"_PartialStatSchoolBuildingsAndAreaFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `statSchoolBuildingsAndAreaDefinitionCollection`
- `FormModel.Entity` <- `new StatSchoolBuildingsAndAreaViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.CountyList` <- `SystemComboBoxList.GetCountyList()`

*最後更新：2026-07-09*
