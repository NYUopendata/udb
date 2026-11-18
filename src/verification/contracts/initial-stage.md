# WI-07 初始階段期程用例

候選實作：WI-07-0007／0008。依[階段資源與參與權限](../../../external/as-is-candidates/verification/review/03-api-contract.md)、[固定期程規則](period-and-close.md)及[明確操作能力](resource-authorization.md)。已完成 Application Create／Get、資源名稱及 Stage SQL Repository；尚無產品 HTTP 路由與 DI 接合，不能宣稱已能透過 API 建立期程。

## 來源查證與設計依據

| 已讀來源 | 能證明的事實 | 不能據此推導 |
|---|---|---|
| `IP_Web.DataAccess.IP/SYS_B_PERIOD.cs` | 期別主檔有鍵、年度、學期、啟用、排序與稽核欄位 | 沒有兩階段開放／截止欄位；年度／學期不等於作業期間 |
| `slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs`，BeforeAddorUpdate | 選用啟用期別、顯示 YEAR-SEMESTER | 下拉選單不是初始階段時間的權威來源 |
| `slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs`，BeforeAddorUpdate | 核章同樣引用期別主檔 | 不提供兩階段日期政策 |
| `slnOpenInfo/ActionFilter/ActionTimeAttribute.cs` | Stopwatch 記錄 action／view 執行耗時 | 名稱中的 Time 不是作業期程控制 |
| [已分析的通知依賴](../../../external/as-is-candidates/verification/interfaces/content-storage-notification.md) | 舊通知樣板期限寫死 | 不能當作新的期程來源或預設日期 |

上述為指定程式的靜態觀察，不宣稱全系統不存在其他日期來源，也不擴大搜尋未授權功能。新期程由具建立能力者明確輸入確定時間點；期別仍須由可信唯讀主檔 adapter 證明存在、有效及版本。`IPeriodCatalog` 只提供期別資格，不假造日期。預設 `UnconfiguredPeriodCatalog` 回來源不可用；正式 ID 對應、版本與新鮮度尚未接合。

## Create 與 Get 邊界

| 用例 | 輸入／責任 | 結果 |
|---|---|---|
| 初始建立 | parent、固定 first／second、openTime、closeTime、可選 UUIDv4 requestId；actor 另由可信入口提供 | 只新增尚不存在的階段，回資源與 etag；不修改共用期別主檔 |
| 讀取 | 完整 `verificationPeriods/{period}/stages/{first或second}` | 驗權後回目前保存期程；不存在才回 NotFound，無權不先探測存在性 |

時間已是 `DateTimeOffset` 確定時間點；比較採瞬間且送儲存前轉 UTC，openTime 必須早於 closeTime。不同 offset 表示同一瞬間仍屬相等，不能構成有效期間。包含開放、不包含截止的寫入准入沿用既有 `PeriodWritePolicy`。本輪不從現在時間推算、補齊或重排 First／Second，也沒有新增兩階段不得重疊或固定長度的業務限制。

後續 HTTP 必須另外拒絕無時區、無效或缺漏時間，不能靠系統當地時區補值；本輪 typed Application 測試不涵蓋字串解析。`CreateTime` 可為 null 以保留既有未知資料；不自行回填假的建立時間。公開日期、發布準備、階段完成投影及修改已有時間都不是此用例的交付。

## 授權與資訊揭露

- `CreateVerificationStage` 精確綁定期別 parent，與 CreateReportConfig 是不同能力。School 即使被錯授此能力也拒絕；其他已知業務角色仍須明確 grant，角色名稱不自動授權。
- `ReadVerificationStage` 精確綁定階段 name；建立權不含讀權，也不繼承父層或其他階段權限。School 必須有唯一有效學校對照，僅能讀 First；Second 的內部參與者仍須明確讀取指派。讀期程不賦予任何學校結果或內部檢核執行權。
- 每次都查目前帳號及完整同一份 actor／操作／資源指派。來源不可用回 AccessUnavailable；撤權後即使有成功收據也拒絕。
- 初始建立遇到已存在階段時，另驗該階段讀權才回 AlreadyExists，否則回 Denied／AccessUnavailable；不回既有日期、etag，也不偷偷更新。

