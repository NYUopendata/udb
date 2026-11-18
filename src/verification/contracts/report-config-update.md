# 表冊顯示設定更新用例

狀態：WI-07-0030 candidate。完成 UpdateReportConfig Application、管理能力及原子儲存契約；本輪使用權限／儲存替身驗證，不提供 SQL 寫入或 HTTP PATCH 入口。對應 [03 API 契約](../../../external/as-is-candidates/verification/review/03-api-contract.md) 的 ReportConfig 更新；學校檢核結果、適用集合及期程變更仍是不同操作。

## 輸入與更新語意

資源 name 必須為 `verificationPeriods/{period}/reportConfigs/{config}`；ETag 必填且為既有 canonical 引號包住的8-byte版本。名稱解析不授權。payload包含 displayOrder、report、section及updateMask，displayOrder以nullable int32保留「省略」與「明確0」差異。

唯一可變業務欄位為 displayOrder；report及section建立後不可改歸屬。遮罩選到report／section時，產生對目前鎖定資料的相等斷言，交給Repository與版本檢查在同一交易內執行；不能先查再寫而留下競爭空窗。不相等回InvalidRequest，不能把First換成Second或將既有完成移到另一報表。

依 [AIP-134](https://google.aip.dev/134) 與 [AIP-161](https://google.aip.dev/161) 的更新與遮罩語意（查閱2026-11-18）：

| 遮罩 | 本用例語意 |
|---|---|
| 未提供，內部為null | 由有提供的displayOrder／report／section推導；明確0也列入；均省略則無變更 |
| 明確空遮罩，內部為空集合 | 忽略所有欄位值；仍驗權、存在及ETag，回目前資源 |
| displayOrder | 設成提供的int32；選到但未提供值時，明確清除成協定整數預設0 |
| report／section | 只允許格式合法且與目前儲存值相同；不能清除immutable欄位 |
| 單獨 `*` | 更新所有可變欄位（目前只有displayOrder）；未給displayOrder則清為0，提供的report／section仍須符合immutable斷言，未提供者保留 |
| name／state／etag／createTime／updateTime | 不產生欄位寫入；etag仍是獨立必要版本前置，不因遮罩忽略而免驗 |

0的清除語意只出現在客戶端明確選取該欄位或全量遮罩時，不是替未知歷史或省略欄位捏造排序。全int32範圍均可，不自行限制正數或新增業務順序範圍。

重複相同path等價一次；未知欄位、大小寫錯誤、前後空白、scalar的子路徑、null項目、`*`與其他path混用皆InvalidRequest。未選取的report／section值不做變更或相等檢查。HTTP後續必須保留「未提供mask」與「空mask」差異，不可在binding階段合併；遮罩是相對資源的欄位集合，不是任意SQL欄位名。

## 授權與儲存邊界

新增精確資源能力UpdateReportConfig，沿既有設定管理規則：資料提供者、作業小組及系統管理者只有在取得這個具體能力及期別／設定範圍時才允許。學校角色不能更新，Create／Read／Close或另一個設定的能力不隱含Update。來源不可用時停止；先驗權再驗payload及查詢資料，無權者不能探知存在性。

ReportConfigUpdateWrite只帶canonical name、ETag、可選的新displayOrder、可選的immutable相等斷言；不帶校方完成、核章、期程、state或客戶端操作者。Repository必須：

1. 在單一交易鎖定目前設定，檢查存在、版本及immutable綁定。
2. 相同值或無可變欄位時回Unchanged，保持rowversion、updateTime及稽核筆數；版本衝突仍須拒絕，不能以「新值相同」忽略舊ETag。
3. 確有變更才更新displayOrder、真實updateTime及版本，與伺服器actor／變更前後版本及排序值的稽核同交易提交。
4. 保留report、section、state、Close時間與建立metadata；不增減學校分母、不改檢核結果、不使核章或解鎖自動成立。

顯示排序本身不是作業開關；Application不以First／Second、OPEN／CLOSED或作業截止推定狀態變更，不引入重開或期程修改政策。這些Repository要求尚待真實SQL驗證，不以測試替身回傳成功當作交易已實作。

應用程式將Updated／Unchanged映為成功，NotFound／VersionConflict保留獨立結果，immutable衝突映為InvalidRequest。成功資源必須同名、具合法綁定／state／ETag，符合要求的新值或相等斷言；不完整或錯誤Repository結果視為程式錯誤，不回假成功。

取消在驗權前、驗權後及儲存故障時優先傳遞；Repository已明確回報提交成功後，不以較晚取消或再次驗權宣稱回滾。資料庫與授權服務之間沒有分散式交易。提交結果不明時不得盲目重送：後續以Get重新讀取並依ETag決定；本標準Update尚未新增requestId或upsert語意。

## 下一個 SQL 子成果的必要條件

已核對 [schema v3](../src/IP.Verification.Infrastructure/Migrations/003-config-creation-metadata.sql)：CK_Config_CreationMetadata目前將DisplayOrder、CreatedAtUtc、CatalogRevision綁為全空或全非空。直接更新舊未知列的displayOrder會違反約束；不能填假createTime／catalogRevision來湊合法。

下一輪須使用新forward migration，保留001–006腳本雜湊與現存rowversion：將可變排序與immutable建立來源metadata分離，新增可保存真實更新時點的欄位。未知建立時間／來源仍未知。Create、Close、Update及所有設定Get／List／內部reader須一致投影updateTime；不能永遠用ClosedAt或CreateTime當作最後更新時間，也不能在讀取時使用現在時間補值。

須驗證非空升版保留既有資料與版本、失敗回滾／重試、不可對非空資料rollback，以及更新／稽核故障同交易回滾、並行ETag衝突與跨期／階段隔離。完成SQL及時間投影後才能接PATCH／DI與更新OpenAPI實作狀態。本輪不改schema，也不改既有Get／List傳輸。

## 本輪證據

[WI-07-0030](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0030.json)記錄70項新增用例的有效RED與後續驗證：精確能力、三種管理角色／學校拒絕、遮罩省略／空／全量、顯式0與int32邊界、immutable斷言、輸出欄位忽略、非法path及ETag、儲存結果映射、取消與錯誤分類。SQL suite僅作既有功能回歸，沒有本輪Update SQL或HTTP驗收。

正式身分／授權來源、SQL與HTTP更新、獨立複核及業務驗收仍NOT_RUN，WI-07維持PARTIAL。
