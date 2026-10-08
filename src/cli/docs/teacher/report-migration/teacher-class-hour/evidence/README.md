# Behavior RED 原始證據

本目錄的 [behavior-red-logs-trx.tar.gz](behavior-red-logs-trx.tar.gz) 收錄教4-1 九批 RED 的原始 build、discovery、test 完整合併 stdout/stderr log 及 TRX，共 36 檔。壓縮檔 SHA-256：`575136da4f264fdbf4e85f180fd0742b57de54314c499b4166a40c3a6197565e`。

成員路徑：`<batch>/{build,discovery,test}.log`、`<batch>/results.trx`；batch 為 `red`、`provenance-red`、`reference-red`、`shape-red`、`transaction-red`、`table-red`、`manifest-red`、`reader-red`、`json-red`。各檔 SHA、測試結果和當時 source/test SHA 見[精簡索引](../red-evidence.json)。

證據只含原始 log/TRX，不含來源 Excel 或資料庫內容。交付時九批檔案全部存在，封裝後逐成員 SHA 與原檔核對相符。

[final-verification.tar.gz](final-verification.tar.gz) 收錄最終 build log、完整 CLI UnitTests log/TRX、完整 Python 測試 log，以及教4-1 scoped GREEN TRX；SHA-256：`48f5df29f6e6693b495eeb600e4f4b1f039eb1fc84b92734d5b229f51cbea556`。最終 build 0 warning／0 error，CLI UnitTests 1,340 passed，Python 285 passed／28 subtests passed。
