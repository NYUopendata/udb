# 校務類 Structure

## Summary

| 指標 | 數值 |
|---|---:|
| controller 數量 | 19 |
| `ReportBaseController` 家族 | 19 |
| `FilterBaseController` 家族 | 0 |
| 可見 `DefinitionCollection` 類型數 | 19 |
| 可見 domain service 介面數 | 18 |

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

- `IMoeTuitionsFeesWavierService`
- `ISirdAssistancesForStudentResourceService`
- `ISirdAssistancesForStudentService`
- `ISirdCoursesAndRatioService`
- `ISirdDirectorAndSupervisorListService`
- `ISirdGraduateEarnService`
- `ISirdIRWebsiteListService`
- `ISirdMemberOfTheBoardRelativesByBloodService`
- `ISirdRegularAdjunctTeacherRatioService`
- `ISirdRequiredElectiveSubjectEarnService`
- `ISirdSchoolFeesChargesStandardsService`
- `ISirdTuitionTollCollegeService`
- `ISirdTuitionTollCollege_NewService`
- `IStatAccommodationStatusService`
- `IStatLibaryBookInforMationFundingService`
- `IStatLibaryService`
- `IStatSchoolBuildingsAndAreaService`
- `IStatStudentDormitoryService`

## 代表性 DefinitionCollection

- `MoeTuitionsFeesWavierDefinitionCollection`
- `SirdAssistancesForStudentDefinitionCollection`
- `SirdAssistancesForStudentResourceDefinitionCollection`
- `SirdCoursesAndRatioDefinitionCollection`
- `SirdDirectorAndSupervisorListDefinitionCollection`
- `SirdGraduateEarnDefinitionCollection`
- `SirdIRWebsiteListDefinitionCollection`
- `SirdMemberOfTheBoardRelativesByBloodDefinitionCollection`
- `SirdRegularAdjunctTeacherRatioDefinitionCollection`
- `SirdRequiredElectiveSubjectEarnDefinitionCollection`
- `SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection`
- `SirdSchoolFeesChargesStandardsDefinitionCollection`
- `SirdTuitionTollCollegeDefinitionCollection`
- `SirdTuitionTollCollege_NewDefinitionCollection`
- `StatAccommodationStatusDefinitionCollection`
- `StatLibaryBookInforMationFundingDefinitionCollection`
- `StatLibaryDefinitionCollection`
- `StatSchoolBuildingsAndAreaDefinitionCollection`
- `StatStudentDormitoryDefinitionCollection`

*最後更新：2026-07-09*
