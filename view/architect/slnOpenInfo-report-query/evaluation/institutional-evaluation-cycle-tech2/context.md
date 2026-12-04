# InstitutionalEvaluationCycleTech2Controller Context

## Context

- 所在類別：`校務評鑑`
- 所在檔案：`slnOpenInfo/Controllers/Report/Evaluation/InstitutionalEvaluationCycleTech2Controller.cs`
- 繼承基底：`ReportBaseController<InstitutionalEvaluationCycleTech2ViewModel>`
- domain project：`IP_Web.Domain.Evaluation`

## Responsibility

- 把 `InstitutionalEvaluationCycleTech2ViewModel` 掛到共通報表查詢框架。
- 設定 `FormModel` 顯示設定，並在 `Initial()` 準備篩選下拉與初始 entity。

## Initial 摘要

`Result InitialResult = new Result(); // 取得資料，例如 _service 或直接 ReadOnlyAppReportService var dataList = ReadOnlyAppReportService.GetAll(string.Empty) .Where(x => x.ACTIVE.Equals("Y")) .OrderBy(x => x.YEAR) .ThenBy(x => x.UNIVERSITY_ID) .ToList(); FormModel.Entity = new Institutional...`

## Outcome

- 正常情況下由基底提供 Index / Filter / Read / Export / Download 等查詢流程。
- 若此 controller 有額外 action，詳見 [flows.md](./flows.md)。

*最後更新：2026-07-09*
