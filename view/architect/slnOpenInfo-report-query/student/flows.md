# 學生類 Flows

## 共通流程

```mermaid
flowchart TD
  A[GET Index] --> B[controller.Initial]
  B --> C[準備 ViewBag / FormModel.Entity]
  C --> D[顯示 ReportBasePage]
  D --> E[POST Filter]
  E --> F[ReadOnlyAppReportService.GetAll]
  F --> G[domain ReadOnlyReportService.FilterExecuting]
  G --> H[AsPagination]
  H --> I[回 PartialView]
  I --> J[POST Export]
  J --> K[GenerateExcel / Download]
```

## 類別觀察

- `ReportBaseController` 家族：`52` 支
- `FilterBaseController` 家族：`1` 支
- 代表性 controller：
- `SirdCollegeGrandPeopleController` -> `SirdCollegeGrandPeopleViewModel`
- `SirdContinuingEducationAndExchangeStudent108Controller` -> `SirdContinuingEducationAndExchangeStudentViewModel`
- `SirdContinuingEducationAndExchangeStudentController` -> `SirdContinuingEducationAndExchangeStudentViewModel`
- `SirdFreshmanSourceController` -> `SirdFreshmanSourceViewModel`
- `SirdGraudatedMasterAndDoctorateThesisController` -> `SirdGraudatedMasterAndDoctorateThesisViewModel`
- `SirdInternshipRightsProtectionController` -> `SirdInternshipRightsProtectionViewModel`
- `SirdInternshipSituationController` -> `SirdInternshipSituationViewModel`
- `SirdJointDualDegreeCase108Controller` -> `SirdJointDualDegreeCaseViewModel`

*最後更新：2026-07-09*
