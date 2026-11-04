# RUN 執行協調契約 v1（W06c1）

依 D07、D08 與 AC06／AC15。使用同資料庫、同 RUN_ID 的 SQL Session application lock；不同 RUN 可並行。此鎖不取代 prepare 的短期保存鎖。

- 只接受存在且 schemaVersion=1 的 RUN。取得鎖不等待；已被持有即回 RunBusy，不猜舊程序已停止、不強奪鎖。
- 專用連線停用 pooling、自動重連、ambient transaction enlistment 及 MARS；持鎖期間沒有 SQL 長交易，也不持有案件列鎖。
- 每次新派工前必須 CheckAsync，查驗原連線／session 身分、RUN 版本及 Exclusive 鎖仍在。背景亦定期查核。預設間隔2秒、查核timeout 5秒、本地資格有效期15秒；使用 monotonic clock，不以牆鐘回撥延長資格。
- 有效期是本地派工資格，不是 SQL 的自動到期機制；程序停頓而 SQL session 仍存活時，新程序仍不能取得鎖。恢復後過期資格不可續期，必須關閉舊連線並重新取得新物件。
- 查核逾時、斷線、身分改變、鎖不存在或過期即永久失效，取消 LostToken 並關閉連線，保留第一個穩定失效原因（釋放、過期、連線改變、所有權改變或查核失敗），不回顯連線字串。舊物件不得自動重連或復活。呼叫者在查核前已取消可直接退出；進行中查核取消採失效處理。
- Dispose 可重入並等待背景查核結束、關閉專用連線；正常釋放後下一個協調程序才能接手。失鎖通知只阻止後續派工，不把已送出的 HTTP 宣稱為未執行。
- 後續 attempt store 必須在同一所有權保護下寫 Started／結果並驗證失鎖；新協調程序看到 Started／Unknown 不得自動重送。僅有協調鎖，不代表 job 去重、HTTP 取消或費用對帳已完成。

隔離驗證：同 RUN 雙持有拒絕、不同 RUN 並行、無長交易、背景查核、取消／釋放、SQL KILL 真實失鎖、過期不可復活及新持有者接手。產品執行器與 attempt 接線另驗。

## RUN 生命週期與整體派工（W06k）

對應 D07–D09、AC06／AC15。本邊界以凍結 RUN、實際 SQL 儲存及假 HTTP 驗證；不代替 CLI 跨程序、正式費率及正式切換驗收。

| 條件 | 必要結果 |
|---|---|
| 開始執行 | Prepared 轉 Running，記首次開始時間；Partial／Failed／Cancelled 續跑保留首次時間並清除結束時間。Completed 重讀不改時間、不發 HTTP。 |
| 分類與備註派工 | 先依序處理分類，再依凍結 ResponsesWorkers 限制備註並行案例數；同案選項依序處理。single 多分類保留部分失敗且零備註 HTTP。 |
| 成功與未知結果續跑 | 成功 job 不重送；Unknown 確認綁定精確 attempt，記原因及可能重複費用。新嘗試不得覆蓋原 Unknown。 |
| 致命錯誤／取消 | 全 RUN 共用停止控制；停止新增派工，等已啟動者保存證據才結束。致命錯誤為 Failed；使用者取消為 Cancelled。 |
| 失鎖／提交不明 | 不發布最終狀態；提交不明維持專用例外並使 lease 失效，不自行重送。 |
| 判定完成 | SQL 同交易核對 RESULT 數等於凍結 expectedCount，且分類與備註皆 ok，才可 Completed；空集合可完成。未全成功而無致命錯誤為 Partial。 |
| 計數 | 案例數與完成案例數、分類 job、合法備註 job、成功 job、待證據 job 分列。待證據按各 job 最新 Started／Unknown／ArtifactPending 計；不代表未知費用筆數。 |

RUN 狀態寫入使用協調鎖所在 SQL session 與短交易；HTTP 不持有該交易。生命週期以 Prepared、Running、Completed、Partial、Failed、Cancelled 表示，不能以程式正常返回代替完成證據。

新增 RUN 狀態 COMMIT 路徑已包裝提交不明；W06l 以 Begin／Finish 各三種真實 TCP 故障驗證，見 [提交恢復契約](commit-recovery.md)。跨程序 CLI 恢復仍待驗收。
