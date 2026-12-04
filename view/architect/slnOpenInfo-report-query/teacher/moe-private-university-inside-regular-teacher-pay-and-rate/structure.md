# MoePrivateUniversityInsideRegularTeacherPayAndRateController Structure

## Constructor 依賴

- `IMoePrivateUniversityInsideRegularTeacherPayAndRateService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/IMoePrivateUniversityInsideRegularTeacherPayAndRateService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/MoePrivateUniversityInsideRegularTeacherPayAndRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel>

## DefinitionCollection

- `MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"MoePrivateUniversityInsideRegularTeacherPayAndRate"`
- `FormModel.DisplayForm` <- `"_PartialMoePrivateUniversityInsideRegularTeacherPayAndRateList"`
- `FormModel.FilterForm` <- `"_PartialMoePrivateUniversityInsideRegularTeacherPayAndRateFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `moePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection`
- `FormModel.Entity` <- `new MoePrivateUniversityInsideRegularTeacherPayAndRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetPrivateCurrentUniversityList()`

*最後更新：2026-07-09*
