# 校務評鑑 Structure

## Summary

| 指標 | 數值 |
|---|---:|
| controller 數量 | 5 |
| `ReportBaseController` 家族 | 5 |
| `FilterBaseController` 家族 | 0 |
| 可見 `DefinitionCollection` 類型數 | 5 |
| 可見 domain service 介面數 | 5 |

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

- `IInstitutionalEvaluationCycle1Service`
- `IInstitutionalEvaluationCycle2Service`
- `IInstitutionalEvaluationCycle3Service`
- `IInstitutionalEvaluationCycleTech1Service`
- `IInstitutionalEvaluationCycleTech2Service`

## 代表性 DefinitionCollection

- `InstitutionalEvaluationCycle1DefinitionCollection`
- `InstitutionalEvaluationCycle2DefinitionCollection`
- `InstitutionalEvaluationCycle3DefinitionCollection`
- `InstitutionalEvaluationCycleTech1DefinitionCollection`
- `InstitutionalEvaluationCycleTech2DefinitionCollection`

*最後更新：2026-07-09*
