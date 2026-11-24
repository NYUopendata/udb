# WI-07 Close API 接合

本輪提供 `POST /v1/verificationPeriods/{period}/reportConfigs/{config}:close`，以既有 IdentityServer JWT／session 管線、MVC 資源授權、Application 重驗權及實際 Close Repository 執行。不是替測試另造的 probe 路由。本文件保留WI-07-0003的Close證據；WI-07-0004另補[Get設定與etag](get-report-config.md)，設定建立／List、修改期程及重開仍未實作。

[OpenAPI 候選契約](report-config-close.openapi.json)依 [AIP-136](https://google.aip.dev/136)使用 POST custom method 並回傳資源，依 [AIP-154](https://google.aip.dev/154)要求etag，依 [AIP-193](https://google.aip.dev/193)回傳標準錯誤。官方文件查閱日2026-11-18；沒有宣稱完整AIP lint、正式provider或業務驗收通過。

## 操作與授權

1. 先驗token及有效session，再由route解析精確ReportConfig name。
2. `VerificationAccessAttribute`在body模型驗證前查有效帳號及精確CloseReportConfig grant。無權者即使body錯誤或資源不存在亦先拒絕，不查業務存在性。
3. `ReportConfigurationService`再次取得當前指派，不把HTTP filter結果當永久通行證。兩次查詢間指派被撤銷時，命令拒絕且不呼叫Repository。
4. 驗證必填etag、非空白reason與可選UUIDv4 requestId；Repository再做儲存邊界校驗。actor由伺服器feature傳入，不讀body／query冒填資訊。
5. 使用上一輪[Close交易](period-and-close.md)，成功或保存內重送回ReportConfig資源，不輸出內部receipt、actor或自訂success旗標。

管理能力依逐操作授權，不直接綁死某個角色名稱。School指派一律不能Close；SystemAdministrator、Workgroup或DataProvider分類本身亦沒有權限，只有可信adapter明確提供該管理操作及完整資源的有效指派才可能放行。這不是替任何現有帳號授權，也沒有將表冊資料提供者身分自動升為管理者。實際權限對照仍須正式來源證據，預設 `UnconfiguredAccessGrantSource` 保持拒絕。

沒有prefix授權、跨期繼承或跨角色拼湊。First／Second的設定各有獨立name；有某設定的Close權不代表能執行Second內部檢核或校方回報。外部權限來源與SQL沒有分散式原子交易；本輪重驗能拒絕命令前已觀測的撤權，不能宣稱涵蓋查驗後直到commit間的任意外部撤權。正式來源一致性／撤權語意仍須接合驗收。

## 輸入、資源與錯誤

body只有etag、reason、requestId具有輸入意義；route決定name，其餘輸入不成為權威。reason原文保存，不能用body的actor、state、section、closedAt更改操作者或結果。

成功200回name、report、section、state、etag及updateTime。section採已持久化的first／second；updateTime為該次Close的SQL UTC時間，重送保留原值。report採候選目錄參照`reports/{ReportId}`，用已保存的新識別組成，不驗證legacy目錄映射已完成。displayOrder與完整設定資源尚待建立／讀取切片，不輸出假預設值。

| HTTP／canonical | reason／行為 |
|---|---|
| 400 INVALID_ARGUMENT | REQUEST_INVALID或REQUEST_ID_REUSED；格式錯誤不寫入 |
| 400 FAILED_PRECONDITION | REPORT_CONFIG_CLOSED；持目前etag的新請求不能再次Close |
| 401 UNAUTHENTICATED | 無有效token／session，不進權限來源與命令 |
| 403 PERMISSION_DENIED | ACCESS_DENIED；缺精確管理能力或School角色 |
| 404 NOT_FOUND | RESOURCE_NOT_FOUND；授權後查無設定 |
| 409 ABORTED | ETAG_MISMATCH；重新取得版本後再操作 |
| 503 UNAVAILABLE | 權限／身分來源不可用或PERSISTENCE_UNAVAILABLE；不假成功 |
| 500 INTERNAL | 未預期儲存／程式失敗，沿用安全middleware及追蹤識別，不回SQL、連線字串或token |

所有入口回應no-store。已知未配置儲存回503；本輪未細分所有SqlException的暫時性錯誤，不宣稱所有資料庫連線失敗均會轉503。commit結果不明時仍依既有requestId對帳，不盲目換新ID重試。

## 隔離儲存註冊

`VerificationPersistence`配置：Mode預設Unconfigured；明確選IsolatedSql才建立SQL Repository，另必填ConnectionString、ExpectedMachine及正整數IdempotencyRetentionSeconds。沒有正式DB模式或自動migration，沒有預設保存24h。未知mode、不完整隔離設定或目標不符在啟動驗證拒絕，錯誤不包含設定值。

IsolatedSql沿用固定loopback、VerificationMigration、開發帳號與開啟連線後DB／machine比對；外部測試runner另檢查container image／network／volume。憑證由既有私有檔經環境傳入，不寫repo設定檔。API預設仍無正式權限來源，即使儲存已配置也不能因此開放管理功能。

## 建立用例的來源證據與剩餘工作

舊 `QaOpenDataStatFormController.BeforeAddorUpdate` 從ACTIVE=Y的SYS_B_PERIOD及ACTIVE=Y、DISPLAY_ON_OPENDATA屬Current／Test的SBR_REPORT_DISPLAY產生選項（來源hash及定位見本輪evidence）。這是舊UI查詢證據，不能直接當新服務已取得目錄介接、有效期程或權限。

新服務已有明確ReportId與stage欄位，但尚無正式期別／報表目錄adapter。下一輪需實作可信目錄查核及Create用例，拒絕任意表冊識別；不能把測試fixture直接開成管理建立API。期程調整與重開仍依未決Q01；集合增減的業務規則已另行裁定並連結於Get文件，尚未實作，不在Close入口擴張。

## 驗證範圍

ReportConfigApiTests先有26案有效RED（缺入口／未實作應用流程）及1案既有401通過；後測標準錯誤、操作權限、body冒填、直接Application呼叫也驗權與未設定依賴。另追加2案啟動配置拒絕，未記這2案個別RED。

ReportConfigHttpTests經真實TestServer、JwtBearer、MVC filter、Application及正式DI選出的SqlReportConfigRepository對隔離SQL執行，10案包含完成／未完成保留、First／Second、實際actor稽核、拒絕零寫入、filter後撤權、同請求競爭、舊etag、授權後404、實際SQL末段故障回滾及原請求重試。這10案在入口GREEN後追加，沒有個別RED。身份簽章為合成RSA，session及grant來源是替身，設定由fixture建立。

OpenAPI結構檢查與單元測試、隔離正式入口驗證、真實IdentityServer接合及實際業務驗收分開記錄。本輪能支持Close的隔離HTTP入口子斷言；正式provider、完整AC31、獨立複核及WI-07結案仍未滿足。

**原因禁止 emoji**（使用者裁定 2026-11-24）：`reason` 含 emoji 時回 400 REQUEST_INVALID，不寫入；判定同 `EmojiTextPolicy`，見 [pre-upload-check-commands.md](pre-upload-check-commands.md)。
