# CSharpRule ReadValue 效能候選對照

## 對前輪判讀的修正

前輪 `WI-18-0005.md` 只對照 research 的 PS-010 互相遞迴案例，未讀到當時不在 research 目前 checkout 的 `external/issues/2026-11-18-csharp-rule-analyzer-readvalue-build-timeout.md`。該 issue 記載 AgentRuntime 載入 CSharpRule 4.0.0 後建置逾 600 秒、內建分析器對照約 10.43 秒；獨立 compiler 10 秒取樣顯示 `RuleEvaluator.ReadValue` inclusive 74.7%、exclusive 45.2%，來源 Hash inclusive 1.02%。因此前輪把來源雜湊列為優先熱點的推論不受該取樣支持。本次 UDB 與 research 是**同類建置延遲與相同 ReadValue 實作機制的強烈候選**；兩個消費端的版本與來源不同，仍不冒稱已取得同一最小重現或研究專案正式修復。

## 隔離候選

在 `/tmp` 從 research 發佈來源提交 `e8bf71166a19ca30e6b883bb58a514204055290e` 擷取 CSharpRule 4.0.2 Analyzer、Contracts 與既有三層測試。只對 `RuleEvaluator.ReadValue` 加入單次 facts 清單的弱參照索引：以 `(OperationId, FactId)` 找候選，預先記錄同 SourceKey 的 revision 衝突；保留來源、revision、值域與唯一值的後續檢查。完整候選差異見 `RuleEvaluator.ReadValue.indexed.patch`（SHA-256 `0b2475343edfd850d773dff1f9e3731560c238818786359b1a249d7acf90d703`）。**此 patch 尚未提交或發佈於 research，也未加入 UDB 正式建置。**

| UDB 對照 | CSharpRule 4.0.2 原組件 | 暫存索引候選 | 目前可支持的判斷 |
| --- | --- | --- | --- |
| Infrastructure，停用共用編譯，完整重建 | 45 秒受限執行仍未完成 | 17.47 秒，結束並回報 113 筆 CSR 診斷 | ReadValue 改動足以解除此份來源的 45 秒延遲；原組件沒有完整診斷可逐筆比對。 |
| Application，同來源完整重建 | 32.63 秒，11 筆 CSR | 4.26 秒，11 筆 CSR | 逐筆比較檔名、行列、代碼及訊息一致。 |
| API，同來源 Compile | 45 秒受限執行仍未完成 | 8.00 秒，15 筆 CSR | 與前輪原版 API 既有 15 筆診斷逐筆一致；本次原版逾時，無同次完整輸出。 |

research 三層既有測試使用隔離候選執行：Unit 100/100、Functional 25/25、Integration 15/15 通過。UDB 暫時載入候選後已移除 `Directory.Build.targets`；一般組件重跑 1806/1806 通過。原始對照 log 收在 `probe-logs.tar.gz`（SHA-256 `4518f1bcc396da85a6ad52640a0185842ff75a9f1a876d80b8bdd7f82794c27a`）。

## 尚缺證據與接續

既有 140 筆規則測試及兩個消費端的診斷比對不足以證明所有非法來源／revision 組合都語意等價；需在 research 加入大 facts 與衝突來源代表案例，固定原版／候選輸入，比對完整 assessment 與診斷。Infrastructure 的原版尚未取得結束結果，亦不能把候選的 113 筆當成原版已證的同一組。研究專案需自行審查、修正、發版並保留量測；UDB 之後才引用經驗證的正式組件，接續修正 CSR 診斷及 CTR 測試問題。未為了通過建置停用、降級或豁免分析器。
