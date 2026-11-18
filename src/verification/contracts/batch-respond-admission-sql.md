# 批次受理與完整帳本 SQL repository

WI-09-0003，接合 [schema v9](batch-respond-journal-sql.md)與[純恢復判定](batch-respond-recovery.md)。新增內部 IBatchRespondRepository 的受理及精確 Operation 讀取；尚未註冊到 HTTP／DI，也不執行表冊回報。操作者完整性檢查不等於目前資源授權，呼叫端之後仍須接合校方角色、校期批次能力及每筆執行時的精確表冊權限。

## 受理

BatchAdmissionPolicy 必須明確提供正整數最大筆數及正值 requestId 保證時間，沒有正式預設值。先驗可持久化的結構：canonical SchoolVerification parent、非空清單、每筆非空 Respond 命令、同校期 canonical 表冊名稱、不可重複目標及合法 batch requestId。無法無損表示成 JSON 的不完整 UTF-16 拒絕，不以替代字元悄悄改寫原始輸入。

每筆 etag、dataRevision、comment 長度或 item requestId 的業務有效性留待執行時判定；缺少／不存在的表冊也可入列，將來個別回 NOT_FOUND。null comment 依單筆快速檢核語意正規化為空字串，其餘文字、空白、原始選取順序及版本條件均保留。受理不替換成最新 etag，也不以期程關閉、核章鎖定或個別權限預先將整批拒絕；這些仍是逐筆前置條件。

使用同一 Serializable 交易，以校期排他鎖協調受理與既有校期寫入，再保存 Operation 與全部 PENDING items。提交前重新讀取完整帳本，若缺筆或無法確認內容就回 DataUnavailable，交易處置時回滾整次受理。成功提交後不因晚到的取消訊號改稱已回滾。帳本建立不更新 ReportCheck、歷史回報、核章要求版本、稽核或單筆 receipt，也不意味全校完成。

## 冪等與保留

requestKey 由固定操作名稱、issuer、subject、parent、batch requestId 的明確序列計算；payload 由正規化請求的 canonical JSON 計算 SHA-256。同一鍵同內容回同一 Operation；不同內容回 RequestIdReused，不改寫原帳本。選取順序、逐筆版本、備註及 item requestId 都是請求語意的一部分。

查找先依原始主體、校期及 requestId，再核對雜湊，避免 key 欄位損壞就另建作業。issuer 在 SQL 查詢採 binary collation，讀取後再以 ordinal 比較；不讓大小寫或 SQL 尾端空白比較改變身分語意。若同一原始範圍出現多個候選、雜湊與內容不符或出現 key 衝突，回資料不可判定，沒有自動修復或覆蓋。

legacyUserKey 保留原始操作者值；同一 issuer／subject 的有效映射改變時，重送仍回原歷史，不更新舊作者。現在帳號與權限是否有效必須由未來 Application 入口重新驗證，不能因 repository 接受原始身分就推定有權。

已保存作業先查重再套新的筆數上限，避免部署降低上限後無法查回既有批次。保證期限是最短承諾，不是自動重做時間：原帳本還在時，即使期限已過，仍回原 Operation 且不續期。此輪不刪除、釋放 key、清理舊作業或建立排程。未提供 batch requestId 則每次受理可建立新作業，不能宣稱網路重送安全。

## 完整讀取與損毀判定

ReadAsync 只接受精確 canonical Operation 名稱。讀取在同一 Serializable 交易中核對校期、Operation、項目總數及完整有序 items，並使用資料庫時間。返回內部快照供受信任用例處理，不直接作為公開 API DTO；內含原始請求與操作者資料，外層必須驗權並選取允許回傳欄位。

- RequestJson 必須符合格式 1 的 canonical 序列化，禁止未知或重複 JSON 屬性，且 parent、requestId、payload／key hash 與欄位一致。
- 實際 item 數量須等於保存的 total，逐筆必須對應原 index、名稱與狀態。成功 receipt 由既有恢復判定驗其原始命令、版本、作者及完成語意。
- 完成時間須符合建立時間、本次資料庫時間及作業完成時間；原歷史 receipt 不得晚於逐筆完成。Operation COMPLETED 必須全部逐筆已終態；FAILED 可以保留未完成項，但須有合法的內部故障分類。
- 內部作業級錯誤僅保存 Internal／Unavailable／CorruptJournal enum 物件；對外 canonical Status 與本地化映射尚未接合，不能直接序列化成另一種長作業 API。
- 任何缺筆、錯序、payload／key 不符、不合法 receipt、過早宣稱完成或錯誤格式不明都回 DataUnavailable，不回空清單或替換成目前 ReportCheck。

已確認的歷史成功與現在狀態分開。測試以真正單筆回報建立 receipt，再以測試程式放入帳本並真正撤回，證明讀取／重送不覆寫撤回；這不代表未完成的批次逐筆提交器已能做到同交易。

## 例外與驗證邊界

SQL timeout／deadlock／lock timeout／連線級錯誤沿用安全 PersistenceUnavailable，取消優先傳播；沒有內部自動重試，也不把可用性例外宣稱為確知回滾。其他 SQL 故障保留例外由安全入口處理。真正批次執行仍須原子保存領域寫入、稽核及逐筆結果，不能拿本輪的受理交易替代。

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-09-0003.json)涵蓋隔離 SQL 受理、12 個併發同請求、payload／主體範圍、到期後歷史重送、較低新上限、原始長文字、晚期寫入／缺筆故障、損毀、真正單筆撤回後歷史不重做，以及 SQL 鎖等待取消／逾時後恢復。上述故障、資料與操作者皆為合成；沒有正式 IdentityServer／授權 adapter 的證據。

下一輪須接校期批次受理與 Operation 查詢的 Application 授權，再實作逐筆提交／結果同交易及中斷對帳，最後接標準 Operation API。批次 HTTP、完整 AC08／24／25、正式來源、核章後整合、獨立複核及業務驗收仍未完成；WI-09 保持 PARTIAL。schema v9 未變，現行 DB 未存取，未 push。
