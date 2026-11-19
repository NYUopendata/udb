# 沿用 RESULT_LOG 保存回報與撤回歷史

候選改採擴充既有 QA_OPENDATA_STAT_AUDIT_RESULT_LOG，不另建回報歷史表。既有 COMMENT、AUDIT_RESULT_KEY、TRX_* 與 UNIVERSITY_KEY 已提供內容與來源；新增 RESPONSE_REVISION、APPLICABILITY_GENERATION、DATA_REVISION、EVENT_TYPE、ACTOR_ISSUER、ACTOR_SUBJECT、RECORDED_AT_UTC 補足新 API 歷史語意。新增欄位允許舊列全 NULL，不推測歷史 actor 或版次。

原 UK 為 AUDIT_RESULT_KEY、AUDIT_RESULT_SERIAL_KEY、QA_OPENDATA_STAT_KEY、ERROR_ID。新 API 必須在同交易鎖住目前狀態並分配不衝突的舊 serial，再追加事件；不能只用新 response revision 替代舊 UK。新增 filtered UK 保證 FORM、學校、適用世代及 response revision 唯一。沒有實體 FK，新 API 須在同交易驗證 FORM 與學校範圍。舊 Repository 預設 ACTIVE=Y；新歷史讀取須直接以精確校表範圍讀取所有事件，包含撤回紀錄。

固定隔離庫驗證舊式 INSERT 省略新欄仍成功、新回報及撤回保留原備註、重複 response revision 被 UK 拒絕；DDL 與合成資料 rollback 後 v5 指紋恢復。檢查結果見 checks.json。這證明可表示歷史與舊寫入欄位相容，不代表所有 EF6 路徑或正式 HTTP 驗收。

剩餘門檻：限制新 API 歷史只有追加、確認舊清理作業不刪此 LOG、新舊 writers 的 serial 分配、完整 Unicode 備註長度映射、帶資料升版與核章交易接線。舊站目前 RESULT 讀取不過濾 ACTIVE 的問題仍存在，不能因 LOG 可用就宣稱撤回後舊 UI 等價。現行資料庫未寫入；WI-06 保持 PARTIAL。
