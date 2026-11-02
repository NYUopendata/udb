# MoeUniversityOutsideRegularTeacherPayAndRateController Structure

## Constructor 依賴

- `IMoeUniversityOutsideRegularTeacherPayAndRateService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IMoeUniversityOutsideRegularTeacherPayAndRateService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/MoeUniversityOutsideRegularTeacherPayAndRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<MoeUniversityOutsideRegularTeacherPayAndRateViewModel>

## DefinitionCollection

- `MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"MoeUniversityOutsideRegularTeacherPayAndRate"`
- `FormModel.DisplayForm` <- `"_PartialMoeUniversityOutsideRegularTeacherPayAndRateList"`
- `FormModel.FilterForm` <- `"_PartialMoeUniversityOutsideRegularTeacherPayAndRateFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `moeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection`
- `FormModel.Entity` <- `new MoeUniversityOutsideRegularTeacherPayAndRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.TeacherType` <- `teacherType`

*最後更新：2026-07-09*
