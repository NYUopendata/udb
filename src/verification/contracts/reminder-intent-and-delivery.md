# 催辦原因與派送狀態（WI-15 子成果）

## 已可判定的第一階段原因

從已授權、同一學校期別的完整進度快照判斷待辦：仍有表冊未檢核為 `OutstandingChecks`；全部表冊已檢核但尚未上傳核章為 `AwaitingSignature`；已核章或該校無適用表冊為 `Skipped`。快照缺漏、資源不是學校第一階段進度、完成數或核章狀態自相矛盾時為 `Unavailable`，不能建立可寄送意圖。判斷結果帶學校資源、進度版本及剩餘表冊數；正式建立請求時必須再確認版本與授權，避免狀態變更後寄出過期內容。

第二階段由作業小組檢核，沒有學校核章義務；不得沿用第一階段的欠核章催辦。期程是否允許提出及多久可再催，待 Q07 核定，這個分類本身不授權寄送。

## 派送狀態的意義

| 狀態 | 可支持的事實 |
| --- | --- |
| `Queued` | 通知意圖已入列，尚無派送嘗試；不表示郵件服務接受。 |
| `Skipped` | 無待辦，記錄略過；不建立派送嘗試。 |
| `Dispatching` | 已記錄一次具識別碼與開始時間的嘗試，結果未定。 |
| `Accepted` | 郵件服務明確回覆接受，記錄接受時間；不承諾收件者讀到。 |
| `Failed` | 郵件服務明確拒絕或可確定未接受，記錄錯誤與結束時間。 |
| `Unknown` | 派送後失聯或結果不明，保留嘗試識別碼與錯誤；不能冒稱未寄出。 |

模型只允許 `Queued → Dispatching → Accepted／Failed／Unknown`。`Accepted`、`Failed`、`Unknown` 都不自行轉回 `Queued`；重試需先核對既有結果並依 Q07 核定政策另建受控流程。通知請求、內容／收件快照、嘗試及接受結果應持久化並可查，通知次數不能當作送達次數。

隔離 SQL 第 14 版已建立 `ReminderRequest` 與 `ReminderAttempt` 的候選持久結構。前者保存請求識別、操作者、學校期別、進度版本、原因、待檢核數，以及入列時的收件與內容快照；`Skipped` 不帶收件或內容。後者逐次保存嘗試識別、次序、開始與結束時間、接受時間、錯誤及供應者回執。資料庫約束拒絕沒有快照的 `Queued`、將 `Unknown` 偽裝成已接受、重複次序，以及同一請求同時有兩個進行中嘗試。完整收件解析、`Queued` 請求寫入及派送器仍未實作，隔離資料庫中的合成列不代表可以寄送。

候選 `CreateReminder` 應用服務現僅處理 `Skipped`：先檢查指定學校期別的明確管理 grant，讀取完整且新鮮的第一階段進度；若無待辦，再於同一 SQL 交易重讀並比對整份進度版本，寫入請求及稽核。相同操作者、學校及 `requestId` 重送取得原結果，不重複寫入。沒有管理 grant 的學校角色即使提出同名操作也被拒絕。作業小組／系統管理者的 grant 是隔離候選對應，正式角色授權仍須由 IdentityServer 權限來源核對。尚有缺表或欠核章時回報政策待定，不建立 `Queued`，也不建立派送嘗試。

`POST /v1/{parent=verificationPeriods/*/schoolVerifications/*}/reminders?requestId={uuid}` 已接入此 `Skipped` 候選流程；目前只接受空 JSON 物件，成功回傳 `Skipped` 資源，相同請求可重送取得同一資源。若仍有待辦，回傳 `REMINDER_POLICY_PENDING`，不建立請求或派送嘗試。待 Q07 核定收件與內容政策後，才擴充可寫欄位及待辦入列行為；此 HTTP 路由並不表示已開放寄送。

候選 `ReadReminder` 僅接受 `schoolVerifications/{school}/reminders/{id}` 正規名稱，先核對對該校的明確作業小組／系統管理者 grant，再以單一 SQL 一致快照讀取請求及全部嘗試，回傳前重新核對授權。學校與資料提供者不能讀；查詢不建立嘗試、不寄信。結果保留 `Skipped`、`Queued`、`Dispatching`、`Accepted`、`Failed`、`Unknown` 各自語意與原始嘗試紀錄，若資料互相矛盾或快照格式不正確則回報資料不可用。`GET /v1/{name=verificationPeriods/*/schoolVerifications/*/reminders/*}` 已接入相同授權與隔離持久層；收件與內容快照可能含個資，正式 IdentityServer grant 映射尚未接通，合成 HTTP 查詢不代表正式授權已驗收。

`GET /v1/{parent=verificationPeriods/*/schoolVerifications/*}/reminders` 沿用相同管理者校級 grant，依建立時間及識別碼由新到舊分頁。每頁於同一資料庫交易讀取請求與嘗試；token綁定操作者、學校、排序及到期時間，後續頁仍重新驗權。最初頁的上界排除其後新建的催辦，但既有催辦的派送狀態可在跨頁期間改變；本清單不承諾跨請求的絕對狀態快照。目前只接受空filter與預設`createTime desc`排序，其他filter及排序回無效請求。

## 驗證邊界與未決事項

