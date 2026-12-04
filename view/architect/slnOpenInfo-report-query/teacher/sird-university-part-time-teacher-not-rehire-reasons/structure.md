# SirdUniversityPartTimeTeacherNotRehireReasonsController Structure

## Constructor 依賴

- `ISirdUniversityPartTimeTeacherNotRehireReasonsService`
  介面：IP_Web.Domain.Teacher/ServiceLayer/Interface/ISirdUniversityPartTimeTeacherNotRehireReasonsService.cs
  實作：IP_Web.Domain.Teacher/ServiceLayer/SirdUniversityPartTimeTeacherNotRehireReasonsService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityPartTimeTeacherNotRehireReasonsViewModel>

## DefinitionCollection

- `SirdUniversityPartTimeTeacherNotRehireReasonsDefinitionCollection` -> IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/SirdUniversityPartTimeTeacherNotRehireReasonsDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityPartTimeTeacherNotRehireReasons"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityPartTimeTeacherNotRehireReasonsList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityPartTimeTeacherNotRehireReasonsFilter"`
- `FormModel.RptType` <- `"教職類"`
- `FormModel.DefinitionCollection` <- `sirdUniversityNotReEmploymentReasonDefinitionCollection`
- `FormModel.Entity` <- `new SirdUniversityPartTimeTeacherNotRehireReasonsViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
