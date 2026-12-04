# StatForeignStudentController Structure

## Constructor 依賴

- `IStatForeignStudentService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatForeignStudentService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatForeignStudentService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatForeignStudentViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatForeignStudentViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<StatForeignStudentViewModel>

## DefinitionCollection

- `StatForeignStudentDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatForeignStudentDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatForeignStudent"`
- `FormModel.DisplayForm` <- `"_PartialStatForeignStudentList"`
- `FormModel.FilterForm` <- `"_PartialStatForeignStudentFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `statForeignStudentDefinitionCollection`
- `FormModel.Entity` <- `new StatForeignStudentViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList.ToList(), "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
