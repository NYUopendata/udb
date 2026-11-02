# 校1-1 第二 agent 覆核

結論：PASS，無未解阻擋。覆核者 root，實作者 school_normalization。

- 檢閱完整 reader、共用 Python 及 oracle 差異；原表相容改為固定兩個核准 profile，CLI 不做轉置。原有業務及 SQL writer 未改。
- 24 項有效行為 RED 與 4 項控制逐結果覆核，命令、快照與 SHA 相符。schema 依賴失敗不算 RED；獨立補救 RED 已核，保留時序限制。
- 直接重讀兩份原始 Excel，不使用 normalizer、mapping 執行程式或 oracle，核對所有 3019 原列、2 JSON、4 次 SQL 與2 次重試的9個業務欄。既存列與兩次失敗回滾前後不變，結果見 original-data-review.json。
- 原 verifier 另驗17個業務／技術欄、序號及執行時間窗。SQL 僅指定本機驗收容器，原件 hash 未變。
- 直接解析最終 TRX：2999 passed、1 既有 NotExecuted；Python XML：538 testcase、0 failure／error（stdout 另28 subtests passed）。solution build及fresh Roslyn均exit0；七階段 binding符合既有契約。
- 檢查既有 functional 測試變更均對應已核准固定入口，未放寬業務斷言。校17共用 projection 回歸保留。

限制：正式 schema／reference 尚未驗，使用隔離 identity overlay 與模擬參照；NBSP及既有CP950兩相容字儲存投影維持核准差異，不宣稱逐碼位保真。僅核准114高教／技專來源。Roslyn直接呼叫檢查不是全程式效果證明；未變動的Expected契約與source annotations另行核對。

提交前須通過 staged diff whitespace 檢查；repository 無可執行 pre-commit hook。禁止 push。
