# 一覽表：行政主管人數與去年比較

## Metadata

- item_type: `issue`
- issue_id: `ULIST-DEFERRED-02`
- status: `deferred`（使用者指定暫時擱置）
- decision_date: `2026-11-03`
- source: 使用者指示「目前這三組暫時擱置，記錄在external/issues裡」
- baseline_commit: `0f47e060e`

## 需求與目前落差

需求：每校需有12位行政主管；不足12位時，不得少於去年填報人數。12不是人數上限。

現況：目前只判斷是否存在Manager，尚未實作12位門檻及去年人數查詢、比較。

## 擱置與恢復條件

暫停此項實作，保留未完成狀態；擱置不代表需求取消或已通過驗收。待使用者明確指示恢復後再排入工作，不因後續處理其他驗收事項而自動重啟。

恢復後的驗收方向：恢復時確認角色計數範圍與去年對照期間；以批次QueryService取得基準，補門檻上下、少於去年、無基準及跨校隔離案例。

資料庫功能驗收僅可使用隔離容器；正式資料庫只能唯讀取得schema或必要基準。恢復時更新worklog、handoff並建立原子提交。

## 追溯

- [業務規則比對](../../core/design/ulist-cli-migration/business-rule-review-i33.md)
- [目前進度與交接](../../core/design/ulist-cli-migration/handoff.md)
