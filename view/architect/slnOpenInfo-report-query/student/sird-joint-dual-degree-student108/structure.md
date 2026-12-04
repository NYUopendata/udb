# SirdJointDualDegreeStudent108Controller Structure

## Constructor 依賴

- `ISirdJointDualDegreeStudent108Service`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualDegreeStudent108Service.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdJointDualDegreeStudent108Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdJointDualDegreeStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdJointDualDegreeStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdJointDualDegreeStudentViewModel>

## DefinitionCollection

- `SirdJointDualDegreeStudent108DefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualDegreeStudent108DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdJointDualDegreeStudent108"`
- `FormModel.DisplayForm` <- `"_PartialSirdJointDualDegreeStudent108List"`
- `FormModel.FilterForm` <- `"_PartialSirdJointDualDegreeStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdJointDualDegreeStudentDefinitionCollection`
- `FormModel.Entity` <- `new SirdJointDualDegreeStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.AreaNationList` <- `SystemComboBoxList.GetAreaNationList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `new SelectList(genderList.ToList(), "DATA_ID", "DATA_NAME")`

*最後更新：2026-07-09*
