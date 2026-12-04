# 一覽表：不可全校學系皆停招

## Metadata

- item_type: `issue`
- issue_id: `ULIST-DEFERRED-01`
- status: `deferred`（使用者指定暫時擱置）
- decision_date: `2026-11-03`
- source: 使用者指示「目前這三組暫時擱置，記錄在external/issues裡」
- baseline_commit: `0f47e060e`

## 需求與目前落差

需求：每校至少一個學系仍招生。

現況：目前只有院、系及學制的局部招生狀態判斷，尚無校級「所有學系皆停招」檢查。

## 擱置與恢復條件

暫停此項實作，保留未完成狀態；擱置不代表需求取消或已通過驗收。待使用者明確指示恢復後再排入工作，不因後續處理其他驗收事項而自動重啟。

恢復後的驗收方向：恢復時核對仍招生的判斷及可匯入學系範圍，補全停招、至少一系招生、缺學制與拒絕資料的案例；核對錯誤結果及學校隔離。

資料庫功能驗收僅可使用隔離容器；正式資料庫只能唯讀取得schema或必要基準。恢復時更新worklog、handoff並建立原子提交。

## 追溯

- [業務規則比對](../../core/design/ulist-cli-migration/business-rule-review-i33.md)
- [目前進度與交接](../../core/design/ulist-cli-migration/handoff.md)
