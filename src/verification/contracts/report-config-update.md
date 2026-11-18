# 表冊顯示設定更新用例

狀態：WI-07-0033 candidate。已完成 UpdateReportConfig Application、管理能力、schema v7、SQL更新交易與時間讀寫投影，以及HTTP PATCH／DI隔離接合。對應 [03 API 契約](../../../external/as-is-candidates/verification/review/03-api-contract.md) 的 ReportConfig 更新；學校檢核結果、適用集合及期程變更仍是不同操作。

## 輸入與更新語意

資源 name 必須為 `verificationPeriods/{period}/reportConfigs/{config}`；ETag 必填且為既有 canonical 引號包住的8-byte版本。名稱解析不授權。Application payload包含 displayOrder、report、section及updateMask，displayOrder以nullable int32保留「省略」與「明確0」差異。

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

重複相同path等價一次；未知欄位、大小寫錯誤、前後空白、scalar的子路徑、null項目、`*`與其他path混用皆InvalidRequest。未選取的report／section值不做變更或相等檢查。HTTP已保留「未提供mask」與「空mask」差異，不可在binding階段合併；遮罩是相對資源的欄位集合，不是任意SQL欄位名。

## HTTP PATCH 入口

`PATCH /v1/verificationPeriods/{period}/reportConfigs/{config}` 的body為資源欄位，etag必填；`updateMask`只由query提供逗號分隔字串。沒帶query保留null，`?updateMask=`為空集合，`?updateMask=*`為全量可變欄位。原始query集合直接判斷presence，不讓模型binding把省略與空值合併；不修剪path。重複query鍵、大小寫不同鍵、未知query（含requestId／allowMissing）回400；body中的updateMask不是資源欄位，忽略且不改變query語意。

displayOrder接受JSON int32或null，拒絕數字字串、非整數或越界值。null與省略皆視為沒有提供值；只有遮罩明確選取該欄位／全量時清為0。report／section的相等斷言依遮罩套用；未選到的格式合法JSON字串不改綁定。name由路由提供，body的name、actor、state與輸出metadata皆不能改變對象、操作者或狀態。

先由既有Identity管線驗證token／session與精確Update能力，再解析body及query；Application再驗權後才呼叫SQL。成功回完整目前資源與200，無變更也回200；非法輸入或immutable衝突400、無身分401、無權403、授權後已知不存在404、ETag衝突409、依賴不可用503、未預期錯誤500。回應沿用安全ErrorInfo／中文訊息及no-store。用戶取消不偽造成功；已驗證HTTP request cancellation會傳到SQL並回復尚未提交的更新。

[設定OpenAPI 0.6.0](report-config-close.openapi.json)新增UpdateReportConfig及欄位遮罩、nullable輸入、錯誤與最新時間說明。這是AIP更新子集與隔離入口驗證，不代表Google認證、正式IdentityServer／權限來源接合或全部AC驗收。

## 授權與儲存邊界

新增精確資源能力UpdateReportConfig，沿既有設定管理規則：資料提供者、作業小組及系統管理者只有在取得這個具體能力及期別／設定範圍時才允許。學校角色不能更新，Create／Read／Close或另一個設定的能力不隱含Update。來源不可用時停止；先驗權再驗payload及查詢資料，無權者不能探知存在性。

ReportConfigUpdateWrite只帶canonical name、ETag、可選的新displayOrder、可選的immutable相等斷言；不帶校方完成、核章、期程、state或客戶端操作者。Repository必須：

1. 在單一交易鎖定目前設定，檢查存在、版本及immutable綁定。
2. 相同值或無可變欄位時回Unchanged，保持rowversion、updateTime及稽核筆數；版本衝突仍須拒絕，不能以「新值相同」忽略舊ETag。
3. 確有變更才更新displayOrder、真實updateTime及版本，與伺服器actor／變更前後版本及排序值的稽核同交易提交。
4. 保留report、section、state、Close時間與建立metadata；不增減學校分母、不改檢核結果、不使核章或解鎖自動成立。

顯示排序本身不是作業開關；Application不以First／Second、OPEN／CLOSED或作業截止推定狀態變更，不引入重開或期程修改政策。這些Repository要求及PATCH產品入口已以隔離SQL及合成資料驗證，正式來源仍未接合。

應用程式將Updated／Unchanged映為成功，NotFound／VersionConflict保留獨立結果，immutable衝突映為InvalidRequest。成功資源必須同名、具合法綁定／state／ETag，符合要求的新值或相等斷言；不完整或錯誤Repository結果視為程式錯誤，不回假成功。

