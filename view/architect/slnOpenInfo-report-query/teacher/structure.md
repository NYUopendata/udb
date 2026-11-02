# 教職類 Structure

## Summary

| 指標 | 數值 |
|---|---:|
| controller 數量 | 39 |
| `ReportBaseController` 家族 | 39 |
| `FilterBaseController` 家族 | 0 |
| 可見 `DefinitionCollection` 類型數 | 38 |
| 可見 domain service 介面數 | 37 |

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

- `IMoePrivateUniversityInsideRegularTeacherPayAndRateService`
- `IMoeUniversityOutsideRegularTeacherPayAndRateService`
- `ISirdActualTeachingMoreThanBasicTeachHoursService`
- `ISirdEmplotmentCounselorService`
- `ISirdFullTeacherArrearsService`
- `ISirdPrivateUniversityBackPayService`
- `ISirdReduceTeachingHoursService`
- `ISirdRegularResearchersService`
- `ISirdRegularTeacherClassHourService`
- `ISirdUniversityActualTeachingMoreThanBasicTeachHoursService`
- `ISirdUniversityBasicTeachHoursService`
- `ISirdUniversityFullTeacherLvUpAndRateService`
- `ISirdUniversityNonRegularOutsideTeacherAndRateService`
- `ISirdUniversityNotReEmploymentReasonService`
- `ISirdUniversityOutsideTeacherAndRateService`
- `ISirdUniversityOutsideTeacherAndRate_NewService`
- `ISirdUniversityPartTimeTeacherEmploymentSituationService`
- `ISirdUniversityPartTimeTeacherNotRehireReasonsService`
- `ISirdUniversityPaymentOfAcademicService`
- `ISirdUniversityReduceTeachingHoursService`

## 代表性 DefinitionCollection

- `MoePrivateUniversityInsideRegularTeacherPayAndRateDefinitionCollection`
- `MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection`
- `SirdActualTeachingMoreThanBasicTeachHoursDefinitionCollection`
- `SirdEmplotmentCounselorDefinitionCollection`
- `SirdFullTeacherArrearsDefinitionCollection`
- `SirdPrivateUniversityBackPayDefinitionCollection`
- `SirdReduceTeachingHoursDefinitionCollection`
- `SirdRegularTeacherClassHourDefinitionCollection`
- `SirdUniversityActualTeachingMoreThanBasicTeachHoursDefinitionCollection`
- `SirdUniversityAdjunctTeacherAppointedReasonsDefinitionCollection`
- `SirdUniversityAdjunctTeacherNotRenewingReasonsDefinitionCollection`
- `SirdUniversityBasicTeachHoursDefinitionCollection`
- `SirdUniversityFullTeacherLvUpAndRateDefinitionCollection`
- `SirdUniversityNonRegularOutsideTeacherAndRateDefinitionCollection`
- `SirdUniversityNotReEmploymentReasonDefinitionCollection`
- `SirdUniversityOutsideTeacherAndRateDefinitionCollection`
- `SirdUniversityOutsideTeacherAndRate_NewDefinitionCollection`
- `SirdUniversityPartTimeTeacherEmploymentSituationDefinitionCollection`
- `SirdUniversityPartTimeTeacherNotRehireReasonsDefinitionCollection`
- `SirdUniversityPaymentOfAcademicDefinitionCollection`

*最後更新：2026-07-09*
