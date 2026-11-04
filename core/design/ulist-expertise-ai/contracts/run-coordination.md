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