取消在驗權前、驗權後及儲存故障時優先傳遞；Repository已明確回報提交成功後，不以較晚取消或再次驗權宣稱回滾。資料庫與授權服務之間沒有分散式交易。提交結果不明時不得盲目重送：後續以Get重新讀取並依ETag決定；本標準Update尚未新增requestId或upsert語意。

## schema v7 與 SQL 交易

已核對 [schema v3](../src/IP.Verification.Infrastructure/Migrations/003-config-creation-metadata.sql)：當時的CK_Config_CreationMetadata將DisplayOrder、CreatedAtUtc、CatalogRevision綁為全空或全非空。直接更新舊未知列的displayOrder會違反約束；不能填假createTime／catalogRevision來湊合法。

[schema v7](../src/IP.Verification.Infrastructure/Migrations/007-config-update-metadata.sql) 保留001–006腳本與現存rowversion，將DisplayOrder與CreatedAtUtc／CatalogRevision的成對約束分離。排序可獨立調整，建立來源仍須全空或完整且非空白；新增 nullable UpdatedAtUtc datetime2(7)，沒有預設值或歷史回填。既有建立時間、Close時間、排序、來源、版本、校級完成與核章證據皆保留。升版本身不宣稱既有設定剛被業務更新。

0031輪以真正隔離SQL驗證非空v6升v7、各ALTER步驟故障的全交易回滾／重試、重複Apply不變，以及非空RevertEmpty拒絕。對舊未知列修改排序不需填假建立metadata；全int32範圍仍可使用。直接SQL測試僅驗證schema可表達性，不能作為Update用例、精確授權、樂觀鎖或稽核提交驗收。

Create、Close及Update以同一交易取得的SQL UTC時點寫入UpdatedAtUtc；Create的建立時間與更新時間相同，Close同時保存ClosedAtUtc，後續排序更新保留建立／Close時間。Get、List、Create重複設定回傳及檢核Get／List共用的設定reader讀取同一欄位。DTO優先使用UpdateTime；舊資料未保存時才沿用既有Close／Create時間，兩者也未知時省略，不以現在時間補值。

Update使用Serializable交易，按stage→config順序鎖定；交易外只定位immutable階段，交易內重新驗證綁定與ETag，再檢查report／section斷言。無變更時不UPDATE、不新增稽核、不推進時間或版本。實際變更只寫DisplayOrder與UpdatedAtUtc；稽核保存實際actor、變更前後版本、JSON排序前後值及伺服器追蹤UUID，同交易提交。沒有新增requestId重試回執或upsert。

取消與SQL逾時／死結／連線失敗按既有可用性邊界回報；完整性或程式錯誤維持錯誤，不自動重送。已知成功不因晚到取消宣稱回滾；提交結果不明仍須用Get及ETag對帳。隔離測試另外觀察已更新但尚未提交的列，再於稽核阻塞時取消，驗證版本、時間與稽核一起回復。此髒讀只用於測試觀察，不用於產品查詢。

Create／Close的冪等回執保持原始版本與時間；後續更新不覆寫回執。新增nullable快照欄位保留舊JSON相容性：缺少UpdateTime的舊回執仍可讀取，不捏造原始更新時間。0033輪已將Update Repository註冊到產品DI並接上PATCH；預設Unconfigured回503，啟用IsolatedSql沿用既有目標guard與明確設定，沒有正式DB模式或自動migration。

## 證據與限制

[WI-07-0030](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0030.json)記錄70項新增用例的有效RED與後續驗證：精確能力、三種管理角色／學校拒絕、遮罩省略／空／全量、顯式0與int32邊界、immutable斷言、輸出欄位忽略、非法path及ETag、儲存結果映射、取消與錯誤分類。0030輪的SQL suite僅作既有功能回歸，未驗證Update SQL或HTTP。

[WI-07-0031](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0031.json) 保存schema v7的有效RED、升版／回復案例與全套回歸結果。[WI-07-0032](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0032.json) 記錄SQL交易、完整時間投影、並行衝突與故障回復證據。[WI-07-0033](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0033.json) 記錄PATCH／DI、一般HTTP替身與HTTP到隔離SQL的驗證。正式身分／授權來源、獨立複核及業務驗收仍NOT_RUN，WI-07維持PARTIAL。
