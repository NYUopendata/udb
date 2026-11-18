# 校級進度可信讀取用例

WI-07-0012 接合 [SchoolProgress 純投影](school-progress.md) 與既有校級讀權。此段記錄 Application 契約與用例；WI-07-0014 已補上 [SQL Repository](school-progress-sql.md)，產品 HTTP／DI 與全校清單仍待接合。既有[首批讀取 OpenAPI](first-stage-read.openapi.json)仍是未接合候選，不能以本輪測試宣稱正式入口已完成。

## 讀取責任與權限

輸入只有可信操作者與完整 SchoolVerification 名稱。名稱必須是第一階段校期資源，不能以表冊、期別或 Second 任務代替。先取得目前的 ReadSchoolProgress 精確能力，再呼叫讀取端；沒有校級讀權時，即使擁有三張表的讀權，也不能查全校進度。學校歸屬檢查沿用既有 ResourceAuthorizer。

`ISchoolProgressReadRepository.ReadAsync` 只接收校期名稱與取消訊號，不接收個人表冊清單、filter 或 pageSize。它必須讀出該校完整的目前適用集合，包含沒有任何回報的表冊。校級進度權允許讀取彙總數，回傳內容不包含個別表冊識別、備註、填表人或個人讀權。

讀取端的 null 只表示已查證該校期不存在。來源不可用必須回報相應失敗；缺少集合完整性或核章證據必須保持未知，不能偽造空集合或「尚未核章」。重複呼叫重新驗權，沒有成功授權快取。

## 單一快照契約

`SchoolProgressReadSnapshot` 必須在同一可靠讀取界線取得：

- Facts：校期名稱、目前核章要求版本、完整應檢核數、全部適用表冊的有效狀態與同版本核章證據。
- ETag：代表此聚合快照的來源版本；不能只提供一筆無法涵蓋設定／核章異動的版本。
- SnapshotTime：實際觀測時間，不能在讀完舊資料後以現在時間重貼標籤。
- FirstStage：同一期的 first 階段資源名稱、有效起訖時間與版本。

用例核對校期及 First 階段名稱、必要版本、起訖順序，再沿用純投影檢查筆數、重複、跨範圍、混合版本及矛盾核章。它可以檢出來源提供的不一致，但不能憑型別或相符的計數證明來源未漏資料；SQL 完整集合與交易驗證仍是必要後續工作。

取得成功結果時，回傳校期名稱、版本、要求版本、UTC 觀測時間、觀測當時的期程狀態與彙總進度。狀態名稱目前是內部 enum，沒有定案為 HTTP wire vocabulary。

## 期程與新鮮度

期程採開放時刻含、截止時刻不含。已截止時保留真實完成數及原進度：未完成或全表完成但未核章者加上「期程結束仍未完成」原因；已有當次有效核章者保持完成。零適用仍為無需檢核，截止不新增核章義務或未完成原因。尚未開放提供相應原因，不刪除已存在的事實。

期程狀態以 SnapshotTime 計算。即使允許使用稍早快照，也不能把快照的 Open 狀態用作目前寫入授權；所有寫入仍須在自己的交易查核真正時間及鎖定條件。本輪沒有從 Close 刪除表冊、改分母或補完成的行為；逐表 Close 的原因明細仍待持久化接合。

`SchoolProgressReadPolicy.MaximumSnapshotAge` 必須明確提供正值，沒有預設期限。讀取完成後才以注入時鐘計算資料年齡；超過上限或來自未來的快照拒絕輸出進度，等於上限仍可接受。測試使用 100 ticks 只是邊界測試，**不是 X09 的正式延遲裁定**。正式配置與新鮮度驗收門檻仍待核定，不宣稱即時零延遲。

| 用例結果 | 意義 |
|---|---|
| Success | 在明確政策內且內部一致的彙總；不等於來源已正式驗收 |
| InvalidRequest | 非校期資源名稱 |
| Denied / AccessUnavailable | 無目前校級權限／無法查權限；不查資料存在性 |
| NotFound | 授權後，讀取端已查證不存在 |
| PersistenceUnavailable | 讀取依賴不可用，不能當作空成功 |
| DataUnavailable | 快照缺漏、不一致、來自未來或超齡；Resource 為 null，不輸出假 0 或綠色 |

未預期例外與取消向上傳遞，交給後續 HTTP 的安全例外處理，不改成 NotFound。UI 最後成功時間保存與失聯提示尚未接合。

## schema v4 的實際缺口與下一步

已對照 [001](../src/IP.Verification.Infrastructure/Migrations/001-first-stage.sql) 及既有[持久化文件](persistence.md)：

1. SchoolVerification 有 RequirementRevision 與 rowversion，但沒有適用集合完整建立的證據。ReportCheck 沒有回報也可存在，因此不能以回報歷史列數計分母；同樣不能把尚未完成建立的 ReportCheck 筆數假定為完整集合。
2. ReportCheck 只有目前 PENDING／COMPLETED 與回報歷史參照，沒有「目前仍適用／已移除但保留歷史」表示。已確認移除保留歷史且不計分母，需新增可追溯的適用關係，不能刪除歷史來排除計數。
3. 現有表沒有核章提交與檔案保存事實，不能因查不到核章表而假定尚未提交。需接合已查證的無提交／有效提交／失效事實及要求版本；檔案不可讀不能冒充有效核章。
4. 報表進度須比對目前資料版本與回報參照，使用同一校期交易讀取 First 設定、完整集合及核章證據。逐筆 Read API 或依個人權限篩選後拼接不符合此契約。

後續優先補持久化模型：完整適用集合與保留歷史的有效關係、同版本核章狀態；未知舊列保留未知，不自動填成免檢或未上傳。再實作交易讀取與 SQL 並行驗證，接合 Get／ListSchoolVerifications。正式核章上傳及附件可靠性仍屬 WI-10／11 的必要交付，不能因加入讀取欄位而宣稱已完成。

## 驗證證據

42 項用例有效 RED 後通過，兩項政策建構檢查在 RED 已通過；發現期程來源範圍需明確後，另加跨期／Second 混入兩項，先失敗再修正。追加缺階段版本、讀取耗時與零適用截止三項沒有個別 RED。完整 49 項涵蓋四校矩陣、個人 3 表但全校 10 表、截止保留、讀權先於存在性、撤權、資料缺漏、同版本及時間邊界。

詳見 [WI-07-0012](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0012.json)。以上使用合成 Repository／授權／時鐘，只證明 Application 對該契約的處理；沒有本輪新 SQL 讀取驗證、產品 HTTP、正式 IdentityServer、正式新鮮度門檻或獨立複核。WI-07 保持 PARTIAL。

WI-07-0013 後續：[schema v5](progress-snapshot-persistence.md)已提供版本化適用集合及核章觀測證據結構，舊未知列保留null；以上v4缺口保留作查證歷程。下一步為完整交易讀取與並行驗證，尚不能由新增欄位直接宣稱進度API或附件驗收完成。

WI-07-0014 後續：完整 SQL 交易讀取、有效資料／回報版本及可信核章確認介面已實作，詳見 [SQL 讀取界線](school-progress-sql.md)。前述 v4 缺口與 WI-07-0012 測試限制為原輪查證歷程；正式檔案來源、產品 HTTP 及新鮮度驗收仍未完成。
