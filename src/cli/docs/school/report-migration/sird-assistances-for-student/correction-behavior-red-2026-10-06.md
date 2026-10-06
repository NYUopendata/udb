# 校10／11 修訂 Behavior RED

本次修訂以 `27cec777254b5c3dba975a91710c0d22bc7e9d71` 為基線；先保存 baseline slice 與舊測試實體及 SHA，再新增 request 可選 profile／manifest 欄位、normalizer 可選 year／semester 骨架。未先填充行為。

最終有效來源為 evidence archive 中 `locked-red/`：solution build exit 0，Unit／Functional discovery exit 0；Unit 43 及 Functional 13，共 56 個預期行為均為 xUnit assertion RED，另 1 個真實有效 manifest 正控制 GREEN；Python 14 failure、0 error。命令、完整 log、TRX、逐 test ID 審核、實體 source snapshot 與 SHA 一併保留。

`verified-red/` 為上一版 55 個 RED，尚未加入 CodePage 檢核；`final-red/` 曾因 Unit project 無 NPOI 參照而編譯失敗，不能視為 RED。該 fixture 改採 Functional project 既有 TestWorkbookFactory 後，才取得有效 `verified-red/` 與最終 `locked-red/`。所有失敗記錄保留，沒有用舊組件執行結果替代成功 build。

既有 2026-10-06 歷史補救 RED 不重寫，不宣稱原始 test-first。這次新增 RED 僅證明已核准修訂的缺口；完整來源及 SQL 交易語意另由資料驗收證明。
