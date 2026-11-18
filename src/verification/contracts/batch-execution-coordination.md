# 逐筆授權協調與儲存故障對帳

WI-09-0006，消費[逐筆同交易核心](batch-item-transaction.md)與[目前授權／安全結果投影](batch-respond-application.md)。提供明確呼叫的 BatchExecutionService 及具對帳行為的 IBatchItemRunner；沒有新增背景排程、HTTP 或正式身分接合。

## 每筆交付執行器前的目前權限

執行前與完整帳本讀取後，皆驗目前 BatchRespondReportChecks 精確校期能力，且限唯一相符學校的 School 角色。僅原受理 issuer／subject 能執行原請求；同主體的新 legacy key 可用於新回報稽核，但不改寫原受理作者。

依原 index 處理 Pending 項。每筆交付執行器前再次驗 parent 能力與該筆精確 RespondReportCheck 能力；前者撤銷或不可用時停止後續處理，已提交項保留；後者拒絕／不可用則保存該筆 Denied／AccessUnavailable。每筆期程、版本、適用性與核章歷史仍在既有 SQL 交易內重驗。授權資料沒有保存 bearer token，也不以最初受理權限取代執行時查詢。

已成功／失敗項跳過；持久化 Running 項保持未知，不重試，但其他合法 Pending 項可處理。未完項存在時回 Pending，不能宣稱全部完成。revision 衝突、帳本損毀、整體停止或執行結果未知時停止本次協調，不自動重送命令。已知最後一筆提交後，不用晚到取消或撤權抹去已確認結果。

協調層檢查執行器回傳的完整快照、原主體／請求、revision、指定 index 終態及其他項不變。結果只使用既有安全投影，不帶出原始備註、身分、attempt 或內部帳本。單純受理、目前進度與歷史成功結果仍各有其意義。

## 儲存故障對帳的證據

原 IBatchItemExecutor.ExecuteAsync 保留單次原子操作與原錯誤傳遞。新增 RunAsync 在已進入命令、且有已驗證的原始 Pending 帳本快照時，才可能進行一次故障對帳；不會重新呼叫回報命令。

本輪可辨識 SQL 儲存故障碼為命令逾時（-2）、deadlock（1205）、鎖逾時（1222）、空間／記錄不足（1101、1105、9002）、節流（40501）、使用者定義儲存拒絕（50000），以及 SQL 嚴重度 20 以上。分類只決定是否嘗試對帳，**錯誤碼本身不證明回滾**。未知錯誤、內部完整性錯誤與取消不改成 StorageRolledBack。

對帳發生在原交易／連線作用域離開後，重新開啟受控連線與交易，取得同校期排他鎖，讀取並驗證完整帳本：

| 觀察 | 結果 |
|---|---|
| 原請求、主體或完整帳本不一致 | JournalCorrupt，停止，不覆寫 |
| 該筆已有合法終態 | 回原終態，保留提交；不再寫入、不改成失敗 |
| 持久化 Running | OutcomeUnknown，停止該筆重試 |
| 修訂已變 | VersionConflict，停止本次處理，不用舊證據寫入 |
| 全部持久化快照與原快照相同、仍 Pending、修訂相同 | 此次原子命令未提交；同時持有校期排他鎖，舊 writer 已無法存活在此邊界內，才保存 StorageRolledBack |

最後一列依賴已驗證的同交易 protocol：回報／稽核／單筆 receipt 與批次終態／revision 不可能分別提交。不是因為找不到可過期的單筆 receipt，也不是直接相信 exception 或客戶端回報。對帳中的保存失敗直接傳出，不遞迴對帳、不重做命令、不宣稱已保存終態；無法重新取得鎖或完整讀取時也不能猜測結果。

這份執行期觀察僅屬於本次呼叫，不假裝是跨程序持久化的恢復證據。程序遭強制終止、網路實際斷線及舊格式持久化 Running 的接管，仍須後續專門驗證與受控恢復設計。

## 本輪驗證範圍

- 一般測試使用實際 ResourceAuthorizer、可變授權來源及 repository／runner 替身，驗證原順序、逐筆目前權限、終態跳過、未知狀態停止、取消與不合法提交結果。
- SQL 使用受控容器、合成帳號／資料與實際 Application／SQL 執行器。指定第 4 筆在稽核 INSERT trigger 拋出 SQL 50000，驗證 9 成功、1 StorageRolledBack、0 待處理，原 index=3 定位；只有 9 筆歷史／稽核／receipt，失敗筆無領域副作用。重送不重做，移除故障後以新請求僅補失敗項，原帳本仍保留原失敗。
- 四個儲存故障點、真實命令逾時與單一連線池恢復、對帳結果保存再失敗、未知 SQL 錯誤、領域寫入後取消，以及既存未知 Running 均有獨立案例。
- 實際提交後以測試 wrapper 丟棄回應，再撤回已成功表冊、建立新 service instance 續作，驗證不重新完成撤回項。這是回應遺失注入，不是真實網路中斷或程序 kill／restart。
- 第一筆完成後撤銷下一筆權限、撤銷 parent 權限或改變期程，驗證剩餘項以當前條件處理，已成功項保留。

證據見 [WI-09-0006](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0006.json)。本輪可以支持指定儲存失敗 9＋1 的隔離整合證據，但未經正式入口、正式 IdentityServer／權限來源及獨立複核，不能標為整體業務 ACCEPTED。schema v9 未變、現行 DB 未存取、未 push。下一步進行真實程序終止／重啟、提交結果未知的排他恢復與標準 Operation HTTP；WI-09 保持 PARTIAL。
