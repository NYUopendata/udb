# SirdIndustryCooperativeResearchProjectRatioController Rules

## Observed Rules

- 這支 controller 主要遵守 `ReportBaseController<SirdIndustryCooperativeResearchProjectRatioViewModel>` 家族規則。
- 真正查詢條件通常在下層 domain/service 的 `FilterExecuting`。
- `Initial()` 主要負責 UI 篩選狀態準備。

## Visible Exceptions

- `CardForm`：`"_PartialSirdIndustryCooperativeResearchProjectRatioCard"`
- `uses_current_university_list`：`true`
- `uses_public_university_list`：`false`
- `uses_heip_edu_system_list`：`false`

## Limits

- 這份 controller artifact 只覆蓋可見 controller 與可解析檔案路徑。
- 若 service 實作透過其他 project 或外部 binary 轉接，矩陣可能只解析到介面或 project 邊界。

*最後更新：2026-07-09*
