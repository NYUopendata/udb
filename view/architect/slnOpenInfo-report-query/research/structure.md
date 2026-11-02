# 研究類 Structure

## Summary

| 指標 | 數值 |
|---|---:|
| controller 數量 | 13 |
| `ReportBaseController` 家族 | 13 |
| `FilterBaseController` 家族 | 0 |
| 可見 `DefinitionCollection` 類型數 | 13 |
| 可見 domain service 介面數 | 11 |

## 共通結構

- constructor 通常注入：
  - 類別專屬 `I*Service`
  - `IReadOnlyAppService<TViewModel>`
  - `IStatCardAppService<TViewModel>`
  - `IReadOnlyReportModel<TViewModel>`
  - `*DefinitionCollection`
- 建構子通常設定：
  - `FormModel.ControllerName`
  - `FormModel.DisplayForm`
  - `FormModel.FilterForm`
  - `FormModel.RptType`
  - `FormModel.DefinitionCollection`

## 代表性 service 介面

- `ISirdDerivativesService`
- `ISirdIndustryCooperativeResearchProjectRatioService`
- `ISirdIndustryCooperativeResearchProjectService`
- `ISirdIntellectualPropertyUseService`
- `ISirdPatentAndAuthorizedCountRatioService`
- `ISirdRegularTeacherActivitiesService`
- `ISirdRegularTeacherSurveyProjectFundsService`
- `ISirdSpinOutAndCooperativeEmployeesService`
- `ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService`
- `ISirdUniversityRegularTeacherActivitiesService`
- `IUniversityMtlService`

## 代表性 DefinitionCollection

- `SirdDerivativesDefinitionCollection`
- `SirdFullTeacherAndForeignExpertAcadExchangeDefinitionCollection`
- `SirdIndustryCooperativeResearchProjectCaseDefinitionCollection`
- `SirdIndustryCooperativeResearchProjectDefinitionCollection`
- `SirdIndustryCooperativeResearchProjectRatioDefinitionCollection`
- `SirdIntellectualPropertyUseDefinitionCollection`
- `SirdInternationalAndCorssStraitSeminarDefinitionCollection`
- `SirdPatentAndAuthorizedCountRatioDefinitionCollection`
- `SirdRegularTeacherActivitiesDefinitionCollection`
- `SirdRegularTeacherSurveyProjectFundsDefinitionCollection`
- `SirdSpinOutAndCooperativeEmployeesDefinitionCollection`
- `SirdUniversityFullTeacherAndForeignExpertAcadExchangeDefinitionCollection`
- `SirdUniversityRegularTeacherActivitiesDefinitionCollection`

*最後更新：2026-07-09*
