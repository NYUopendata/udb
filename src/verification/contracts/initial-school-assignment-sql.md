# 初次建立的隔離 SQL 交易

WI-07-0022 接續 [Application 契約](initial-school-assignment.md)，提供真正 SQL Repository。寫入只透過既有 IsolatedSqlDatabase guard，限定本機遷移容器的 VerificationMigration；本輪沒有正式資料庫或產品 HTTP／DI 接合。

## 完整性與資料版本

Application 與 SQL 邊界共用完整來源驗證並複製集合。SQL 不能因為呼叫者是 Application 就省略 actor、期別、requestId、來源筆數及跨期／重複／設定版本一致性檢查。來源最大年齡與回執保存時間必須明確指定正值，沒有正式預設值。

本輪修正前輪 DataRevision 的整數限制：既有 ReportPersistence、ReportCheck 及回報歷史都使用不透明字串版本。初始來源也保留非空字串，不轉數字、不截長度、不去除前導零。容器測試以包含前導零、引號與中文字的版本確認參數化寫入及讀回一致。這是對既有目標契約的修正，不是新增業務裁定或 legacy 直接照搬。

CheckId 初次建立時使用同校唯一的 ReportId；每個 schoolVerification 有自己的檢核資源，不在全期共用一筆學校完成結果。建立版次固定為 RequirementRevision=1、ApplicabilityRevision=1、RosterRevision=1，所有檢核為 PENDING、ResponseRevision=0，沒有回報歷史或代校完成。

## 交易順序與鎖

- 在 Serializable 交易內取得初次建立專用的 transaction application lock，再鎖定 First 期程鍵／缺列範圍。這個專用鎖讓低頻的整期初始化依序執行，避免不同期別初始化同時取得既有稽核／回執表範圍鎖而競爭。它不表示不同期別共用業務資料，也沒有加到一般檢核或讀取操作。
- 檢查有效回執後，讀取並鎖住 First 設定，檢查目前資料尚未建立。存在名單根（即使指標空）、校級根、相關獨立稽核或初次建立回執，都禁止重新初始化；受 FK 保護的表冊及歷史不能繞過這個判斷。
- 新建立核對 First ETag、各表冊設定 ETag／ReportId／OPEN 狀態，使用 DB UTC 判斷截止及來源有效時間。允許尚未開放前準備，但不修改期程、不碰 Second。
- 同交易寫入校級根、全部 Pending checks、完整適用版本／成員與目前指標，再寫完整期別名單／成員與目前指標，最後寫實際 actor 稽核與選用回執。
- 所有學校資料以參數化 JSON 批次傳入；SQL 依明確欄位展開。統計代碼、資料版本及來源字串都不是拼接 SQL。完成全部寫入後再以 DB UTC 檢查截止及來源有效時間，避免中途等待使過期來源仍提交。
- 任一前置失敗或中途例外都回滾整個交易，包含稽核及回執。鎖在交易結束時釋放；取消、逾時後可重新取得授權／來源再嘗試，不在 Repository 自動重試。

初始建立的專用鎖限制的是此操作的並行吞吐量；本輪沒有量測正式跨期大量初始化負載。既有設定、Close、回報交易不共用此鎖，因此仍保留 SQL 死結／逾時的安全失敗語意，不宣稱所有操作間永無死結。

## 回執與失敗恢復

回執以 issuer、subject、operation、period、requestId 識別，保存原始建立摘要。用戶請求只有期別，所以來源後續變動不改變原始 requestId 的意義；並行相同請求只提交一次，其餘回原始摘要。其他 actor／期別無法讀取此回執。

回執即使在期程設定後來移除或來源不可用時仍可重播；它不宣稱現在的進度。過期回執不解除既有資料保護，也不刪除歷史再重建。回執鍵、scope、payload 或內容不一致視為完整性錯誤，不能忽略後另寫一份。

SQL 逾時、死結、鎖逾時及嚴重連線錯誤分類為 PersistenceUnavailable；取消優先傳遞。合成故障觸發器的自訂 SQL 錯誤保持原錯誤，交易仍全數回滾。本輪實際驗證取消及命令逾時；不是正式網路故障、SQL 高嚴重度故障或生產環境恢復驗收。

## 核章及驗證範圍

初次建立沒有外部核章不存在的可信證據，所以不新增 SchoolSignatureEvidence、不填目前核章指標。真實 Reader 可讀出所有 Pending facts；已知零適用學校呈現無需檢核，有適用表冊但核章證據未知時仍拒絕宣告完整進度。核章來源接合是後續責任，不能用測試替身聲稱舊附件不存在。

本輪容器證據包含 150 校／1,490 筆待檢資料、零校／零適用、完整筆數／版次／actor、同請求及不同請求並行、不同期別隔離、歷史回執、六處寫入故障回滾、等待鎖期間截止／來源過期、寫入中來源過期、取消與兩次真實 SQL 逾時後恢復。每個 fixture 只清除自己的合成資料。

完整命令、結果及開發中失敗見 [WI-07-0022](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0022.json)。SQL schema v1–v6 不變。HTTP／DI、正式完整名單及學校映射、真實核章來源、正式時效、獨立複核與業務驗收仍未完成。
