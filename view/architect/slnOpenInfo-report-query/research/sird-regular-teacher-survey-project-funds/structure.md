# SirdRegularTeacherSurveyProjectFundsController Structure

## Constructor 依賴

- `ISirdRegularTeacherSurveyProjectFundsService`
  介面：Service/Research/IP_Web.Domain.Research/ServiceLayer/Interface/ISirdRegularTeacherSurveyProjectFundsService.cs
  實作：Service/Research/IP_Web.Domain.Research/ServiceLayer/SirdRegularTeacherSurveyProjectFundsService.cs

## ReadOnly / Model 依賴

- `IReadOnlyAppService<T>`：IReadOnlyAppService<SirdRegularTeacherSurveyProjectFundsViewModel>
- `IReadOnlyReportModel<T>`：IReadOnlyReportModel<SirdRegularTeacherSurveyProjectFundsViewModel>
- `IStatCardAppService<T>`：IStatCardAppService<SirdRegularTeacherSurveyProjectFundsViewModel>

## DefinitionCollection

- `SirdRegularTeacherSurveyProjectFundsDefinitionCollection` -> Service/Research/IP_Web.Domain.Research/ServiceLayer/StatDefinition/SirdRegularTeacherSurveyProjectFundsDefinitionCollection.cs

## FormModel 指派

- `FormModel.ControllerName` <- `"SirdRegularTeacherSurveyProjectFunds"`
- `FormModel.DisplayForm` <- `"_PartialSirdRegularTeacherSurveyProjectFundsList"`
- `FormModel.FilterForm` <- `"_PartialSirdRegularTeacherSurveyProjectFundsFilter"`
- `FormModel.RptType` <- `"研究類"`
- `FormModel.DefinitionCollection` <- `sirdRegularTeacherSurveyProjectFundsDefinitionCollection`
- `FormModel.Entity` <- `new SirdRegularTeacherSurveyProjectFundsViewModel()`

## ViewBag 指派

- `ViewBag.PeriodList` <- `new SelectList(PeriodList.ToList(), "YEAR")`
- `ViewBag.BuildTypeList` <- `SystemComboBoxList.GetBuildTypeList()`
- `ViewBag.universityTypeList` <- `SystemComboBoxList.GetUniversityTypeList()`
- `ViewBag.universityList` <- `DropDownList.GetCurrentUniversityList()`

*最後更新：2026-07-09*
