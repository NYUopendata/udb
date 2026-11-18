# 批次回報逐筆帳本與恢復判定

WI-09-0001。依 [M17 部分成功裁定](../../../external/as-is-candidates/verification/review/decisions-withdrawal-and-batch.md)、[批次 API 契約](../../../external/as-is-candidates/verification/review/03-api-contract.md)及 [WI-09 工作定義](../../../external/as-is-candidates/verification/work-items/items.json)，建立可供後續 SQL 執行器使用的純恢復判定。核章前單筆回報、撤回及持久 receipt 沿用 [WI-08 交易](pre-upload-command-persistence.md)。本輪不是批次 HTTP、SQL 持久化或中斷演練的驗收。後續 WI-09-0002 已新增 [帳本 SQL schema v9](batch-respond-journal-sql.md)，受理／執行 repository 與同交易逐筆結果仍待接合。

## 本輪資料邊界

`BatchRespondJournal` 是伺服器讀取已受理作業後的內部快照，包含格式版本、Operation 名稱、正整數帳本版本、原始受驗證操作者、原始請求順序及逐筆紀錄。它不是 client 可提交的執行許可，也不是另一種對外長作業格式。Operation 名稱限定 `verificationPeriods/{period}/schoolVerifications/{school}/operations/{operation}`，各 ID 沿用既有小寫英數／連字號規則。

每筆保留原始零起算 index、精確表冊 name、狀態、執行中的 attempt 識別，及互斥的歷史成功 receipt／穩定失敗種類。原請求的 etag、資料版本、備註與可選 requestId 保留，不能在續作時悄悄替換成目前版本；目前版本不符應成為該筆失敗。

受理前的身分、校期權限、校方角色、清單上限及結構檢查仍待接合。恢復時檢查已保存的歸屬、順序、重複目標及結構完整性；不將新部署的清單上限套到已受理作業。單筆不合法 etag／資料／備註／item requestId 仍可存在於已受理清單，待逐筆判定失敗，不能把它升級成整批結構拒絕。

## 恢復規則

| 帳本狀態／對帳證據 | 恢復結果 | 可執行範圍 |
|---|---|---|
| PENDING | 保留 PENDING | 列入必須重新驗權及業務前置的原 index |
| SUCCEEDED | 保留原始成功 receipt | 不再執行，即使目前表冊後來被撤回或資料改版 |
| FAILED | 保留原失敗 | 不在同一 Operation 自動補做；新請求另依規格補做已確認失敗項 |
| RUNNING＋已確認提交 | 計畫保存為 SUCCEEDED，保留原提交結果 | 不重做，不能用目前 GET 取代歷史結果 |
| RUNNING＋已確認逐筆失敗 | 計畫保存為 FAILED | 其他有效待處理項可繼續 |
| RUNNING＋已證明未提交且舊寫入者已被排除 | 計畫回 PENDING | 重新驗權、原版本、期程及鎖定後才可執行 |
| RUNNING＋未知／尚無對帳證據 | 保留 RUNNING，列入等待對帳 | 停止該筆重試，其他已可判定項不因此回滾 |
| 帳本或對帳證據不一致 | JournalCorrupt，不產生執行計畫 | 停止整批續作，不修改或刪除已持久化結果 |

對帳證據必須同時匹配 Operation、原 index 及 attempt；重複、錯範圍、未知 enum、不合法成功 receipt 或同時宣稱成功與失敗都拒絕。成功 receipt 必須符合原始 Respond、目標、資料版本、同一期設定、完成狀態、正回報序號、對應歷史指標、新 etag、要求版本與原身分。沿用單筆 receipt 語意，issuer／subject 相同且原帳號鍵有效即可保留歷史，不因同一身分的舊帳號鍵不同而重寫。

正常完成的計數滿足 `成功＋失敗＝total`、pending 為零；全部逐筆失敗亦可正常完成。RUNNING 尚未確認項計入 pending，不能假報 FAILED。十筆中原 index 3 已知失敗，其他九筆成功，結果必須為 9／1／0，且沒有可重做項。正常完成僅表示選取項處理完畢，不等於全校完成、核章有效或允許管理 Close。

## 儲存與競爭要求

純判定不做 IO、不取得授權、不確認真實交易、不更新帳本，也不傳回可直接執行的委派。輸出包含唯讀結果集合與 ExpectedRevision；後續 repository 必須在同一有效排他控制下核對版本並原子保存修復。不能先取得計畫、釋放控制，再無條件寫回。成功及失敗終態不得回退為待處理。

`NotCommitted` 是受信任 repository 的正面證據：舊交易已確認無效果，而且舊寫入者無法稍後提交。查不到暫時 requestId receipt、receipt 到期、等待逾時、取消、連線失敗或重啟都不單獨成立此證據。未知提交結果須保留 RUNNING；確知回滾的儲存故障才可記 StorageRolledBack。錯誤模型不接受原始 SQL 例外文字。

後續 SQL 必須讓單筆領域更新、歷史、實際操作者稽核及 operation＋index 的成功結果同交易提交；只在呼叫現有單筆 API 後另寫帳本，仍有中斷縫隙，不能滿足本契約。逐筆結果不能隨單筆冪等暫存到期就消失。保存時間使用明確政策，不自行採用候選的 24 小時或其他正式預設值。

重新執行 PENDING 項須查目前授權及期程，並使用原請求的版本條件；計畫不攜帶或保存 bearer token。成功後被撤回的表冊，Operation 保留當時成功，而目前 ReportCheck 保持撤回，兩者不可混淆。

## 驗證與剩餘交付

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0001.json)涵蓋純判定的合成帳本測試：9＋1、全數失敗、歷史成功不重做、有效對帳、未知停止該筆、損毀停止整批及原始 index／資料保留。歷史成功後撤回情境在本輪只是純模型案例，不宣稱已完成真實批次中斷與撤回競爭。既有 SQL 回歸只證明未退步，不能取代新的 SQL 持久帳本驗證。

接續交付為帳本 schema、受理／冪等、同交易逐筆結果、排他 attempt／恢復 SQL、逐筆執行的當前授權與期程檢查，再接標準 Operation 查詢及批次 HTTP。AC08／24／25、WI-09-A01／A02 的端到端驗收與獨立複核仍 NOT_RUN，WI-09 保持 PARTIAL。上游 WI-08 正式接合與核章後整合缺口持續保留。沒有新增背景排程、存取現行 DB、變更 schema 或 push。

對外仍遵循 [AIP-151](https://google.aip.dev/151) 的標準 google.longrunning.Operation 與 Operations 服務；逐筆失敗透過 metadata 的標準 Status 表達，遵循 [AIP-193](https://google.aip.dev/193)。查閱日期 2026-11-18。此處內部 enum、對帳證據及版本控制是本專案設計，不是 Google 指定的業務規則，也不是 OpenAPI 或 AIP 全量合規驗收。
