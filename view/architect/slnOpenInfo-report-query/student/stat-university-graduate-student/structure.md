# StatUniversityGraduateStudentController Structure

## Constructor 依賴

- `IStatUniversityGraduateStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatUniversityGraduateStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatUniversityGraduateStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatUniversityGraduateStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatUniversityGraduateStudentViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatUniversityGraduateStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatUniversityGraduateStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatUniversityGraduateStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatUniversityGraduateStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatUniversityGraduateStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statUniversityGraduateStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatUniversityGraduateStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
