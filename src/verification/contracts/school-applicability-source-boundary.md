# 單校適用表冊來源接合邊界

WI-07-0043 對照現行資料庫唯讀 catalog、指定的舊 Controller／Service／View、新服務 `ISchoolApplicabilitySource` 與產品註冊。此文件是正式來源接合前的證據界線，不啟用新寫入、不指定尚未提供的外部 API。

## 已查證事實

| 來源 | 能證明的資料 | 不能據此推導 |
|---|---|---|
| `QA_OPENDATA_STAT_AUDIT_FORM` | 期別、階段、表冊鍵、作業狀態及異動欄位；現行 UK 包含 `CHECK_STATUS`，同一期別／階段／表冊可能保留不同狀態列。 | 完整學校母體、每校是否適用、逐校逐表資料版本；`CHECK_STATUS` 不是校方完成。 |
| `SBR_REPORT_DISPLAY`、`SBR_REPORT_OPERATOR` | 報表 ID／顯示鍵、群組及操作者配置線索。 | 使用者操作權限清單就是全校應檢分母；報表設定異動時間就是供數內容版本。 |
| `SBRD_UNIVERSITY_MTL`、`SYS_B_PERIOD` | 學校主檔與期別參照；學校有 `UNIVERSITY_KEY`、`STAT_UNIVERSITY_ID`、`UNIVERSITY_VERSION`。 | `UNIVERSITY_VERSION` 可代替某校某表的 `DataRevision`；只挑目前 active 學校便能還原歷史期別名單。 |
| `QA_OPENDATA_STAT_AUDIT_FORM_VIEW` | 依 Processing／Active、DataIdentifier 與使用者群組展開的可見表冊投影。 | 完整校級集合：View 會依操作者展開並排除非 Processing 列，不能作零適用或完整性證據。 |
| 產品 `SchoolApplicabilityChangeService` | 要求同校同一期的完整目標集合、設定 ETag、每表非空 `DataRevision`、來源版本及觀測時間；SQL 在交易鎖內重驗設定、ETag 與時效。 | 僅因字串非空就證明來源權威、內容已可讀或衍生表冊影響正確。 |

現行欄位與 UK 證據取自 `external/as-is-candidates/verification/read-only/snapshot.json`，擷取為 `LIVE_READ_ONLY`、寫入數 0；它是多次 SELECT，非同時點全庫交易快照。舊 View 定義在 `external/as-is-candidates/verification/local-db/reference-schema.sql`；舊 `QaOpenDataStatFormAuditService.ReadData` 讀 View 且舊 `GetProcessingAuditForm` 再按 `USER_KEY` 篩選。這些只作現況證據，不把舊查詢限制搬成新規則。未分析四個排除的 Qc Controller。

## 接合前必須取得的來源契約

1. **母體與歸屬**：提供者需給某期完整校鍵清單、統計代碼與校鍵對照，明確標示零適用學校。單校調整時須證明目標校屬同一期母體，並回傳**完整**目標表冊集合，不能以操作者可見清單或舊回報列數充數。
2. **表冊與資料版本**：每個目標表冊需對到目前 First `ReportConfig` 的完整名稱、ReportId、設定 ETag，以及該校該表可檢核內容的 `DataRevision`。版本為來源的不透明字串；不得拿 `TRX_DATE`、`*_SERIAL_KEY`、`UNIVERSITY_VERSION`、檔案存在或核章狀態代替。
3. **同時點與可見性**：來源需宣告同一觀測時點、`SourceRevision`、完整筆數及資料已可按該版本讀取。若目標集合、設定或資料版本跨來源讀取時發生變更，adapter 應失敗並重新取完整快照，不能混合前後批次。
4. **責任與權限**：來源系統／資料單位負責判定資料內容及衍生表冊版本；管理者在 Verification 只提出集合異動與理由。IdentityServer token/session 和校級 `ChangeSchoolApplicability` 授權由服務端確認，來源 adapter 不接受前端自報 actor、學校歸屬或資料版本。
5. **連線設定**：若提供者是 HTTP API，使用與既有 `ulist.web` 及本專案 `NotificationApiRoutes` 一致的容器注入基底 URI、固定路徑、有限逾時及不自動轉址；不把服務網域寫死於程式。實際 endpoint、身分驗證方式與錯誤契約需以提供者文件核對後才註冊。若提供者是 SQL 唯讀介面，也需明確的來源庫、SELECT 權限、讀取一致性與資料版本定義；不得把 `VerificationMigration` 自己的目前狀態當外部權威。

## 放行判準

`VerificationApplicability:Mode` 預設 `Unconfigured`，`ISchoolApplicabilitySource` 預設明確回不可用。只有來源提供者、完整性、逐校逐表版本與資料可見時點有可核對契約，且正式環境的容器注入與授權接合已驗證，才可配置正式 adapter。正式資料庫仍限唯讀；實際遷移寫入與切換另待放行。缺來源時可繼續 API／隔離 SQL 的其他 WI 子成果，WI-07 不標 ACCEPTED。
