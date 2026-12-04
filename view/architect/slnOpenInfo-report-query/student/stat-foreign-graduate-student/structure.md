# StatForeignGraduateStudentController Structure

## Constructor 依賴

- `IStatForeignGraduateStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatForeignGraduateStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatForeignGraduateStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatForeignGraduateStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatForeignGraduateStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatForeignGraduateStudentViewModel>

## DefinitionCollection

- `StatForeignGraduateStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatForeignGraduateStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatForeignGraduateStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatForeignGraduateStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatForeignGraduateStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statForeignGraduateStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatForeignGraduateStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
