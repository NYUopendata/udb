# StudbChineseDegreeSuspensionStatusController Structure

## Constructor 依賴

- `IStudbChineseDegreeSuspensionStatusService`
  介面：IP_Web.Domain.Student/ServiceLayer/Interface/IStudbChineseDegreeSuspensionStatusService.cs
  實作：IP_Web.Domain.Student/ServiceLayer/StudbChineseDegreeSuspensionStatusService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<StudbChineseDegreeSuspensionStatusViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<StudbChineseDegreeSuspensionStatusViewModel>
- `IStatCardAppService<T>`：未顯示

## DefinitionCollection

- `StudbChineseDegreeSuspensionStatusDefinitionCollection` -> IP_Web.Domain.Student/ServiceLayer/StatDefinition/StudbChineseDegreeSuspensionStatusDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"StudbChineseDegreeSuspensionStatus"`
- `FormModel.DisplayForm` <- `"_PartialStudbChineseDegreeSuspensionStatusList"`
- `FormModel.FilterForm` <- `"_PartialStudbChineseDegreeSuspensionStatusFilter"`
- `FormModel.RptType` <- `"學生類"`
- `FormModel.DefinitionCollection` <- `studbChineseDegreeSuspensionStatusDefinitionCollection`
- `FormModel.Entity` <- `new StudbChineseDegreeSuspensionStatusViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`
- `ViewBag.heipEduSystemList` <- `new SelectList(heipEduSystemList, "HEIP_EDU_SYSTEM", "HEIP_EDU_SYSTEM_NAME")`
- `ViewBag.genderList` <- `SystemComboBoxList.GetGenderList()`

*最後更新：2026-07-09*
