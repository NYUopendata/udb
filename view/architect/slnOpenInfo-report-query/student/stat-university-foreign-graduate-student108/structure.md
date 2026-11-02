# StatUniversityForeignGraduateStudent108Controller Structure

## Constructor 依賴

- `IStatUniversityForeignGraduateStudent108Service`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityForeignGraduateStudent108Service.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversityForeignGraduateStudent108Service.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityForeignGraduateStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityForeignGraduateStudentViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityForeignGraduateStudent108DefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityForeignGraduateStudent108DefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityForeignGraduateStudent108"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityForeignGraduateStudent108List"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityForeignGraduateStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statUniversityForeignGraduateStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityForeignGraduateStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.AreaNationList` <- `SystemComboBoxList.GetAreaNationList()`

*最後更新：2026-07-09*
