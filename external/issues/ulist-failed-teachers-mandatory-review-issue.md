# 一覽表：無法匯入教師一律送檢

## Metadata

- item_type: `issue`
- issue_id: `ULIST-DEFERRED-03`
- status: `deferred`（使用者指定暫時擱置）
- decision_date: `2026-11-03`
- source: 使用者指示「目前這三組暫時擱置，記錄在external/issues裡」
- baseline_commit: `0f47e060e`

## 需求與目前落差

需求：無法匯入的教師視同新資料，一律提供檢核，不因與前期專長相同而排除。

現況：WRONG教師仍套用前期專長差異條件；未存入WRONG的拒絕來源不在比較查詢集合，缺有效學校關聯或QC容量超限也尚未完整處理。I36新增的HTML拒絕來源亦屬待處理範圍。

## 擱置與恢復條件

暫停此項實作，保留未完成狀態；擱置不代表需求取消或已通過驗收。待使用者明確指示恢復後再排入工作，不因後續處理其他驗收事項而自動重啟。

恢復後的驗收方向：恢復時盤點所有失敗來源，確認如何保留與輸出無有效關聯、容量超限及未存入WRONG者；驗證與前期相同者仍送檢、來源不漏列及重送不重複。

資料庫功能驗收僅可使用隔離容器；正式資料庫只能唯讀取得schema或必要基準。恢復時更新worklog、handoff並建立原子提交。

## 追溯

- [業務規則比對](../../core/design/ulist-cli-migration/business-rule-review-i33.md)
- [目前進度與交接](../../core/design/ulist-cli-migration/handoff.md)
