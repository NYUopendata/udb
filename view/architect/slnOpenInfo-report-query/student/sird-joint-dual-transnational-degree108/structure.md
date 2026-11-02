# SirdJointDualTransnationalDegree108Controller Structure

## Constructor 依賴

- `ISirdJointDualTransnationalDegree108Service`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualTransnationalDegree108Service.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdJointDualTransnationalDegree108Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdJointDualTransnationalDegree108ViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdJointDualTransnationalDegree108ViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdJointDualTransnationalDegree108ViewModel>

## DefinitionCollection

- `SirdJointDualTransnationalDegree108DefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualTransnationalDegree108DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdJointDualTransnationalDegree108"`
- `FormModel.DisplayForm` <- `"_PartialSirdJointDualTransnationalDegree108List"`
- `FormModel.FilterForm` <- `"_PartialSirdJointDualTransnationalDegree108Filter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdJointDualTransnationalDegreeDefinitionCollection`
- `FormModel.Entity` <- `new SirdJointDualTransnationalDegree108ViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `new SelectList(genderList.ToList(), "DATA_ID", "DATA_NAME")`
- `ViewBag.AreaNationList` <- `SystemComboBoxList.GetAreaNationList()`

*最後更新：2026-07-09*
