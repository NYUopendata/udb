# 批次受理與結果查詢的 Application 邊界

WI-09-0004，消費[批次 SQL 受理／讀取](batch-respond-admission-sql.md)與[純恢復判定](batch-respond-recovery.md)。本輪交付 Application 服務及安全結果投影，沒有開放 HTTP、註冊正式 DI、建立背景排程或執行逐筆回報。

## 目前授權

| 用例 | 能力與精確範圍 | 時點 |
|---|---|---|
| 批次受理（包含重送） | BatchRespondReportChecks，精確 SchoolVerification parent；僅 School，且學校對照唯一並相符 | 正規化其餘輸入及存取 repository 前；非新建結果回傳前再驗 |
| GetOperation | ReadBatchOperation，從 canonical Operation name 取得精確 SchoolVerification parent | 讀取前、讀取後；不存在與不可用結果也重驗 |

目前有效帳號、主體、角色、能力、資源範圍須由同一有效 assignment 提供。單筆 Respond 權限不能替代批次 parent 權限，批次權限亦不替代之後每筆執行時的精確表冊權限。查詢不限制只有原作者，四個業務角色仍須持有明確查詢能力；School 額外要求唯一相符學校。這不是授予所有角色預設權限。

讀取等待期間撤權時，即使已讀到資料或確認不存在，也不回傳結果。新受理已知提交後不再用晚到的取消或撤權宣稱回滾；此時只回傳已驗證的受理結果。後續查詢／重送仍須目前權限。SQL 錯誤、查不到單筆 receipt 或連線中斷不能作為批次已回滾的證明。

## 輸入與結果

Application 與 SQL 共用結構正規化：canonical 同校同期 parent、非空清單、唯一表冊、Respond 操作及完整 Unicode；batch requestId 依既有 UUIDv4 規則。null comment 正規化為空字串，保留其他字元及原順序。個別 etag、資料版本、備註長度與 item requestId 的業務有效性留到逐筆處理，避免整批取代部分失敗。

新請求筆數上限仍由 SQL 在查重之後套用，不在 Application 以新上限擋掉原已受理請求。受理／重送結果必須符合原請求順序、內容、parent 與 issuer／subject；新受理還要求實際帳號鍵、初始版本及全部 Pending。重送允許同主體的帳號鍵對照已變更，保留原作者。

`BatchOperationView` 是 Application 投影，尚非公開 API DTO；後續 HTTP 必須映射到既有標準 Operation 契約。只帶名稱、parent、done、數量、原 index／名稱／狀態／安全失敗碼、歷史成功資源及作業時間／安全錯誤。原始請求、備註、作者身分、attempt、保存期限與帳本版本不輸出。

投影先驗完整帳本、原始請求、時間與狀態。Running 項仍計入 pending；整體 Failed 可保留已確認成功及未完成項。Completed 必須全部終態，但可以含個別失敗。成功資源保留當時 receipt，不重讀目前表冊覆蓋歷史；單筆重送的歷史 receipt 可早於本批建立時間。新建結果不合法時拋出內部錯誤，不聲稱已回滾；讀取／重送不合法則回 DataUnavailable。

## 驗證與界線

一般測試使用實際 ResourceAuthorizer、可變權限來源與 repository 替身；SQL 測試使用受控隔離容器、合成帳號／資料及實際 SqlBatchRespondRepository。SQL 案例驗證真實受理／重送／共享查詢、等待資料庫鎖期間撤權（存在與不存在），以及提交後取消／撤權不抹去已建立作業。它們沒有執行批次逐筆寫入。

證據見 [WI-09-0004](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0004.json)。schema v9 未變，現行 DB 未存取，未 push。正式 IdentityServer／權限來源、批次逐筆同交易提交與恢復、標準 Operation HTTP、完整 AC08／24／25 及獨立複核仍未完成；WI-09 保持 PARTIAL。下一輪接逐筆回報、稽核與結果同交易及排他 attempt，保留成功後撤回不重做的規則。
