# StatUniversityForeignGraduateStudentController Structure

## Constructor 依賴

- `IStatUniversityForeignGraduateStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityForeignGraduateStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversityForeignGraduateStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityForeignGraduateStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityForeignGraduateStudentViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityForeignGraduateStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityForeignGraduateStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityForeignGraduateStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityForeignGraduateStudentList"`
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

*最後更新：2026-07-09*
