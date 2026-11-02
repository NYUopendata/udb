# StatForeignStudentGroupByIdentityController Structure

## Constructor 依賴

- `IStatForeignStudentGroupByIdentityService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStatForeignStudentGroupByIdentityService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StatForeignStudentGroupByIdentityService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StatForeignStudentGroupByIdentityViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StatForeignStudentGroupByIdentityViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StatForeignStudentGroupByIdentityDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StatForeignStudentGroupByIdentityDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StatForeignStudentGroupByIdentity"`
- `FormModel.DisplayForm` <- `"_PartialStatForeignStudentGroupByIdentityList"`
- `FormModel.FilterForm` <- `"_PartialStatForeignStudentGroupByIdentityFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `Definition`
- `FormModel.Entity` <- `new StatForeignStudentGroupByIdentityViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.AreaNationList` <- `SystemComboBoxList.GetAreaNationList()`

*最後更新：2026-07-09*