## 儲存與重送契約

`IStageRepository` 提供 Read、FindReplay、insert-only Create。WI-07-0008 的 `SqlStageRepository` 已在授權隔離容器實作及驗證下列儲存行為；正式外部來源仍須另驗：

1. 同一期固定階段只能一筆；並行建立序列化後重查成功收據及重複鍵，已存在時不覆寫時間或重開。
2. 階段、實際 actor 稽核、可信 catalog revision 與成功收據同一交易；末段失敗全部回滾，不動表冊、學校、檢核或核章。
3. requestId 鍵包含 issuer／subject／CreateVerificationStage／parent／UUID；payload 包含固定階段及正規化 UTC 時間。保留期內相同內容重送回原收據，不同內容拒絕。無 requestId 仍受唯一鍵約束，但不承諾網路失敗後可取得原收據。
4. 查成功收據在目前授權之後、目錄查詢之前；成功重送屬歷史讀取，不重新啟用已截止期程。保留期與 DB 伺服器時間須明確使用既有儲存模式。
5. FindReplay 只能回 Replayed／RequestIdReused；成功快照須與請求 name、時間一致。Get 快照須同名、時間有序且有 etag，來源違反契約時不能包裝為成功。
6. 正式目錄驗證與 SQL commit 並非跨來源原子交易；版本新鮮度、撤權一致性仍須正式接合驗證。

Application 現在可區分成功、拒絕、來源／儲存不可用、不合法輸入、目錄不存在／不合資格、重複階段、requestId 重用；未預期來源錯誤與取消向外傳遞，不偽裝成空成功。正式 HTTP 錯誤映射在入口輪補齊。

## 驗證及後續

`StageConfigurationTests` 直接使用應用層與合成 grant／catalog／repository，涵蓋兩階段、確定時間、錯誤區間、跨期／操作授權、School 責任、來源故障、撤權重送、重複建立讀權、錯誤快照、取消及精確 name。它證明呼叫順序與分支結果；測試中的 Writes 是 repository 方法呼叫次數，並非真正 SQL 寫入數。

`StageRepositoryTests` 已用實際 SQL 驗證兩階段建立／讀取、實際 actor／revision、建立後可建立表冊設定且同 requestId 不跨操作混用、兩階段／跨期隔離、並行相同請求只提交一次、不同請求不覆寫、同 parent/requestId 跨階段拒絕、等價 offset 重送、內容改變拒絕、目錄故障歷史重送及目前撤權拒絕、逾期收據／無requestId不得延長既有已截止期程、不同主體不取得原收據。稽核及收據兩個故障點驗證 stage／audit／receipt 全回滾，再以原請求成功重試。

SQL 使用 Serializable 交易及同一期 `verification-stage-create` applock；再持有固定階段的更新／範圍鎖至稽核及收據提交。取得所需鎖後取 SQL UTC 作建立與保存期限，不採客戶端時鐘。讀取是單一 row 快照；其他表沒有初始完成或核章寫入。

版本4只增添階段 CreatedAtUtc／CatalogRevision 及成對約束。`StageMigrationTests` 驗證既有日期、rowversion、表冊狀態／metadata及版本1–3紀錄保持；未知建立歷史留 null。DDL故障回滾新欄位／版本4紀錄後可重試，重複套用不重寫紀錄。

接續 HTTP Create／Get、嚴格時間解析與 OpenAPI。既有期程更新／重開、適用集合及核章失效／管理者一併解鎖仍分別待處理。正式來源、實際業務驗收及獨立複核皆 NOT_RUN，WI-07 維持 PARTIAL。
