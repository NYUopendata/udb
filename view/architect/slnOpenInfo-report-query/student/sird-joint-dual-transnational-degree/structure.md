# SirdJointDualTransnationalDegreeController Structure

## Constructor 依賴

- `ISirdJointDualTransnationalDegreeService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdJointDualTransnationalDegreeService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdJointDualTransnationalDegreeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdJointDualTransnationalDegreeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdJointDualTransnationalDegreeViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdJointDualTransnationalDegreeViewModel>

## DefinitionCollection

- `SirdJointDualTransnationalDegreeDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualTransnationalDegreeDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdJointDualTransnationalDegree"`
- `FormModel.DisplayForm` <- `"_PartialSirdJointDualTransnationalDegreeList"`
- `FormModel.FilterForm` <- `"_PartialSirdJointDualTransnationalDegreeFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdJointDualTransnationalDegreeDefinitionCollection`
- `FormModel.Entity` <- `new SirdJointDualTransnationalDegreeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `new SelectList(genderList.ToList(), "DATA_ID", "DATA_NAME")`
- `ViewBag.AreaNationList` <- `SystemComboBoxList.GetAreaNationList()`

*最後更新：2026-07-09*
