# WI-08-0010：單筆檢核讀取測試由欄位列舉改為關鍵情境

- 修改前 Git commit：`d5ddc34909fac9db43c87d299e86a7579b29f92c`
- 修改前檔案：`src/verification/tests/IP.Verification.Api.Tests/ReportCheckReadTests.cs`
- 完整原始碼：`ReportCheckReadTests.before-scenarios.cs.txt`
- 原始 SHA-256：`0abfe110738d298eea41ee33ff765ce372bae137ebb60584ff1c85c214a001a3`
- 來源中的 `Unknown_incomplete_or_inconsistent_snapshot_is_not_current_completion` 位於原檔第 138–229 行，含 41 個 `InlineData` 參數列。快照逐 byte 對照上述 Git 版本，不參與現行編譯。

## 保留的八個關鍵情境

每案操作都是有本校讀取權的使用者讀取一張第一階段表冊；若資料彼此矛盾，結果必須是資料不可用，不能顯示完成或回傳表冊內容。

| 情境 | Given：關鍵差異 | Then：保護的業務結果 | 原參數 |
|---|---|---|---|
| 跨校資料 | 回傳的是乙校表冊 | 甲校不能讀到乙校結果 | `cross-school` |
| 階段隔離 | 甲校表冊卻綁第二階段設定 | 第二階段不能充當第一階段完成 | `second-config` |
| 分母不全 | 應有 10 筆適用資料、實得 9 筆 | 不得依不完整清單宣告完成 | `partial-members` |
| 供數版本未知 | 適用清單沒有可信來源版本 | 不能判定目前檢核對應哪版資料 | `empty-source` |
| 完成紀錄缺失 | 表冊標完成，當次回報歷史不存在 | 不得以狀態欄代替不可變回報 | `missing-history` |
| 目前指標錯置 | 完成表冊指向另一版回報 | 不得把舊回報當作目前完成 | `wrong-current-pointer` |
| 待檢與舊紀錄並存 | 表冊待檢，但仍有舊回報 | 不得把舊完成顯示為本次完成 | `pending-with-history` |
| 未知狀態 | 表冊狀態不在已定義集合 | 不得猜測為完成 | `unknown-state` |

另外，原檔中的 `Current_response_requires_matching_data_and_immutable_history` 保留完成、待檢與資料變更需重驗三種正常結果；`Known_removed_check_is_absent_from_current_work_but_history_is_preserved` 保留移除適用表冊的歷史語意；授權撤銷與資料不存在案例保持原樣。此輪僅改動一個 41 列矩陣。

## 從此矩陣移除的 33 列

以下列仍完整存在原始碼快照，並非宣稱各欄位錯誤已由別的測試逐一覆蓋。它們不再作為此用例的獨立業務情境執行；未來若產品回歸顯示某欄位有獨立且關鍵的失敗模式，須以具名情境補回。

- 表冊欄位：`missing-check`、`cross-period`、`empty-report`、`empty-data`、`empty-etag`、`zero-requirement`、`negative-response`。
- 期程與設定欄位：`missing-stage`、`second-stage`、`cross-stage-period`、`empty-stage-etag`、`inverted-window`、`missing-config`、`cross-config-period`、`wrong-config-shape`、`wrong-report`、`empty-config-etag`、`unknown-config-state`、`closed-without-time`、`open-with-close-time`、`future-close`。
- 適用清單欄位：`missing-applicability`、`cross-applicability-school`、`zero-applicability-revision`、`too-many-members`、`negative-members`、`impossible-member`、`future-applicability`。
- 回報歷史欄位：`cross-history`、`wrong-history-revision`、`empty-history-data`、`future-history`、`missing-current-pointer`。

取捨：此用例的逐欄位偵錯能力下降，保留對關鍵業務錯誤的拒絕證據。完整性防護仍由產品程式負責；綠燈回歸不能單獨證明移除的每一項欄位檢查仍有效。正式驗收與獨立複核仍未執行。
