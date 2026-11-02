# SirdUniversityFullTeacherLvUpAndRateController Structure

## Constructor 依賴

- `ISirdUniversityFullTeacherLvUpAndRateService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityFullTeacherLvUpAndRateService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityFullTeacherLvUpAndRateService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityFullTeacherLvUpAndRateViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityFullTeacherLvUpAndRateViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityFullTeacherLvUpAndRateViewModel>

## DefinitionCollection

- `SirdUniversityFullTeacherLvUpAndRateDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityFullTeacherLvUpAndRateDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityFullTeacherLvUpAndRate"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityFullTeacherLvUpAndRateList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityFullTeacherLvUpAndRateFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityFullTeacherLvUpAndRateDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityFullTeacherLvUpAndRateViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.PromotionType` <- `promotionType`

*最後更新：2026-07-09*
