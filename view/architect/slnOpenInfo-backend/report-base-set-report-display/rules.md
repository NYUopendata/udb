# Report Base Set Report Display Rules

## 業務邏輯

- `BeforeAddorUpdate` 會把啟用中的 `SBR_REPORT_GROUP` 組成下拉資料。
- `FilterExecuting` 直接在 `_service.GetAll()` 結果上依 `ReportGroup`、`CollectPeriod`、`Status` 過濾。
- `RemoveCache` 先取主表的 `REPORT_ID` 再呼叫 `MemoryCache.Cache.Remove(reportId)`。

## 禁止

- 不可把快取清除視為資料更新；這裡只碰快取，不改 DB。
- 不可把表冊主檔與聯絡窗口 / 操作者 detail 混為一個設定層。

## 條件

- `IReportDisplayService`、`IReportGroupService`、`ISysSequenceService` 必須可注入。
- `MemoryCache.Cache` 必須可存取。

*最後更新：2026-07-09*
