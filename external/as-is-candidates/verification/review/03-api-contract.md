# Verification API 契約審查稿

status: proposed / pending-review；L4操作與L5 HTTP表達分列。依 M10 使用 Google API Design Guide／AIP；這不要求改用 Google 登入、Google Cloud 或 gRPC。既有 IdentityServer 保留。已依[M11–M15](decisions-2026-11-17.md)補入截止期限、禁止代校回報、全校核章門檻與兩階段隔離；資源設計仍為提案。本文件取代前版 API 路由提案；尚非已發布 OpenAPI 或已實作 API。

## 設計依據

最新[M16/M17](decisions-withdrawal-and-batch.md)已確認撤回及部分成功；本稿同步新增Withdraw操作，並以標準Operation承載批次逐筆結果，取代前版同步整批原子提案。

下列為2026-11-17查閱的官方來源。資源模型及數值限制為本專案提案，不是Google指定的業務模型。

| 指引 | 本稿採用方式 |
|---|---|
| [Google API Design Guide](https://docs.cloud.google.com/apis/design)、[AIP-121](https://google.aip.dev/121) | 先定資源與關係，再定標準方法；API不鏡像資料表或MVC Action；非singleton資源提供Get/List |
| [AIP-122](https://google.aip.dev/122) | 資源有穩定name，集合用複數名詞；name不含host與版本；資源參照使用name |
| [AIP-133](https://google.aip.dev/133)、[AIP-134](https://google.aip.dev/134)、[AIP-161](https://google.aip.dev/161) | POST collection建立、PATCH resource更新；Create body是資源本身，Update使用updateMask；回傳資源，不包自訂success |
| [AIP-136](https://google.aip.dev/136) | 標準方法不足以表達的狀態操作用POST `:verb`；純讀取custom method用GET |
| [AIP-154](https://google.aip.dev/154) | 使用etag處理舊版本寫入；不符回ABORTED；本案並行敏感操作要求etag |
| [AIP-155](https://google.aip.dev/155) | 可選requestId置於請求，非資源；有提供時保證保存期間內重送不重複生效 |
| [AIP-158](https://google.aip.dev/158) | List從第一版就分頁：pageSize/pageToken/nextPageToken；token不是授權 |
| [AIP-193](https://google.aip.dev/193) | 標準錯誤、ErrorInfo；REST error.code是HTTP碼，status是canonical名稱；權限檢查先於存在性 |
| [AIP-151](https://google.aip.dev/151)、[AIP-193部分錯誤](https://google.aip.dev/193#partial-errors) | 部分成功批次採標準google.longrunning.Operation，逐筆失敗放metadata並使用google.rpc.Status；受理成功不等於每筆成功 |
| [AIP-203](https://google.aip.dev/203) | 區分required、immutable、input-only、output-only；輸入output-only值由伺服器忽略，不能成為權威狀態 |

## L4：共通邊界規則

1. caller必須經驗證；每次操作驗證能力、學校、期別、表冊或核章所有權。subject、稽核操作者、完成狀態、實體路徑都不能由客戶端冒填。
2. 第一階段單筆、批次與管理入口依BR01–BR16適用規則共用驗證；管理者只能解鎖，不提供代校回報或代校完成入口。回報學校從資源name解析後再驗權，不能由可任意覆寫的body決定。第二階段內部檢核使用獨立能力及資源，不能以管理者代校填寫方式實現。
3. 涉及修改的操作驗證當前狀態及etag；回報另驗dataRevision；核章另驗summaryEtag及signatureRequirementRevision。重送成功請求先按冪等紀錄辨識，不因原etag已過期而重做或誤判，但每次仍先驗權。
4. 主資料、回報歷史、核章要求、稽核與持久通知意圖需一致提交；不可出現主資料已更新但回應稱未處理、無法追查的狀態。外部檔案及郵件另有補償與狀態查詢。
5. 原始資料由外部資料單位處理。本API不接受學校直接PATCH來源數字，也不將問題備註設為「未完成」。
6. 解鎖當下原核章立即失效，未修改也須重新核章；期限跟隨合法調整後的第一階段作業期程結束時間；不提供提前重新鎖定。截止前校方重傳不鎖定；修改或撤回檢核時目前核章立即失效。學校修改命令必須在執行時檢查期程，不能只靠到期清理排程；到期尚未完成者保留未完成原因，不清掉已完成表冊。
7. 第一階段總表取得／下載及核章上傳都驗證有適用表冊且全校全部完成；零適用免核章，不以空集合建立核章義務。第二階段不建立學校核章要求；校方不能存取內部檢核入口。檢核完成與實際發布是不同邊界，本API不因完成或到期自動發布。
8. 依BR15截止前允許修改或撤回，保留歷史、撤回稽核與版本；若目前有核章，同一交易使其失效。依BR16批次逐筆提交，單筆失敗不回滾其他成功項；此規則不擴大到核章多檔提交或來源異動事件。

### 資源及欄位

簡寫僅為閱讀：`P=verificationPeriods/{period}`；`S=P/schoolVerifications/{school}`；`C=S/reportChecks/{check}`；`T=P/stages/{stage}`（stage為first或second）；`I=P/stages/second/internalChecks/{check}`。S/C及其核章資源固定為第一階段，拒絕綁定Second的ReportConfig；I固定為第二階段，兩者不共用完成結果。實際resource name必須展開，不使用P/S/C/T/I字面值。

所有資源提供`name`；有可變內容者輸出`etag`（不透明、含引號字串）、`updateTime`；資源時間用RFC3339含時區。ID不使用校名、帳號或可變年度標題；對舊鍵的映射由adapter保存。外部name不含`/v1/`。

| 資源／name | 主要欄位與責任 | 建立／修改者 |
|---|---|---|
| VerificationPeriod：P | `displayName, academicYear, semester`取自主檔；唯讀期別參照，期程在VerificationStage | 期別由主檔供應，不改共用學年度主檔 |
| VerificationStage：T | `openTime, closeTime, scheduledPublicationTime`為階段政策；`audience, requiresSignature, state, publicationReadiness, etag`輸出；First為SCHOOL／true，Second為INTERNAL／false | 管理者維護期程；第一階段公開日已確認，第二階段公開排程來源待X08；完成／到期不等於已發布 |
| ReportConfig：P/reportConfigs/{config} | `report`報表目錄參照、`section`、`displayOrder`、`state`、`etag`；report/section建立後不可改歸屬 | 管理者建立及更新顯示設定；First/Second各自適用，不把Second指派給學校檢核 |
| SchoolVerification：S | `school`主檔參照、`totalCount, completedCount, pendingCount, signatureState, signatureRequirementRevision, allowedActions, etag`；均輸出 | 系統依適用集合投影；無任意進度CRUD |
| ReportCheck：C | `reportConfig, section, dataRevision, responseRevision, state, currentResponse, allowedActions, etag`；均輸出 | 系統建置第一階段適用項目；回報透過Respond；period＋school＋report的第一階段有效作業唯一 |
| InternalCheck：I | `reportConfig, target, dataRevision, state, completedBy, completeTime, comment, etag`；均輸出；target的粒度待X08確認 | 系統依第二階段內部任務建置；Complete操作記錄內部人員自己的檢核，不要求核章；不開放校方 |
| CheckResponse：C/responses/{response} | `comment, dataRevision, responseRevision, actor, createTime`；代表一次成功回報的不可變歷史 | Respond產生；Get/List唯讀。currentResponse只是目前有效歷史的參照 |
| VerificationSummary：S/summary | singleton；`school, period, signatureRequirementRevision, entries, etag, generatedTime`；entries含第一階段表冊、資料／回報版本及問題備註 | 全校負責表冊全部完成才可取得及下載；etag對內容快照，generatedTime不應讓相同內容每次失效 |
| SignatureSubmission：S/signatureSubmissions/{submission} | `signatureRequirementRevision`必填且immutable；`summaryEtag`必填input-only；`files`必填整組；`actor, createTime, state`輸出；state包含CURRENT、SUPERSEDED及缺檔失效狀態，確切wire值待契約檢查 | 成功Create以新完整組取代目前有效證據，截止前可再次Create；歷史提交不原地覆寫；刪除目前組內任一檔即不再完成 |
| SignatureAttachmentDeletion：S/signatureSubmissions/{submission}/attachments/{attachment} | `name, deletionId, fileSizeBytes, fileSha256, state, contentState, deleteTime, contentDeleteTime, actor`輸出；state=DELETED；contentState=DELETED或PENDING，後者不輸出contentDeleteTime | 單檔刪除後核章立即失效；PENDING代表內容尚待清理，重送同一刪除操作或背景對帳可完成清理；不得表示內容已清除 |
| UnlockGrant：S/unlockGrants/{grant} | `scope`為REPORT_CHECK或SCHOOL_PERIOD；前者必填`reportCheck`；`reason`必填；`expireTime`由第一階段期程結束時間推導並輸出；`state, actor, createTime, etag`輸出 | 管理者Create，立即使原核章失效；不能自行給期限，expireTime跟隨合法期程調整；再次上傳不鎖定，grant不得放大原授權範圍；不提供提前重新鎖定／撤銷，見[Q03裁定](decisions-admin-unlock.md) |
| SourceChange：P/sourceChanges/{change} | `sourceSystem, sourceBatchId, affectedChecks[]`必填；每筆含reportCheck、previousDataRevision、dataRevision；`appliedTime, state`輸出 | 可信供數主體Create；成功時異動配對已套用；Get/List限管理及可信來源 |
| Reminder：S/reminders/{reminder} | `notificationType`可選，候選預設ALL_OUTSTANDING；`reason, outstandingChecks, recipientSnapshot, state, attempts, acceptedTime, lastError`輸出 | 管理者Create；建立時持久化通知意圖，state=QUEUED或SKIPPED；後續DISPATCHING/ACCEPTED/FAILED/UNKNOWN |
| ReportPackage：P/reportPackages/{package} | `school`或管理者跨校範圍、`format, dataRevision, createTime, checksum, availability`；均輸出 | 外部產檔服務提供；Verification驗權及下載；X04未確認前不可聲稱期別包已可用 |
| 標準Operation：S/operations/{operation} | `name, metadata, done`及終態`response`或`error`；使用google.longrunning.Operation，不自定另一個長作業封裝 | BatchRespond產生；依標準Operations服務查詢。metadata保留各筆狀態與失敗；name不構成授權 |

`files[]`提案為有界嵌入值，不是獨立可修改附件資源：`displayName, contentType`必填；`content`為建立時必填input-only bytes，在JSON為base64；回傳`attachmentId, sizeBytes, sha256`及前述名稱／型態，不回傳content或磁碟路徑。此小檔傳輸方案待K03/Q05，正式上限按解碼後bytes與整體HTTP payload分別限制；大檔不以無限base64承載。

`comment`可空，候選上限200個Unicode字元，保留問題內容，不以文字是否為「已檢核」推導完成。此上限沿用舊UI意圖，資料庫相容層仍須檢查實際編碼長度，不能靜默截斷。欄位只包含已定義的檢核語意，不直接曝光ERROR_ID、TRX_*或HAVE_FILE供外部寫入。

### 操作輸入／輸出與不變式

| 操作 | 輸入／輸出 | 前置、失敗與副作用 |
|---|---|---|
| List／Get資源 | parent或name＋分頁／有限filter → 指定資源／清單 | 僅授權範圍；不存在與無權限分開；不靠未核定View的第一筆決定期別 |
| UpdateVerificationStage | 資源含name、etag，updateMask限openTime/closeTime/scheduledPublicationTime → VerificationStage | 管理能力；不改主檔或階段參與者／核章要求；時間順序、進行中調整及發布來源待Q01/X08 |
| Create／UpdateReportConfig | report、section、displayOrder；修改含etag/updateMask → ReportConfig | 管理能力；report必須來自已知目錄；已建立階段歸屬不可換；同一期不同階段分開識別，舊重複資料待X01 |
| CloseReportConfig | name、etag、reason、requestId → ReportConfig | 管理能力；允許截止前關閉該表冊作業範圍並停止後續檢核操作，即使仍有學校未完成；保留未完成及已完成事實，不補核章、不發布、不刪歷史；重開與期程調整仍待Q01 |
| RespondReportCheck | name、etag、dataRevision、comment、requestId → ReportCheck | 可操作＋目前版本；新增歷史、更新當前結果及進度；截止前即使曾核章仍可修改，若目前有核章則同步使其失效；見BR01–BR08 |
| WithdrawReportCheck | name=C、etag、requestId → ReportCheck | 作業期間、校方有操作權且目前已完成；改PENDING、解除目前有效回報參照，保留原歷史與撤回稽核，遞增版本並使總表及目前核章失效；不改來源dataRevision |
| BatchRespondReportChecks | parent=S、requests[]（每筆name/etag/dataRevision/comment，可附requestId）、requestId → google.longrunning.Operation | 同校同期、1–100筆提案、name不重複；每筆驗權及前置條件並獨立提交；成功保留，失敗透過metadata逐筆回報；詳細語意見下節 |
| GetVerificationSummary | name=S/summary → VerificationSummary | 第一階段有適用表冊且全校全部完成；未完成回FAILED_PRECONDITION；零適用免核章，不產生核章待辦，總表操作以SIGNATURE_NOT_APPLICABLE拒絕 |
| DownloadVerificationSummary | name=S/summary、etag → 可列印核章總表bytes | 同Get門檻，下載時重新驗全校完成及版本；不能用已取得的過期連結繞過；格式待Q06。這是待核章總表，不是下載已上傳的證據檔 |
| CompleteInternalCheck | name=I、etag、dataRevision、comment、requestId → InternalCheck | 內部檢核能力、第二階段可操作及當前版本；寫入內部結果與稽核；全部內部任務完成時結束準備公開，不產生學校核章要求 |
| CreateSignatureSubmission | parent=S、signatureSubmission、requestId → SignatureSubmission | 有適用表冊且全部完成、當前summaryEtag／要求版本及檔案符合；截止前可多次提交完整組，成功後新組成為目前有效核章；不得只成功一檔就標整組成功 |
| DeleteSignatureAttachment | name=S/signatureSubmissions/{submission}/attachments/{attachment}、requestId → 更新後的核章狀態 | 校方具權限且截止前可刪目前組內單檔；缺任一必要檔即使整組失效，進度退回未完成；刪除內容，只保留檔案摘要與刪除紀錄。外部清理失敗須可對帳重試，不回報已清理 |
| DownloadSignatureSubmission | name、attachmentId → 已授權檔案bytes | 權限及保留政策適用歷史檔；不存在回NOT_FOUND，metadata存在但實體不可讀回可追蹤失敗；不改鎖定 |
| CreateUnlockGrant | parent=S、unlockGrant、requestId → UnlockGrant | 管理能力、原因、合法範圍、當前schoolVerificationEtag（請求參數）；期程未結束；當下原核章立即失效並產生新要求，保留表冊完成；期限跟隨合法調整後的期程結束時間 |
| CreateSourceChange | parent=P、sourceChange、requestId → SourceChange | 可信來源；配對均屬P且版本鏈連續；sourceSystem+sourceBatchId唯一；同批不同內容拒絕；成功時精準重開與核章失效已提交 |
| CreateReminder | parent=S、通知類型、requestId → Reminder | 管理能力；從同一進度計算未完成原因；收件人解析按Q07，不接受任意收件地址；持久入列成功不代表寄送成功 |
| DownloadReportPackage | name → 檔案bytes | 校級包只允許對應校／具跨校能力者；完整跨校包需獨立能力；授權與資料版本先核對 |
| PreviewReportCheck | name、dataRevision → PreviewReportCheckResponse | 取得對應版本的表冊內容及統計說明參照；報表資料shape與說明缺漏回應待X04；不得任意轉發客戶端URL |

Q03已確認不提供RevokeUnlockGrant、刪除解鎖紀錄或管理者提前重新鎖定；再次上傳成功不停止截止前合法修改，期程截止仍停止修改。期程調整的操作資格／重開政策仍由Q01另行界定。

管理者代校填寫已由M14禁止；截止前撤回透過Withdraw明確狀態轉移。單檔刪除透過專用核章附件操作，稽核與目前證據狀態同交易，不以通用DELETE刪歷史。M17核定部分成功的批次完成，不包含批次撤回。

## 即時進度與 UI 操作的契約補充（M18–M20）

依[UI 對照](06-ui-and-progress.md)，List/GetSchoolVerification 應涵蓋所選期別全部授權適用學校，包含尚無回報者。SchoolVerification 增補候選 output-only 欄位 `progressState`（NOT_STARTED／IN_PROGRESS／COMPLETED／NOT_REQUIRED）、`statusReasons`、`snapshotTime` 與 `freshness`；數字及核章狀態必須由同一一致性口徑計算。UI 將狀態映成紅／黃／綠，不傳入顏色要求後端改完成狀態。有適用表冊且核章未滿足時，即使 completedCount=totalCount 仍回 IN_PROGRESS。零適用顯示「無需檢核」，不列紅／黃／綠且免核章；候選progressState為NOT_REQUIRED、signatureState為NOT_APPLICABLE。資料異常不偽裝業務三色；wire欄位及異常表達方式仍於K09審查。

即時包含操作後取得已提交狀態及其他帳號異動的畫面自動更新；推播／輪詢、快取失效、跨頁一致性與可量測延遲依 K09/X09 核定。metadata 時間必須說明資料實際觀測時點，不能以查詢回應時間掩蓋過期投影。未核定且未量測前，不宣稱零延遲或全校快照一致性已達成。

「正確無誤（快速檢核）」是 RespondReportCheck 的便捷操作，送出本次空問題備註並依共同規則建立回報；不能跳過 etag、dataRevision、權限、期程、鎖定、冪等或稽核，也不能覆寫既有歷史。「完成檢核（多選多筆）」使用既有 BatchRespond；UI 明確傳送選取項目及逐筆版本，不將全選解釋為伺服器所有資料。

CreateReportConfig 明確對應本期表冊建立；First／Second 不能因畫面共用而混用學校結果。Second 的快速檢核對應 CompleteInternalCheck；內部多選完成需獨立的批次契約（K10），候選操作名 BatchCompleteInternalChecks，parent 為第二階段，輸入為明確內部任務及各自版本。是否沿用逐筆部分成功／Operation、上限與重試語意須於 WI-14 審查；目前不將 First 的 batch API 或 M17 自動擴張成已核定 Second 契約。

管理者「作業完成」對應 CloseReportConfig，僅關閉作業設定。已確認允許提前關閉，未完成紀錄仍保留為未完成（見[Q01裁定](decisions-progress-and-close.md)）；UI 的多選完成檢核不能被綁到 Close。第一階段核章上傳成功即滿足目前完成條件，截止前仍可重傳、刪檔或修改檢核；不增加校方 CompleteSchoolVerification 命令。Second 內部完成仍依 BR14 準備公開。

## L5：HTTP 映射

所有路由前置`/v1/`。以下模板依AIP的`name`／`parent`綁定表示，`*`代表單一ID，不是客戶端可傳入的萬用字元。一般Create／Get／Update／custom同步成功回200，List回資源集合與nextPageToken。

| 方法 | HTTP模板 | body／query |
|---|---|---|
| List/GetVerificationPeriod | GET `/v1/verificationPeriods`；GET `/v1/{name=verificationPeriods/*}` | List共通query |
| List/GetVerificationStage | GET `/v1/{parent=verificationPeriods/*}/stages`；GET `/v1/{name=verificationPeriods/*/stages/*}` | List共通query；依參與權限僅回可讀階段 |
| UpdateVerificationStage | PATCH `/v1/{verificationStage.name=verificationPeriods/*/stages/*}` | body=VerificationStage；query=updateMask；管理能力 |
| List/GetInternalCheck | GET `/v1/{parent=verificationPeriods/*/stages/second}/internalChecks`；GET `/v1/{name=verificationPeriods/*/stages/second/internalChecks/*}` | 第二階段內部能力；學校不得存取 |
| CompleteInternalCheck | POST `/v1/{name=verificationPeriods/*/stages/second/internalChecks/*}:complete` | body={etag,dataRevision,comment,requestId} |
| List/Get/CreateReportConfig | GET/POST `/v1/{parent=verificationPeriods/*}/reportConfigs`；GET `/v1/{name=verificationPeriods/*/reportConfigs/*}` | POST body=ReportConfig；requestId為query |
| UpdateReportConfig | PATCH `/v1/{reportConfig.name=verificationPeriods/*/reportConfigs/*}` | body=ReportConfig；query=updateMask |
| CloseReportConfig | POST `/v1/{name=verificationPeriods/*/reportConfigs/*}:close` | body={etag,reason,requestId} |
| List/GetSchoolVerification | GET `/v1/{parent=verificationPeriods/*}/schoolVerifications`；GET `/v1/{name=verificationPeriods/*/schoolVerifications/*}` | List共通query |
| List/GetReportCheck | GET `/v1/{parent=verificationPeriods/*/schoolVerifications/*}/reportChecks`；GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/reportChecks/*}` | List共通query |
| RespondReportCheck | POST `/v1/{name=verificationPeriods/*/schoolVerifications/*/reportChecks/*}:respond` | body={etag,dataRevision,comment,requestId} |
| WithdrawReportCheck | POST `/v1/{name=verificationPeriods/*/schoolVerifications/*/reportChecks/*}:withdraw` | body={etag,requestId}；回提交後ReportCheck |
| BatchRespondReportChecks | POST `/v1/{parent=verificationPeriods/*/schoolVerifications/*}/reportChecks:batchRespond` | body={requests,requestId}；200回標準Operation，不代表全部完成 |
| GetOperation／ListOperations | GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/operations/*}`；GET `/v1/{name=verificationPeriods/*/schoolVerifications/*}/operations` | 使用標準Operations服務及其List參數；每次驗校級及作業查詢權限；Cancel/Delete/Wait若未提供則按標準回UNIMPLEMENTED |
| List/GetCheckResponse | GET `/v1/{parent=verificationPeriods/*/schoolVerifications/*/reportChecks/*}/responses`；GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/reportChecks/*/responses/*}` | 唯讀歷史；List共通query |
| GetVerificationSummary | GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/summary}` | 無body |
| DownloadVerificationSummary | GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/summary}:download` | query=etag；成功為可列印檔案bytes；先驗全校全部表冊完成 |
| List/Get/CreateSignatureSubmission | GET/POST `/v1/{parent=verificationPeriods/*/schoolVerifications/*}/signatureSubmissions`；GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/signatureSubmissions/*}` | POST body=SignatureSubmission；requestId為query |
| DownloadSignatureSubmission | GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/signatureSubmissions/*}:download` | query=attachmentId；成功body為二進位media，失敗為JSON error |
| DeleteSignatureAttachment | DELETE `/v1/{name=verificationPeriods/*/schoolVerifications/*/signatureSubmissions/*/attachments/*}` | 必填v4 UUID requestId為query；僅目前核章組及截止前可首次刪除；內容已清理回200與DELETED，待清理回202與PENDING；重送原請求回原刪除紀錄，清理完成後回200 |
| List/Get/CreateUnlockGrant | GET/POST `/v1/{parent=verificationPeriods/*/schoolVerifications/*}/unlockGrants`；GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/unlockGrants/*}` | POST body=UnlockGrant；query=requestId,schoolVerificationEtag |
| List/Get/CreateSourceChange | GET/POST `/v1/{parent=verificationPeriods/*}/sourceChanges`；GET `/v1/{name=verificationPeriods/*/sourceChanges/*}` | POST body=SourceChange；requestId為query；限可信來源／管理者 |
| List/Get/CreateReminder | GET/POST `/v1/{parent=verificationPeriods/*/schoolVerifications/*}/reminders`；GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/reminders/*}` | POST body=Reminder可輸入欄位；requestId為query |
| List/GetReportPackage | GET `/v1/{parent=verificationPeriods/*}/reportPackages`；GET `/v1/{name=verificationPeriods/*/reportPackages/*}` | List共通query |
| DownloadReportPackage | GET `/v1/{name=verificationPeriods/*/reportPackages/*}:download` | 無body；成功media、失敗JSON |
| PreviewReportCheck | GET `/v1/{name=verificationPeriods/*/schoolVerifications/*/reportChecks/*}:preview` | query=dataRevision；回PreviewReportCheckResponse；shape待X04 |

標準Create的body不再額外包`signatureSubmission`等同名層；parent在URL，requestId在query。Custom method的路徑name由URL綁定，其餘請求欄位進body（讀取操作進query）。單筆變更成功回同一資源schema，不混入MVC redirect target。

核章提交回應的`state`表示該次交易判定時校期的目前證據是否指向該提交且要求版本相符：`CURRENT`或`SUPERSEDED`；它本身不代替檔案完整性與校級進度驗證。同一requestId重送保留原提交的name與檔案摘要，但須重新讀取目前指標判定`state`；若其後有重傳、檢核修改、解鎖、來源異動或刪檔，舊請求不得回報`CURRENT`或恢復完成。跨請求競爭時，client仍應重新讀取校級進度取得最新狀態。

### 分頁、篩選與更新

- List共同參數：pageSize可選，預設50、最大200（專案提案）；0視同預設，負值INVALID_ARGUMENT，超過最大值截至最大值。回覆使用資源複數欄位，如`reportChecks`，加`nextPageToken`；token為空才表示結束。
- pageToken不透明、綁parent／filter／orderBy及查詢範圍；下一頁除pageSize外條件須一致，且重新驗權。錯誤或到期token回INVALID_ARGUMENT，不默默重回第一頁。
- 第一版filter僅提供各資源白名單欄位（school、section、state、reportConfig），用等值及AND；orderBy限定既定欄位。ReportCheck預設群組順序、表冊順序、name；SchoolVerification預設學校統計代碼、name。來源變動時的跨頁快照機制待X01量測，不宣稱絕對一致快照。
- updateMask用相對於資源的JSON欄位名逗號清單，支援已列可更新欄位及AIP-134要求的`*`完整替換。省略mask時依body中已填非空值欄位推導；明確空mask視為不變更；清空欄位須明列於mask。`*`替換全部可變設定，遺漏值按欄位預設／清除規則處理，必填或不允許的清除回INVALID_ARGUMENT；不能清掉不可變歸屬或伺服器狀態。未知欄位拒絕；output-only欄位及mask項按AIP-203忽略，由伺服器重新計算；提供immutable欄位時相同可接受，不同拒絕。建議client逐欄指定，避免未來新增欄位被完整替換清除。
- 驗權失敗回PERMISSION_DENIED，即使目標不存在；具備目標範圍權限後才回NOT_FOUND。不得洩漏別校資源詳細資料。

### 冪等與並行

requestId為可選UUIDv4；建議client對所有Create與會變更狀態的custom method提供。去重鍵包含受驗證主體、操作、parent／name、requestId；同鍵同語意payload返回原成功結果，不重寫、重寄或新增核章輪次；同鍵不同payload回INVALID_ARGUMENT／REQUEST_ID_REUSED。保存24小時為K04候選，並須回應文件明示到期風險；Google並未指定24小時。

即使未提供requestId，來源批次唯一性、當前回報版本及有效核章指標仍保護領域完整性；同一核章要求版本可有多次不同的完整提交，不能以要求版本唯一約束阻擋合法重傳。一般非冪等命令不承諾無限安全重送。來源去重的sourceSystem+sourceBatchId須獨立長期保存，不能隨24小時冪等快取消失。

etag不符回ABORTED（409），缺少必需etag回INVALID_ARGUMENT（400）。資料版本已變、作業鎖定、尚未完成等是FAILED_PRECONDITION，不混成一般500。撤回新請求作用於非COMPLETED項目回FAILED_PRECONDITION／CHECK_NOT_COMPLETED；相同requestId的成功重送仍依去重回原結果，不再次扣減完成數。

### 批次部分成功與Operation契約

依M17與AIP-193，以長作業模式呈現部分結果；即使很快完成，回應形狀仍為Operation。受理後client透過GetOperation取得metadata與終態，不把HTTP 200或done=true當成全數表冊完成。

- **受理前整體拒絕**：無有效身分、無parent學校權限、非校方代填、空清單、超過上限、重複目標、跨parent或無法解析的結構。回一般HTTP error，尚未執行任何表冊。
- **受理後逐筆判定**：單筆無表冊權限、找不到目標、欄位不符、etag衝突、資料異動、鎖定、到期或儲存失敗，只失敗該筆；其他有效項目繼續。每筆提交時重新判斷權限、期程與版本，不能只在入列時檢查。已確認單筆儲存結果不確定時，先對帳再重試，不能猜為失敗後重寫。
- **metadata型別**：`BatchRespondReportChecksMetadata`，包含parent、totalCount、succeededCount、failedCount、pendingCount、items及failedRequests。items以原始請求0起算index記name及PENDING/RUNNING/SUCCEEDED/FAILED；failedRequests以index映射`google.rpc.Status`，不洩漏無權限目標的內部資訊。Status.code使用canonical數字（例如PERMISSION_DENIED=7），與HTTP外層error.code=403有別。
- **正常終態**：done=true、response為`BatchRespondReportChecksResponse`，含successfulResults（每筆index及提交後ReportCheck）；失敗保留於metadata。全數逐筆失敗也可正常結束且成功數為0；succeededCount+failedCount=totalCount、pendingCount=0。結束只表示各筆已處理，不表示全校通過核章門檻。
- **作業級故障**：若整個處理器無法完成，Operation.error記標準Status，metadata仍保留已確認成功／失敗及未完成項目，不假裝全部回滾或全部失敗。重啟先用逐筆持久紀錄確認是否已提交，再處理未完成項目；對未知狀態不可直接要求使用者重送全部。
- **去重及補做**：同batch requestId、同payload返回同一Operation，包括原失敗結果，不重新執行。伺服器以operation＋index持久去重，成功資料／稽核／該筆結果同交易；如有item requestId，也與單筆Respond共用去重。補做僅取已確認失敗項目，重新讀取當前版本並以新請求識別送出；成功項不再提交，避免覆蓋後續撤回或修改。
- **保存與授權**：作業及逐筆結果至少保存至執行完成且涵蓋requestId保證期限，具體歷史保留依維運政策。只記受驗證主體及必要執行context，不保存原始token；執行及查詢持續受伺服器資源權限限制。

撤回、批次回報及核章上傳都必須更新／驗證相同校期進度與總表版本。批次部分成功後只按成功項計數；撤回某成功項後，原Operation仍記當時成功，現在的ReportCheck則以最新狀態為準。

### 錯誤契約

HTTP JSON外層`error`包含`code`（HTTP整數）、`status`（canonical名稱）、`message`（供開發者的英文說明）、`details[]`。必含`google.rpc.ErrorInfo`，其中`domain`由部署前固定的本服務網域命名、`reason`為穩定機器碼；中文顯示放`LocalizedMessage`（zh-TW）；欄位錯誤用`BadRequest.fieldViolations`，前置條件用`PreconditionFailure`，安全的追蹤識別可放`RequestInfo`。不要把DB例外、磁碟路徑、token或其他校資料寫入message／metadata。

| HTTP／canonical | ErrorInfo.reason例 | 語意與客戶端行為 |
|---|---|---|
| 400 INVALID_ARGUMENT | INVALID_FIELD、REQUEST_ID_REUSED、ETAG_REQUIRED | 修正請求後重送；欄位錯誤指出可安全揭露的field |
| 401 UNAUTHENTICATED | ACCESS_TOKEN_INVALID | 缺少／無效access token；由既有登入接合處理 |
| 403 PERMISSION_DENIED | SCHOOL_ACCESS_DENIED、REPORT_ACCESS_DENIED、ADMIN_REQUIRED、INTERNAL_REVIEW_REQUIRED、SCHOOL_PROXY_RESPONSE_FORBIDDEN | 校方拒絕第二階段內部入口；管理者禁止代校回報；不存在也不揭露 |
| 404 NOT_FOUND | RESOURCE_NOT_FOUND | 已授權範圍內資源不存在 |
| 409 ALREADY_EXISTS | SOURCE_BATCH_EXISTS、REPORT_CONFIG_EXISTS | 不同請求撞唯一識別；同requestId成功重送另按去重回應 |
| 409 ABORTED | ETAG_MISMATCH | 重新讀取、合併後用新版本送出，不能盲目重試覆蓋 |
| 400 FAILED_PRECONDITION | CHECK_LOCKED、CHECK_NOT_COMPLETED、CHECKS_INCOMPLETE、DATA_REVISION_CHANGED、SUMMARY_OUTDATED、PERIOD_CLOSED、UNLOCK_EXPIRED、SIGNATURE_NOT_APPLICABLE | 未完成項目不能撤回；未完成全校第一階段表冊不能下載核章總表；到期解鎖不再允許修改；第二階段與第一階段零適用均不要求核章，拒絕不適用的核章操作 |
| 400 INVALID_ARGUMENT | FILE_TYPE_INVALID、FILE_SIZE_INVALID、FILE_COUNT_INVALID | 核定的單次請求檔案規格不符；不提交任何核章狀態 |
| 429 RESOURCE_EXHAUSTED | REQUEST_RATE_LIMITED、STORAGE_QUOTA_EXCEEDED | 依RetryInfo重試或解除配額；不等同檔案格式／大小驗證 |
| 503 UNAVAILABLE | STORAGE_UNAVAILABLE、REPORT_SOURCE_UNAVAILABLE | 可按冪等規則重試；不要假報上傳成功 |
| 500 INTERNAL | PERSISTENCE_FAILED | 零部分領域提交或有可追溯補償狀態；回追蹤識別，內部細節留系統紀錄 |

本案採用[google.rpc.Code的HTTP映射](https://github.com/googleapis/googleapis/blob/master/google/rpc/code.proto)，FAILED_PRECONDITION在HTTP為400；前版泛稱409的業務衝突不再沿用。非同步通知的派送失敗是Reminder.lastError（標準Status結構），不把已成功建立的資源查詢改成HTTP失敗。

## 契約完成度

已具資源、操作、HTTP模板、錯誤、輸入／輸出、並行與一致性提案；Q01–Q08、X02–X05仍可能調整欄位及方法。尚未宣稱Google全量AIP lint通過：未生成proto、OpenAPI、media實際傳輸契約與正式IdentityServer security scheme。下載media是HTTP二進位回應，未指定Google下載協定；部署host、權限實名、錯誤domain與可接受token設定需由既有服務環境確認。
