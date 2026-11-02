# SirdFullTeacherArrearsController Structure

## Constructor 依賴

- `ISirdFullTeacherArrearsService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdFullTeacherArrearsService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdFullTeacherArrearsService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdFullTeacherArrearsViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdFullTeacherArrearsViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdFullTeacherArrearsViewModel>

## DefinitionCollection

- `SirdFullTeacherArrearsDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdFullTeacherArrearsDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdFullTeacherArrears"`
- `FormModel.DisplayForm` <- `"_PartialSirdFullTeacherArrearsList"`
- `FormModel.FilterForm` <- `"_PartialSirdFullTeacherArrearsFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdFullTeacherArrearsDefinitionCollection`
- `FormModel.Entity` <- `new SirdFullTeacherArrearsViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
