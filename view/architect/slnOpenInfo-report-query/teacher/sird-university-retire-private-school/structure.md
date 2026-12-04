# SirdUniversityRetirePrivateSchoolController Structure

## Constructor 依賴

- `ISirdUniversityRetirePrivateSchoolService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityRetirePrivateSchoolService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityRetirePrivateSchoolService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityRetirePrivateSchoolViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityRetirePrivateSchoolViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityRetirePrivateSchoolViewModel>

## DefinitionCollection

- `SirdUniversityRetirePrivateSchoolDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityRetirePrivateSchoolDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityRetirePrivateSchool"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityRetirePrivateSchoolList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityRetirePrivateSchoolFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityRetirePrivateSchoolDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityRetirePrivateSchoolViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`

*最後更新：2026-07-09*
