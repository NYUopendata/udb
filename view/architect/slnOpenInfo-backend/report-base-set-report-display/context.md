# Report Base Set Report Display Context

## Context

- 此功能維護表冊主檔設定。
- `ReportDisplayController` 繼承 `MasterFormBaseController`，具備 filter、完整頁 CRUD 與快取清除動作。
- 表冊主檔是 `ReportDisplayContact` 與 `ReportOperator` 的 master。

## 責任

- 顯示表冊清單。
- 依群組、收集時間、使用狀態篩選表冊。
- 維護表冊主資料。
- 清除單筆或全部表冊快取。

## 邊界

- 不維護聯絡窗口 detail。
- 不維護操作者 detail。
- 快取鍵以 `REPORT_ID` 為單位，controller 只負責清除，不負責重建內容。

## Outcome

### 成功

- 可維護表冊主檔與篩選條件。
- 可清除單筆或全部表冊快取。

### 失敗

- service 失敗時回原表單。
- filter 參數不合法時結果依基底 filter 驗證處理。

### 例外

- `reportGroupList.ToList().Insert(...)` 對實際 `IEnumerable` 沒有效果，`ViewBag.ReportGroupList` 不會真的插入「請選擇」。
- `ClearCache()` 成功後仍回 `{ success = false, ... }` 的 JSON 形狀。
- `RemoveCache` 只以 `REPORT_ID` 清 cache，若不同 key 策略存在，這裡不會處理。

## Constraints

- `UsePartialEditPage = false`、`UsePartialDeletePage = false`，編輯 / 刪除都走完整頁。
- `StatusList` 固定為 `Current/Test/Temp`。
- `CollectPeriodList` 固定為 `3月/10月`。

*最後更新：2026-07-09*
