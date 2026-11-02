# SirdCollegeGrandPeopleController Structure

## Constructor 依賴

- `ISirdCollegeGrandPeopleService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/ISirdCollegeGrandPeopleService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/SirdCollegeGrandPeopleService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdCollegeGrandPeopleViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdCollegeGrandPeopleViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `SirdCollegeGrandPeopleDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdCollegeGrandPeopleDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdCollegeGrandPeople"`
- `FormModel.DisplayForm` <- `"_PartialSirdCollegeGrandPeopleList"`
- `FormModel.FilterForm` <- `"_PartialSirdCollegeGrandPeopleFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `sirdCollegeGrandPeopleDefinition`
- `FormModel.Entity` <- `new SirdCollegeGrandPeopleViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`

*最後更新：2026-07-09*
