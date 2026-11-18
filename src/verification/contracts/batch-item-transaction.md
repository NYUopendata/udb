# 批次逐筆回報的 SQL 交易

WI-09-0005，接續[批次受理與 Application 邊界](batch-respond-application.md)及[帳本受理／讀取](batch-respond-admission-sql.md)。新增受信任的內部 IBatchItemExecutor，將一筆回報、稽核、可選的共用單筆 receipt、批次逐筆結果及 Operation 修訂同交易提交。沒有 HTTP、背景排程或正式來源接合。

## 執行與排他條件

輸入只有 canonical Operation 名稱、原 index、預期帳本修訂及可選的當前授權拒絕分類。原始回報命令從完整已驗證帳本取得，不接受外部替換表冊、版本或備註。操作者 issuer／subject 必須等於原始受理主體；同主體的新 legacy key 可用於新的真實回報稽核，原受理作者與歷史 receipt 不改寫。

採既有鎖定順序：First stage → First configs → 校期排他鎖 → 完整 Operation／items。校期排他鎖與 expected revision 同時保護這次執行，不以讀取時舊快照直接更新。任何完整帳本損毀都在命令前停止，不修補或重算可執行結果。

| 現況 | 行為 |
|---|---|
| 逐筆已 Succeeded／Failed | 原結果保留，回 AlreadyTerminal；不因舊 expected revision 重做 |
| 整體已停止、該筆尚未完成 | OperationStopped |
| 該筆已持久化 Running | OutcomeUnknown；本輪不接管、不推斷已回滾 |
| Pending，但 revision 不符 | VersionConflict；重新讀取，不能盲目重試舊快照 |
| Pending 且 revision 到 int64 上限 | JournalCorrupt；不溢位或自動重設 |
| Pending 且條件完整 | 只執行原 index，保留其他項 |

這個入口要求呼叫端已完成目前授權。可保存的外部拒絕只限 Denied／AccessUnavailable，不能拿任意錯誤碼宣稱 StorageRolledBack。本輪測試直接傳入受信任拒絕，尚未完成批次逐筆 Application 授權流程；前輪的 parent 受理權限不能替代每筆 Respond 權限。

## 同一交易內的變更

既有 SqlPreUploadCheckRepository 抽出不自行 commit 的內部核心，供原單筆入口與批次共用；其 Committed 回傳值在這個內部方法中表示可供外層提交，只有外層 commit 成功才能回傳給呼叫端。原單筆仍以同一交易完成所有事實，非成功結果仍回滾。

單筆欄位正規化集中於 PreUploadCheckInput，兩個流程共用 etag、UUIDv4、資料版本、200 Unicode 字元備註與撤回輸入規則。批次結構合法但個別欄位不合法時，保存該筆 InvalidRequest，不執行回報。

Pending 先在同一交易內改為含隨機 attempt 的 Running，然後呼叫共用回報核心；不預先提交 Running claim。原 item requestId 與單筆回報共用去重。回報成功或歷史 receipt 重送後，將該筆改成 Succeeded、保存原成功 receipt，並遞增 Operation revision。全部 items 終態時自動標 Completed；全部失敗也可正常完成，並不表示學校全部表冊完成。

業務前置失敗時，先回滾至命令前 savepoint，再保存 Failed 與 revision。這也會回復過期 receipt 刪除等中間副作用。原始 index、原失敗及其他成功項不變；補做須用新請求與目前版本。

提交前重新驗完整帳本及本次／其他逐筆結果，再以資料庫時間檢查期限。最後一次時間檢查包含批次 item／header 寫入造成的延遲；若新的回報跨過期限，回滾本筆全部領域／稽核／receipt 變更，另保存 PeriodClosed。歷史 receipt 重送不重新套現在期程。已知 commit 後不再以晚到取消或外層讀取失敗宣稱回滾。

## 故障、恢復及證據界線

SQL 寫入故障仍拋出；取消、逾時與不可用依既有錯誤規則傳遞，不自動重試或僅憑 exception 保存 StorageRolledBack。校期鎖與同交易 protocol 為後續排他對帳提供依據，但這一輪尚未實作「確認回滾後保存失敗並繼續剩餘項」的協調流程，也未實作提交結果未知時的恢復處置。

隔離 SQL 測試覆蓋真實逐筆成功、全部終態、完成後撤回與過期 receipt 不重做、共用單筆 receipt、個別輸入／前置／受信任拒絕、帳本／修訂／主體防護、併發一次提交、四個晚期 SQL 故障點完整回滾、批次結果寫入跨期限及取消鎖等待。故障恢復案例是在測試已核對原資料與 Pending 帳本後，以新讀取 revision 再呼叫；不是盲目自動重試。

本輪的 9 成功＋1 失敗使用真實版本衝突，證明逐筆保留及新請求補做，但**不能取代 WI-09-A01 指定的第 4 筆已確認儲存失敗**。沒有以版本衝突改寫原驗收條件。成功後撤回再呼叫驗證了帳本不重做，仍非真正程序終止／重啟驗收。

證據見 [WI-09-0005](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0005.json)。schema v9 未變，現行 DB 未存取，未 push。接續應完成明確回滾／未知提交的排他對帳與逐筆目前授權，再接標準 Operation HTTP、正式來源、AC08／24／25 與獨立複核；WI-09 維持 PARTIAL。
