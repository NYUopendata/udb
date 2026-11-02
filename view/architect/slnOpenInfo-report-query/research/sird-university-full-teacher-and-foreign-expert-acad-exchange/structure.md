# SirdUniversityFullTeacherAndForeignExpertAcadExchangeController Structure

## Constructor 依賴

- `ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdUniversityFullTeacherAndForeignExpertAcadExchangeService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel>

## DefinitionCollection

- `SirdUniversityFullTeacherAndForeignExpertAcadExchangeDefinitionCollection` -> 未解析

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdUniversityFullTeacherAndForeignExpertAcadExchange"`
- `FormModel.DisplayForm` <- `"_PartialSirdUniversityFullTeacherAndForeignExpertAcadExchangeList"`
- `FormModel.FilterForm` <- `"_PartialSirdUniversityFullTeacherAndForeignExpertAcadExchangeFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `; } public override string CardForm => string.Empty`
- `FormModel.Entity` <- `new SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
