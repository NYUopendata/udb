# 研究類 Flows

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

- `ReportBaseController` 家族：`13` 支
- `FilterBaseController` 家族：`0` 支
- 代表性 controller：
- `SirdDerivativesController` -> `SirdDerivativesViewModel`
- `SirdFullTeacherAndForeignExpertAcadExchangeController` -> `SirdFullTeacherAndForeignExpertAcadExchangeViewModel`
- `SirdIndustryCooperativeResearchProjectCaseController` -> `SirdIndustryCooperativeResearchProjectCaseViewModel`
- `SirdIndustryCooperativeResearchProjectController` -> `SirdIndustryCooperativeResearchProjectViewModel`
- `SirdIndustryCooperativeResearchProjectRatioController` -> `SirdIndustryCooperativeResearchProjectRatioViewModel`
- `SirdIntellectualPropertyUseController` -> `SirdIntellectualPropertyUseViewModel`
- `SirdInternationalAndCorssStraitSeminarController` -> `SirdInternationalAndCorssStraitSeminarViewModel`
- `SirdPatentAndAuthorizedCountRatioController` -> `SirdPatentAndAuthorizedCountRatioViewModel`

*最後更新：2026-07-09*
