# StatGraduateStudentController Structure

## Constructor 依賴

- `IStatGraduateStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatGraduateStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatGraduateStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatGraduateStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatGraduateStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatGraduateStudentViewModel>

## DefinitionCollection

- `StatGraduateStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatGraduateStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatGraduateStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatGraduateStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatGraduateStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statGraduateStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatGraduateStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