已交付純進度分類、單次派送結果狀態模型、隔離 SQL 表結構及 `Skipped` 的候選持久化流程。合成測試驗證缺表、只缺核章、已完成、資料不一致、郵件接受／失敗／未知、資料庫約束、授權拒絕、重送不重複寫入及版本變更拒絕。沒有解析真實收件人、寄送郵件、觸及正式資料或完成 AC12。

- Q07：校級／表冊窗口、CC、節流、重試及期程外催辦政策尚未核定。
- X05：已定位 Notification v2 靜態契約與隔離 sink 操作方式；Verification 尚未完成實際介接、身分認證、故障／恢復演練，未驗證本服務的 SMTP 接受或斷線。

## Notification v2 回應判讀準備（WI-15-0008）

已查到相鄰 `notification` 專案的 `OpenDataVerificationReminder` v2 契約與本機隔離 sink 操作文件，並新增純回應判讀 `NotificationV2SubmissionResult`。這**沒有啟動派送**，也未確認 Verification 服務能取得 Notification 所需的 Administrator JWT；X05 仍須做隔離 sink 的實際介接、認證與故障演練。

| 收到的結果 | Verification 判讀 | 可保存的追蹤資料 |
| --- | --- | --- |
| 200 且 `status=submitted`、類型／requestId／messageId／帶時區時間完整 | `Accepted`，只表示 SMTP 接受 | 供應者 requestId、Message-ID、提交時間 |
| ProblemDetails 明確 `submissionState=notAttempted`，HTTP 與本文狀態一致 | `Failed`，可確認此嘗試未提交 | 安全錯誤碼、traceId |
| `submissionState=unknown` | `Unknown`，不可直接重試 | 安全錯誤碼、traceId、可取得的 Message-ID |
| 連線中斷、空本文、格式不符或聲稱成功卻缺收據 | `Unknown`，不可把沒有回應解釋為未寄 | 本地嘗試 ID 待持久化 |

判讀輸出目前仍是純值物件，尚未接到 `ReminderDelivery` 的持久化或 `POST reminders` 的待辦入列路徑。待 Q07 的收件人、副本、節流及重試規則核定後，需先保存收件與內容快照和本地嘗試 ID，再由受控派送者呼叫 Notification；`Unknown` 的再次派送必須先以 Message-ID／紀錄對帳。此準備不代表 AC12 通過。

來源基準：`../notification` 提交 `95085a688b8953e15cf186613f3b9ec73f418e48`；`core/design/mail-refactor/openapi.json` SHA-256 `ef6be182b07011fa63571daef1f8f6945527d505cd56eeef3c154069e7d7b2c1`、`Applications/Contract/Mail/V2/MailHttpResponse.cs` SHA-256 `1d455def596df363f667de5e046aa44d181d31fcfe50e38823bbb9d181f9e93c`。只讀查證，未修改相鄰專案。

## 回執與追蹤欄位對齊（WI-15-0009）

前向 SQL migration 017 將 `ReminderAttempt.ProviderReceiptId` 從 256 擴至 Notification v2 Message-ID 契約的 320 字元，並增加可空的 `ProviderRequestId`、`ProviderTraceId`。既有欄位及 migration 014 的雜湊不重寫；既有嘗試資料保留。`GET/LIST reminders` 的 attempt 項目新增同名的 requestId／traceId 欄位，未知派送若已有 Message-ID，也會提供它供人工對帳。這些值是追蹤資訊，不能據此推定到信或閱讀。

此輪只補可保存與可查結構，沒有建立 `Queued` 意圖或派送嘗試的正式寫入流程。資料庫隔離案例使用合成嘗試列，驗證 300 字元 Message-ID 與 traceId 可讀回；不代表實際 Notification 呼叫。Q07 和 X05 的實際介接門檻仍在。

## 已存在嘗試的結果落盤（WI-15-0010）

`SqlReminderAttemptResultJournal` 只接受已存在且 `DISPATCHING` 的 `Queued` 嘗試，在序列化 SQL 交易中鎖定請求與嘗試，將 Notification v2 判讀結果記為 `ACCEPTED`、`FAILED` 或 `UNKNOWN`，同時保存可取得的 Message-ID、requestId、traceId。錯誤的 reminder／attempt 配對不寫入；已終結的嘗試不可由後續回應覆寫。隔離 SQL 的兩條關鍵情境驗證未知結果不會被後來的成功回應洗成已接受，以及完整收據只更新指定嘗試。

此 journal **不建立 `Queued`、不開始嘗試、不呼叫外部服務、不處理重試**；目前也未註冊成可由 HTTP 呼叫的服務。實際派送前仍需核定 Q07、建立收件／內容快照、確認 k3s 的身分與 TLS，並把發送前的 `DISPATCHING` 寫入與結果落盤串成可恢復流程。外部路由與 client 邊界見[外部 API 路由](external-api-routing.md)。

寄信驗證只允許測試帳號與隔離 sink，不能正式寄信；未配置測試身分或測試收件白名單時不得呼叫 send。正式寄信是否及何時開放不屬於本輪授權。
- 之後需核對正式授權映射，接入已核定收件政策下的待辦請求與派送器；使用隔離 sink 驗證，再交由業務與 QA 驗收。
