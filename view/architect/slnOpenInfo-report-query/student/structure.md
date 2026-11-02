# 學生類 Structure

## Summary

| 指標 | 數值 |
|---|---:|
| controller 數量 | 53 |
| `ReportBaseController` 家族 | 52 |
| `FilterBaseController` 家族 | 1 |
| 可見 `DefinitionCollection` 類型數 | 51 |
| 可見 domain service 介面數 | 49 |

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

- `ISirdCollegeGrandPeopleService`
- `ISirdContinuingEducationAndExchangeStudent108Service`
- `ISirdContinuingEducationAndExchangeStudentService`
- `ISirdFreshmanSourceService`
- `ISirdInternshipRightsProtectionService`
- `ISirdInternshipSituationService`
- `ISirdJointDualDegreeCase108Service`
- `ISirdJointDualDegreeCaseService`
- `ISirdJointDualDegreeStudent108Service`
- `ISirdJointDualDegreeStudentService`
- `ISirdJointDualTransnationalDegree108Service`
- `ISirdJointDualTransnationalDegreeService`
- `ISirdParticipationService`
- `ISirdProlongedStudyStudentService`
- `ISirdStudentOutsideSchoolTrainingService`
- `ISirdStudySituationDoubleMajorService`
- `ISirdStudySituationInterscholasticService`
- `ISirdStudySituationMinorService`
- `ISirdUniversityAdjunctAssistantService`
- `ISirdUniversityPartTimeStipendSituationService`

## 代表性 DefinitionCollection

- `SirdCollegeGrandPeopleDefinitionCollection`
- `SirdContinuingEducationAndExchangeStudent108DefinitionCollection`
- `SirdContinuingEducationAndExchangeStudentDefinitionCollection`
- `SirdFreshmanSourceDefinitionCollection`
- `SirdGraudatedMasterAndDoctorateThesisDefinitionCollection`
- `SirdInternshipRightsProtectionDefinitionCollection`
- `SirdInternshipSituationDefinitionCollection`
- `SirdJointDualDegreeCase108DefinitionCollection`
- `SirdJointDualDegreeCaseDefinitionCollection`
- `SirdJointDualDegreeStudent108DefinitionCollection`
- `SirdJointDualDegreeStudentDefinitionCollection`
- `SirdJointDualTransnationalDegree108DefinitionCollection`
- `SirdJointDualTransnationalDegreeDefinitionCollection`
- `SirdParticipationDefinitionCollection`
- `SirdProlongedStudyStudentDefinitionCollection`
- `SirdStudySituationDoubleMajorDefinitionCollection`
- `SirdStudySituationInterscholasticDefinitionCollection`
- `SirdStudySituationMinorDefinitionCollection`
- `SirdUniversityAdjunctAssistantDefinitionCollection`
- `SirdUniversityAdjunctAssistantPaymentAmountDefinitionCollection`

*最後更新：2026-07-09*
