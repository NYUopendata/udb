# MoeTuitionsFeesWavierController Structure

## Constructor 依賴

- `IMoeTuitionsFeesWavierService`
  介面：IP_Web.Domain.School/ServiceLayer/Interface/IMoeTuitionsFeesWavierService.cs
  實作：IP_Web.Domain.School/ServiceLayer/MoeTuitionsFeesWavierService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<MoeTuitionsFeesWavierViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<MoeTuitionsFeesWavierViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<MoeTuitionsFeesWavierViewModel>

## DefinitionCollection

- `MoeTuitionsFeesWavierDefinitionCollection` -> IP_Web.Domain.School/ServiceLayer/StatDefinition/MoeTuitionsFeesWavierDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"MoeTuitionsFeesWavier"`
- `FormModel.DisplayForm` <- `"_PartialMoeTuitionsFeesWavierList"`
- `FormModel.FilterForm` <- `"_PartialMoeTuitionsFeesWavierFilter"`
- `FormModel.RptType` <- `"校務類"`
- `FormModel.DefinitionCollection` <- `moeTuitionsFeesWavierDefinitionCollection`
- `FormModel.Entity` <- `new MoeTuitionsFeesWavierViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
