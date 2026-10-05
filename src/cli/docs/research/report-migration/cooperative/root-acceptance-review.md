# 研7資料驗收獨立審查

日期：2026-10-05。root判定：OFFLINE_ACCEPTED，四關完成；正式schema與reference未驗證。

已查原始完整GREEN：.NET 1826 PASS、1既有formal-reference SKIP、0 FAIL；Python406 PASS。包括unit、functional、integration、analyzer、architecture與研7/研6控制組。Expected未變，實作後Observed零semantic error及結構漂移。

驗收receipt SHA-256 `2181d9f713f920a356a636339dc7cdb9679f71ba0326945a65bf3bf144a682b1`，位於 `src/cli/.local/research7-replay-20261005/receipt.json`。14原Excel正規化，320來源列；每輪補零261列，共581主、2324從。兩輪不重設、category1既有見證列及一次失敗後retry，最終1239主、4953從。

root獨立重讀14份原始Excel，以另一段查核程式逐筆比對兩輪640來源主列及其四明細，核category2、investment0、year/id/key/count/feedback與明細分類/數值；28批六個數值合計皆與第一關獨立來源audit相符。已核107檔execution lock全部雜湊未變、14來源雜湊不變。直接唯讀連線14359核實即時主從全欄內容與final snapshots相同，7組reference與保存結果一致。查核摘要 `/tmp/research7-root-final-audit.json`。

獨立閱讀verifier確認SQL oracle直接重讀原始Excel與reference snapshot，不取JSON輸出作SQL預期。五種schema錯誤被拒絕且復原；14 JSON逐欄/筆數/數值合計及DB前後不變；兩輪每批保留舊列、核identity步進、主從單批時間、所有欄位及四種employee合計。

root另直接比較rollback-before、rollback-failed與rollback-cleanup：兩表全列及reference完全相同。CHECK547發生於從表，主identity3587→3815證明已嘗試主bulk；identity消耗不回滾是SQL identity語意，不冒稱序號無缺口。移除故障後retry通過；SYS_SEQ不變。

隔離container `8c85e2bb20acaf2fb99fe90b800ae91d05608eff81bb0fe077224615f2da3298`，endpoint `127.0.0.1:14359`，DB `IPWEB_RESEARCH7_20261005` 保留。此次是實Excel→真SQL Server、模擬reference與明示identity/CP950 schema overlay的離線驗收。formalReference=NOT_RUN、formalSchema=NOT_VERIFIED，不能升格正式全環境驗收。共用TargetSchemaMismatch訊息仍沿既有「研6」文案，錯誤碼及兩表規則正確，本輪未改共享runtime。
