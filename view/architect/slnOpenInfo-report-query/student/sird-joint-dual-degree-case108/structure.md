# SirdJointDualDegreeCase108Controller Structure

## Constructor 依賴

- `ISirdJointDualDegreeCase108Service`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualDegreeCase108Service.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdJointDualDegreeCase108Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdJointDualDegreeCaseViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdJointDualDegreeCaseViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdJointDualDegreeCaseViewModel>

## DefinitionCollection

- `SirdJointDualDegreeCase108DefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualDegreeCase108DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdJointDualDegreeCase108"`
- `FormModel.DisplayForm` <- `"_PartialSirdJointDualDegreeCase108List"`
- `FormModel.FilterForm` <- `"_PartialSirdJointDualDegreeCaseFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdJointDualDegreeCaseDefinition`
- `FormModel.Entity` <- `new SirdJointDualDegreeCaseViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `new SelectList(genderList.ToList(), "DATA_ID", "DATA_NAME")`
- `ViewBag.AreaNationList` <- `SystemComboBoxList.GetAreaNationList()`

*最後更新：2026-07-09*
