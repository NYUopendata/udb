# TourStatStudentStatisticsController Context

## Context

- 所在類別：`學生類`
- 所在檔案：`slnOpenInfo/Controllers/Report/Student/TourStatStudentStatisticsController.cs`
- 繼承基底：`FilterBaseController<StatStudentViewModel, OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW, IStatStudent>`
- domain project：`IP_Web.Domain.Student`

## Responsibility

- 把 `StatStudentViewModel, OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW, IStatStudent` 掛到共通報表查詢框架。
- 設定 `FormModel` 顯示設定，並在 `Initial()` 準備篩選下拉與初始 entity。

## Initial 摘要

`此 controller 未顯式覆寫 Initial，或 regex 未能安全擷取。`

## Outcome

- 正常情況下由基底提供 Index / Filter / Read / Export / Download 等查詢流程。
- 若此 controller 有額外 action，詳見 [flows.md](./flows.md)。

*最後更新：2026-07-09*
