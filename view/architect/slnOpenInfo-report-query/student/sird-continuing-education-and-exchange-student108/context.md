# SirdContinuingEducationAndExchangeStudent108Controller Context

## Context

- 所在類別：`學生類`
- 所在檔案：`slnOpenInfo/Controllers/Report/Student/SirdContinuingEducationAndExchangeStudent108Controller.cs`
- 繼承基底：`ReportBaseController<SirdContinuingEducationAndExchangeStudentViewModel>`
- domain project：`IP_Web.Domain.Student`

## Responsibility

- 把 `SirdContinuingEducationAndExchangeStudentViewModel` 掛到共通報表查詢框架。
- 設定 `FormModel` 顯示設定，並在 `Initial()` 準備篩選下拉與初始 entity。

## Initial 摘要

`Result InitialResult = new Result(); //var heipEduSystemList = ContextManager.GetObjectSet(new SYS_HEIP_EDU_SYSTEM(), "SYS_HEIP_EDU_SYSTEM") // .Where(x => x.ACTIVE.Equals("Y") && x.HEIP_EDU_SYSTEM != "Other" && !x.HEIP_EDU_SYSTEM.Contains("T")).OrderBy(x => x.SORTING_CODE).Selec...`

## Outcome

- 正常情況下由基底提供 Index / Filter / Read / Export / Download 等查詢流程。
- 若此 controller 有額外 action，詳見 [flows.md](./flows.md)。

*最後更新：2026-07-09*
