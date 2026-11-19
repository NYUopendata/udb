# 核章整組最終提交交易

WI-11-0005 當輪的內部持久入口與驗證紀錄。接續[整組保存](signature-group-storage.md)，當輪先完成第一次原生核章提交與撤回序列化；公開 HTTP、重傳與單檔刪除由後續輪次接合。[後續裁定](../../../external/as-is-candidates/verification/review/decisions-signature-replacement.md)已取代本文「上傳即鎖定」預期；以下當輪文字不得作為目前重傳與修改的拒絕依據。

## 交易的必要條件

接受已驗證操作者、校期與服務端AttemptId。先驗目前精確校期UploadSignature權限，再以同一Serializable交易取得First期程、設定、校期、全部適用表冊及當前回報。校期取得排他鎖；與核章前回報／撤回共用stage → configs → school → checks → membership → history順序，再讀已提交manifest與提交收據。

- 成員集合必須完整；不能只計操作者個人可見表冊。零適用回SignatureNotApplicable，未完成或來源已異動而尚未重驗回ChecksIncomplete。
- 核章要求版本及總表etag必須和manifest一致。總表內容校驗與原Get／Download共用同一投影，沒有第二套完成數或版本演算法。
- 使用鎖定快照的DB UTC，開始時刻包含、截止時刻不包含；提交前再取時間，慢速稽核或檔案讀取不能越過截止。
- 可信未曾提交事實必須明確為false，且歷史沒有相反證據；未知或矛盾回DataUnavailable。曾提交的校期回PostUploadPolicyRequired，保留給WI-12的有效解鎖／來源異動流程，不藉缺檔或舊附件失效推定可首次上傳。
- manifest必須屬於同一issuer/subject、校期，且完整checksum與header驗證通過。重新讀回所有實體檔案，比對實際長度與SHA-256；先前FilesVerified觀察不能取代這次校驗。

檔案讀取期限由建構組態明確提供，與請求取消連結；檔案缺少、不可讀、timeout或內容損壞均不提交核章。SQL或未知提供者錯誤不偽裝成功；請求取消傳遞至呼叫端。

## 一次提交的成果

一次SQL交易新增不可變SignatureSubmission收據、SchoolSignatureEvidence原生證據、更新校期的CurrentSignatureEvidenceId及HasSubmittedSignature=true，並寫CreateSignatureSubmission稽核。收據保留服務端submission識別、AttemptId、要求版本、總表etag、完整manifest hash、實際操作者、DB UTC時間與提交後校期etag。檔案metadata沿用原不可變manifest，不讓上傳caller重新指定路徑或檔案識別。

證據的SubmissionReference指向原生submission資源，SourceRevision綁定完整manifest雜湊；它不是自動信任的字串證明，讀端仍須接原生收據與檔案校驗器。此輪預設UnconfiguredSignatureEvidenceVerifier保持不可用，尚未宣稱產品進度已轉綠。

提交前再次驗目前上傳權限與截止時間。失權、到期、取消或任一寫入失敗，核章收據、證據、校期鎖定與稽核一併回滾；已持久保存的檔案及attempt保留供對帳，不自動刪除。成功後既有核章前回報／撤回入口因曾提交事實拒絕修改，不另設校方完成按鈕。

此輪沿用Close保留檢核完成事實的規格，沒有將Close改成刪除回報或補完成；上傳仍依全校完成、總表版本及First期程判斷。各表冊的重新開放不在此輪。

## 重送與競爭

相同AttemptId已提交時，在目前授權通過後返回原始收據，核對其主體、校期、manifest hash、要求版本與總表etag；不重寫校期或稽核。這是已發生提交的歷史結果，不能當作目前檔案仍可讀或核章永遠有效的保證。公開可選requestId到AttemptId的映射另待接合，沒有將requestId變成必填。

| 先提交者 | 後續結果 |
|---|---|
| 核章上傳 | 校期已曾提交；核章前撤回回PostUploadPolicyRequired，保留當前完成及歷史 |
| 撤回 | 校期要求與有效回報改變；上傳重新看到未完成，拒絕舊manifest，不建立有效核章 |
| 來源資料異動已可見 | 目前回報不再符合來源版本，拒絕上傳；完整來源事件交易由WI-13接合 |

存取控制來源不是本SQL交易的資料表快照；前後授權檢查不能宣稱與外部IdentityServer撤權跨系統原子提交。正式adapter與服務端timeout仍需正式接合證據。

## Schema與驗證

[011前向遷移](../src/IP.Verification.Infrastructure/Migrations/011-signature-submission.sql)只新增原生提交表，不推導既有歷史。唯一約束保護AttemptId及同校期／核章要求不重複提交；FK連至持久attempt及同校期證據。既有十版DDL不改寫，空schema回退先移除新表，任何業務資料仍禁止回退。

[隔離SQL測試](../tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.SignatureSubmission.cs)涵蓋整組提交／重送與鎖定、兩種撤回競爭順序、稽核失敗回滾、實際觀察到未提交鎖定後跨越截止的回滾、來源／總表／期程／零適用變化、缺檔／撤權、v10前向升級故障恢復。檔案提供者為真實私有本地目錄；身分與內容為合成fixture。

新增測試中的gate逾時與截止假陽性風險，修正前原碼保留在[問題案例封存](../../../external/as-is-candidates/verification/implementation-evidence/test-problem-sources/development/WI-11-0005/README.md)。既有migration測試僅調整最新schema目標為v11／18表，並於v9基線重建前依賴順序移除空v11表；不刪除既有案例。

尚缺原生證據讀取／綠色進度接合、完整應用與HTTP入口、公開requestId映射、程序終止及回應遺失對帳、解鎖後重新核章、正式IdentityServer／儲存、歷史讀權／保留及獨立複核。WI-11仍PARTIAL，隔離交易通過不等於實際業務驗收。
