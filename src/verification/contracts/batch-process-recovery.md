# 批次真實程序中止與重啟驗證

WI-09-0007，驗證[逐筆協調及儲存對帳](batch-execution-coordination.md)在獨立 .NET 程序遭中止後的行為。本輪增加測試入口與程序測試，未修改產品服務、資料表或正式 API。

## 測試入口與防護

[ProcessHarness](../tests/IP.Verification.ProcessHarness/Program.cs) 是測試專用 executable，由 SQL 測試 project reference 建置，再將完整輸出複製到測試輸出的 process-harness 子目錄。子程序執行實際 BatchExecutionService、SqlBatchRespondRepository 與 SqlBatchItemExecutor，沒有另一套回報實作。

入口必須有明確測試 opt-in，只接受 fixture-command-* 期程、s1 學校與指定合成身分，並保留 IsolatedSqlDatabase 的本機 endpoint／資料庫／帳號／機器識別防護。秘密透過既有受控測試 runner 的環境傳入，不放 argv、stdin JSON、stdout、證據或 repository。stdin 只帶合成作業身分、測試權限與暫停點；未知例外僅輸出安全固定訊息。

每個測試只 kill 自己以 Process.Start 建立的 PID／程序樹，並等待實際退出。finally／Dispose 清理仍存活的子程序，不能用等待逾時推論程序已結束。生命週期 artifact 分開記錄測試刻意 kill 與失敗清理 kill，避免把清理動作假充測試成功。

## 實際中止邊界

| 邊界／情境 | 證據與預期 |
|---|---|
| 領域資料已寫入、交易尚未提交 | Audit trigger 暫停 SQL；測試以 dirty read 僅觀察暫時 Running 與一筆回報，再 kill 子程序。之後完整正常讀取等待舊交易結束，確認原帳本仍 Pending、領域／稽核／receipt 與執行前相同；新程序可完成兩筆且只各寫一次 |
| 第一筆已提交、Application 尚未取得執行器結果 | 測試 wrapper 在實際 runner 完成後暫停，另一條 SQL 連線確認成功 receipt／revision，再 kill；新程序跳過成功項 |
| 已成功項被合法撤回 | 在兩次程序間執行真正 Withdraw；重啟後原 Operation 保留歷史成功，目前表冊保留撤回與原 etag，不再次完成 |
| 剩餘項權限／期程已改變 | 新程序的合成權限來源反映最新指派；個別撤權保存 Denied、parent 撤權停止後續、期限已過保存 PeriodClosed，既有成功保留 |
| 最後一筆已提交但回應尚未送出 | kill 後 Operation 已 Completed；新程序只回原終態，後續撤回不被覆寫 |
| 兩個新程序同時續作 | 剩餘項只產生一次回報／稽核，兩者可取得相同完成狀態，已撤回項不重做 |
| 預置持久化 Running | 保留未知項，不猜成功或回滾；其他合法 Pending 可完成，整體仍 Pending |
| 中止後帳本損毀 | 新程序回 DataUnavailable、停止續作，已提交領域事實保留 |

Dirty read 不參與恢復決策，只用來證明中止時確實位於未提交寫入邊界。實際恢復仍由既有正常交易讀取、校期鎖、完整帳本與 revision 防護控制。未提交測試會等待 SQL 端釋放鎖並完成回滾，不用固定 sleep 取代對帳。

## 可支持與尚不能支持的結論

測試原始碼見 [BatchProcessRecoveryTests](../tests/IP.Verification.Sql.Tests/BatchProcessRecoveryTests.cs)。同一提交記錄測試工具的 RED、完整回歸、子程序 PID／退出碼／邊界事件與建置輸出雜湊。RED 是新增測試入口尚未執行服務時的行為失敗，不宣稱既有產品服務曾出現同樣錯誤。既有範圍防護案例可在此階段先通過。

本輪驗證真正的 OS 程序中止／新程序啟動與隔離 SQL 交易結果，超過前輪單純丟棄回應的 wrapper exception。提交後暫停點仍由測試 wrapper 放在真實 runner 回傳後；不是刻意丟棄 SQL COMMIT 網路確認封包，也未涵蓋任意網路分割。未知持久化 Running 仍不接管。

子程序的權限來源為合成 fixture，沒有替代正式 IdentityServer、正式授權資料、HTTP host 啟動恢復或實際 UI。11 項新案例的證據層級為隔離程序／SQL 整合；WI-09 的正式入口與獨立驗收仍未完成，不標 ACCEPTED。

完整證據見 [WI-09-0007](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0007.json)。schema v9 與規格雜湊不變，現行 DB 未存取，未 push。下一步接批次與標準 Operation HTTP／實際 host 的受理及恢復邊界，繼續保留正式來源與獨立複核門檻。
