# SirdEmplotmentCounselorController Structure

## Constructor 依賴

- `ISirdEmplotmentCounselorService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdEmplotmentCounselorService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdEmplotmentCounselorService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdEmplotmentCounselorViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdEmplotmentCounselorViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdEmplotmentCounselorViewModel>

## DefinitionCollection

- `SirdEmplotmentCounselorDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdEmplotmentCounselorDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdEmplotmentCounselor"`
- `FormModel.DisplayForm` <- `"_PartialSirdEmplotmentCounselorList"`
- `FormModel.FilterForm` <- `"_PartialSirdEmplotmentCounselorFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdEmplotmentCounselorDefinitionCollection`
- `FormModel.Entity` <- `new SirdEmplotmentCounselorViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
