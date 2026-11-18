# WI-09 HTTP host 跨程序中斷恢復

本輪補上 [執行 host](batch-execution-host.md) 的真實 OS 程序邊界。產品 Program、Controller、Application、帳本探索及 SQL 執行器不改；[HttpProcessHarness](../tests/IP.Verification.HttpProcessHarness/Program.cs) 是測試專用 executable，使用現有 Microsoft.AspNetCore.Mvc.Testing 10.0.13 啟動產品 Program，並明示使用 Kestrel 的 IPv4 loopback 動態埠。父測試以一般 HttpClient 經 TCP 呼叫實際路由，不使用 TestServer 訊息轉送或直接呼叫 Controller。

## 範圍與防護

入口只接受明示測試 opt-in、fixture-command-* 期程、s1 學校與合成主體；存取前仍須通過 IsolatedSqlDatabase 的 endpoint／資料庫／帳號／機器識別防護。測試入口與 fixture 身分 adapter 均位於 tests，不提供正式部署或產品繞過權限的開關。

父程序持有一次性 RSA 私鑰，在記憶體產生合成 JWT；子程序只取得公開金鑰及合成 issuer／subject／key。產品 bearer 驗證實際執行，active-session、目前 actor resolver 及資源 grant 仍是 fixture。SQL 秘密僅經既有 guarded runner 的繼承環境傳入；argv、stdin fixture、stdout、生命週期 artifact 與 repository 不保存秘密或 bearer。

事件通道只輸出固定 kind 與有限的操作名稱／index／分類／loopback 位址；一般產品日誌在此測試入口停用，以免污染事件通道。父程序只 kill 自己建立的 PID／程序樹，等待實際退出。成功停止、刻意 kill、異常清理 kill 與拒絕啟動分開記錄；測試完成須無遺留子程序或故障 trigger。

## 證明的中斷邊界

| 情境 | 實際觀察與恢復判準 |
|---|---|
| 受理交易已提交，HTTP 回應尚未形成 | wrapper 在真實 admission repository 返回後暫停；以獨立 SQL 連線確認帳本 Pending。此 fixture resolver 暫回 Unavailable，避免搶先執行。kill 後父端 HTTP 連線失敗；新 host 從帳本完成工作，以原 requestId 重送取得原 Operation、沒有重複寫入 |
| HTTP 已受理，第一筆領域寫入尚未提交 | SQL audit trigger 暫停；dirty read 僅觀察暫態 Running 與歷史寫入後 kill。正常帳本讀取等待 SQL 交易結束，確認 Pending 與領域原狀，再讓新 HTTP host 完成兩筆各一次 |
| 第一筆已提交，Application 尚未取得 runner 結果 | wrapper 暫停點在真實 runner 提交並釋放交易後；獨立 SQL 確認成功與 revision，再 kill。兩次程序間以實際單筆 repository 合法 Withdraw；新 host 不重做該成功項，目前撤回狀態與 etag 保留 |
| 重啟時權限／期限或主體 key 已變 | 新程序合成來源分別撤銷逐筆／parent grant、換成同主體新 key，或 SQL 期程已截止。未處理項重新驗證；個別 Denied／PeriodClosed 留逐筆結果，parent 撤權保留 Pending，新 key 成為新成功的實際作者 |
| 最後一筆提交後 kill | 正常讀取已是 Completed；撤回後新 host 的 HTTP Get／原批重送皆回歷史完成結果，不再寫入 |
| 兩個獨立 HTTP host 同時恢復 | 兩個不同 PID／動態埠都啟動後才釋放測試校期鎖；兩端 HTTP 都能讀到完成，剩餘項僅一筆領域歷史／稽核，先前撤回仍保留 |
| 目前 actor 停用或來源暫時不可用 | 已受理工作保留 Pending，不寫領域結果；停止此 host，新 host 能取得 Current 後才完成 |

原始碼見 [BatchHttpProcessRecoveryTests](../tests/IP.Verification.Sql.Tests/BatchHttpProcessRecoveryTests.cs)。RED 來自尚未啟動產品 host 的測試入口骨架；其意義是測試工具尚未交付，不是宣稱既有產品功能有相同缺陷。完整一般與 SQL 回歸、PID／退出碼／事件、複製輸出組件雜湊、schema 與清理結果記於 [WI-09-0011 證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0011.json)。

## 驗收界線

這是實際產品 HTTP host 的 OS kill／新程序啟動及 SQL 持久恢復，補足前輪同程序 WebApplicationFactory 停止／重建的限制。[既有直接 Application 子程序測試](batch-process-recovery.md) 與前輪 host 生命週期證據仍保留，各自有不同範圍。

提交後 wrapper 暫停是已知位置的故障注入；本輪未在網路層丟棄 SQL COMMIT 確認封包，不宣稱任意網路分割皆驗證。核章後完整整合、正式 IdentityServer／resolver／grant、真實業務資料與獨立複核仍 NOT_RUN。隔離程序驗證通過不等於 WI-09 ACCEPTED，不以擴大隔離測試取代外部缺口。schema v9、產品原始碼與已核定規格不變，現行資料庫未存取。
