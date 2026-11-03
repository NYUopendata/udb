# Behavior RED 原始證據

本目錄的 [behavior-red-logs-trx.tar.gz](behavior-red-logs-trx.tar.gz) 收錄教4-1 九批 RED 的原始 build、discovery、test 完整合併 stdout/stderr log 及 TRX，共 36 檔。壓縮檔 SHA-256：`575136da4f264fdbf4e85f180fd0742b57de54314c499b4166a40c3a6197565e`。

成員路徑：`<batch>/{build,discovery,test}.log`、`<batch>/results.trx`；batch 為 `red`、`provenance-red`、`reference-red`、`shape-red`、`transaction-red`、`table-red`、`manifest-red`、`reader-red`、`json-red`。各檔 SHA、測試結果和當時 source/test SHA 見[精簡索引](../red-evidence.json)。

證據只含原始 log/TRX，不含來源 Excel 或資料庫內容。交付時九批檔案全部存在，封裝後逐成員 SHA 與原檔核對相符。

[final-verification.tar.gz](final-verification.tar.gz) 是 **2026-10-08 初版實作時** 的 build／CLI UnitTests／Python／scoped GREEN 證據，SHA-256：`48f5df29f6e6693b495eeb600e4f4b1f039eb1fc84b92734d5b229f51cbea556`；當時 CLI UnitTests 1,340 passed。後續 key 切換修正與隔離驗收不由此檔證明。

**本輪最終回歸**見 [final-regression-logs-trx.tar.gz](final-regression-logs-trx.tar.gz)：build 0 warning／0 error，CLI UnitTests 1,341 passed，Python 285 passed／28 subtests passed；完整命令、exit code、封包及各成員 SHA 見[驗收 facts](../acceptance-facts.json)。[remediation-22-cases-logs-trx.tar.gz](remediation-22-cases-logs-trx.tar.gz) 封存最終版 22 案各自的 build、discovery、RED、GREEN log／TRX；歷史 table 測試[原檔](historical-table-test.cs.txt)已由當時 agent 紀錄精確還原，其 45 欄 bulk 要求已由正式 identity schema 裁定取代。補救分類與歷史時序限制見[COE 審查](../coe-review.md)。
