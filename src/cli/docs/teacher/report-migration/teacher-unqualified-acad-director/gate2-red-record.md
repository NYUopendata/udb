# 教12 Gate 2 前處理與 Behavior RED

狀態：前處理通過；可編譯 stub 與 **21 案 assertion RED v3** 已取得，**待主 agent 審查，尚未 fill**。依 [Gate 1 鎖定契約](contract-candidate.md)與 [Expected Graph](expected-graph.md)。先前 13 案 RED 證據保留，已由 v3 取代；v2 草案曾因測試字串編譯錯誤 build exit 1，屬無效 RED，修正後才產生 v3。

兩份核定平面原件經共用 Python 實跑，11＋12 列各自產出 normalized XLSX、轉換報告與 manifest。原件與產物按八欄逐格字面化比對：技職 96 格、高教 104 格，差異 0；來源 SHA 與 manifest 相同，兩份報告 `success=true`。證據見 [正規化審查](evidence/gate2-normalization-review.json)、[產物索引](evidence/gate2-normalization-artifacts.json)及各來源 `normalization-*.manifest.json`／`normalization-*.validation-report.json`。XLSX 產物留在索引所列本機 `/tmp/udb-teacher12-gate2/`，非正式資料寫入。

同一份 v3 source snapshot 的 build exit 0、0 error；discovery exit 0，列出全部 21 個預期 theory cases；test process exit 1，TRX 為 21 executed／21 failed／0 passed／0 skipped／0 aborted／0 error。21 案均在合約行為 assertion 失敗，無編譯、依賴、discovery、testhost 或環境失敗。完整命令、stdout／stderr、process exit、TRX、四個 source SHA 與逐案審查見 `evidence/gate2-red-v3-build-*`、`gate2-red-v3-discovery-*`、`gate2-red-v3-test-*`、[v3 來源 SHA](evidence/gate2-red-v3-source-hashes.json)、[v3 逐案審查](evidence/gate2-red-v3-review.json)、[v3 TRX](evidence/teacher12-gate2-red-v3.trx)。舊 13 案資料位於不含 `v3` 的同名證據檔；無效 v2 僅有 build log／exit。

預期案例涵蓋兩來源及錯 SHA、三類主管轉碼與固定 raw、空備註、未知類別、來源內及跨來源重鍵、非 114 年、無效校碼、空單位、同值忽略既存 `ACTIVE=Y`、非空備註異值、`NULL` 與空字串異值、issue 原八格及列號，以及 CLI 接收兩份約定產物和拒絕原始 `.xls`／缺 manifest／錯 manifest schema；CLI 內部 artifact 邊界另驗 manifest 來源列映射與平面產物 SHA 不符時拒絕。`T12_RED_C01` 的 dummy manifest 只驗 command 參數 dispatch，**不證明 manifest 內容有效**；內容與產物 hash 由後續 importer／artifact 邊界驗證。Python 前處理成功屬前置事實，不冒充 CLI Behavior RED。填充實作須待主 agent 審查本紀錄與原始證據。
