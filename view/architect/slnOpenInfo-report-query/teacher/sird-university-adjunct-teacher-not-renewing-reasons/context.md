# SirdUniversityAdjunctTeacherNotRenewingReasonsController Context

## Context

- 所在類別：`教職類`
- 所在檔案：`slnOpenInfo/Controllers/Report/Teahcer/SirdUniversityAdjunctTeacherNotRenewingReasonsController.cs`
- 繼承基底：`ReportBaseController<SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel>`
- domain project：`IP_Web.Domain.Teacher`

## Responsibility

- 把 `SirdUniversityAdjunctTeacherNotRenewingReasonsViewModel` 掛到共通報表查詢框架。
- 設定 `FormModel` 顯示設定，並在 `Initial()` 準備篩選下拉與初始 entity。

## Initial 摘要

`Result InitialResult = new Result(); ///Check /// var heipEduSystemList = DropDownList.GetHeipEduSystemAllList() .Select(c => new { c.HEIP_EDU_SYSTEM, c.HEIP_EDU_SYSTEM_NAME }).ToList(); var PeriodList = ReadOnlyAppReportService.GetAll(null).Where(x => x.ACTIVE.Equals("Y")).Selec...`

## Outcome

- 正常情況下由基底提供 Index / Filter / Read / Export / Download 等查詢流程。
- 若此 controller 有額外 action，詳見 [flows.md](./flows.md)。

*最後更新：2026-07-09*
