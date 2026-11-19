# WI-06：既有表加欄與側表收斂的相容性查證

本輪接續 [舊表缺口審查稿](../WI-06-0011/legacy-gap-first.md)。以下是從舊站讀寫程式、既有 View、唯讀資料輪廓與隔離庫交易探針取得的證據；**不是已核定 DDL，也沒有寫入現行資料庫**。前稿的「先評估加欄」是待查選項，本稿修正其中三項過度樂觀的假設。

## 三個影響新表去留的相容性限制

| 資料 | 舊站實際路徑 | 對加欄／減表的影響 | 目前結論 |
| --- | --- | --- | --- |
| `SYS_B_PERIOD` | `PeriodController` 使用共用 `SysPeriodService`；非檢核模組亦讀期別（例如 `SwipEntityService` 與匯入工具）。檢核清單的期別選擇也直接讀此表。 | 第一、二階段各有開關窗與提前結束，這是檢核業務政策，不是共用學年學期的固有屬性。若加在 PERIOD，兩階段多欄位及版次會污染所有期別，並由共用主檔承擔非本模組的生命週期。 | **保留一張階段期程政策表較合理**。它的主鍵是期別 UK＋階段，主要欄位是開啟、截止、提前結束及併發版本；雖欄數少，卻有獨立業務事實。先前「沒有理由建側表」的說法撤回。正式表責任仍需 DBA 複核。 |
| `QA_OPENDATA_STAT_AUDIT_RESULT` | `QaOpenDataStatFormAuditService.GetProcessingAuditForm` 第 115、123 行讀取**全部** RESULT，再按表冊鍵及 `TRX_USER_KEY` 配到清單，沒有過濾 `ACTIVE`。另一個 `QaOpenDataStatAuditResultService` 第 39–42 行只讀 `ACTIVE=Y` 且操作者仍為有效舊帳號的列。 | 若每次修訂都往 RESULT 追加一列，即使把舊列標成 `ACTIVE=N`，第一條舊讀取路徑仍會看到兩筆，顯示與統計可能錯誤；只更新一列則無法保留不可變的完整歷次意見及 IdentityServer 操作者。 | **保留一張回報歷史表的候選**，舊 RESULT 暫作相容的目前列，新歷史逐次記完整備註、版本、actor 及撤回；需由新 API 的目前狀態表決定生效版本。若舊站入口停止讀寫並完成切換，可再評估把歷史搬回擴充 RESULT。前稿「逐次新增 RESULT 即可」不成立於並行期。 |
| `SYS_B_FILE` | `SysFileController.ServiceDeleteCommit` 第 46–48 行先刪實體內容，再呼叫 `Service.Delete` 刪 FILE 列；第 49–59 行在無檔時更新 `SIGNATURE.HAVE_FILE`。 | 給 FILE 增加摘要及刪除時間欄，仍會隨舊刪除路徑失去資料列。新需求要求單檔刪內容、永久留摘要與刪除紀錄，舊 `SYS_B_FILE_LOG` 未含摘要。 | **專屬核章檔事件／墓碑紀錄有必要的強證據**，除非先改造所有刪除入口並驗證舊站相容；不把 `HAVE_FILE` 當完成真值。要再判斷可否在一張提交歷史表同時容納組版次與檔案墓碑，避免兩張重疊表。 |

## 其餘舊表的歸屬

| 既有表 | 判斷與原因 |
| --- | --- |
| `QA_OPENDATA_STAT_AUDIT_FORM` | `FORM_VIEW` 明確投影欄位，且只顯示 `CHECK_STATUS='Processing'`。新資料版本與 Close 時間可以先作 nullable 加欄；已關閉表冊須從原表讀取，不能只查舊 View。現行 886 列中有 2 組有效 `(PERIOD_KEY, SECTION, FORM_KEY)` 重複；新增業務 UK 前須由資料單位處理或建立受控的新版適用範圍，不可任選舊列。 |
| `QA_OPENDATA_STAT_AUDIT_SIGNATURE` | 可考慮加需求版本與目前核章組指標，但 1,251 列中有 929 列 `SECTION=NULL`；舊站以 `ENTITY_STATUS='Processing'` 選學校時不按期別或階段限制。不能把舊 NULL 猜為第一階段，亦不能假定新增校期列不影響舊站選單。校期根狀態是否獨立，需用含舊列的相容性情境證明。 |
| `QA_OPENDATA_STAT_AUDIT_NOTIFY` | 只有每校期類型的彙總及 `NOTIFY_COUNT`；逐次派送需要獨立粒度，新增嘗試表有理由。舊表保留彙總，不以次數推論派送成功。 |
| `SBRD_UNIVERSITY_MTL` | `UNIVERSITY_KEY` 已有 UK；不需 `SchoolBinding`。期別與 FORM 的純 ID 對照表也須先證明外部 API ID 無法直接取既有穩定鍵，否則刪去。 |

目前優先的最小增強不是「所有東西都加側表」：舊 FORM、RESULT、SIGNATURE 與 FILE 繼續承擔既有主資料；新表只用於**階段期程、校×表目前適用與狀態、不可變回報／核章檔歷史、必要的稽核與重送回執**等舊表無法安全表示的粒度。通知嘗試在對應 WI 驗證。每張候選表都要列出業務欄位、生命週期、原表不能承擔的具體原因；純 ID 對照表先列為刪除候選。以上仍需決定正式命名與每張表的 UK；不用實體 FK，需在同一 SQL 交易檢查來源列存在、範圍及版次。

## 本地加欄探針與限制

對固定容器 `VerificationLegacyEnhanced`、已驗證 v5 隔離庫，以一個 SQL 交易暫加 FORM 的 `DATA_REVISION`／`CLOSED_AT_UTC` 與 RESULT 的 `FORM_RPT_SEQ`／`FULL_COMMENT`／`ACTOR_ISSUER`／`ACTOR_SUBJECT`，均為 nullable。使用**省略新欄**的舊式 INSERT 分別寫入 FORM、RESULT，均成功且新欄為 NULL；舊 `QA_OPENDATA_STAT_AUDIT_FORM_VIEW` 查詢可編譯。最後 rollback，重新核對 v5 完整 schema 指紋與升版帳本，與探針前同為 `8540a3dfb75a43da9276a67d6fc3e5d5ec294f49cba5f210adb4544f587f7df1`。探針未連現行庫、未保留 fixture。

這只證明**可空加欄與這兩個舊式 SQL INSERT 的結構相容**；未證明 EF6 所有讀寫、實際舊資料、並行舊站、核章檔案生命週期或正式 API 驗收。現行唯讀 snapshot 另顯示 10 筆有效 RESULT 找不到 FORM、2,218 筆找不到學校、9 筆 `HAVE_FILE=Y` 卻沒有附件 metadata；這些都要在來源對帳中列缺口，不自動修補。

## 接續實作門檻

1. 在空隔離庫以 UDB 大寫底線命名，設計最小表與舊表 nullable 加欄；只用 UK、交易驗證及版本檢查，移除 v5 原型的 FK 與純 ID Binding。先提供完整 DDL 差異、帶資料升版及回退規則。
2. 使用合成但具代表性的舊列驗證：同校多次 RESULT、`SECTION=NULL` 核章、同名 FORM、上傳後刪一檔、資料提供者只異動部分學校；失敗時主資料、歷史、稽核同交易回復。
3. 將新持久化接到現行 HTTP 使用的 `IPreUploadCheckRepository` 與一致讀取路徑，核對 IdentityServer 操作者、ETag、部分成功及來源版本；隔離測試不能替代正式資料與獨立複核。

來源：`IP_Web.Service.ReportVerification/QaOpenDataStatFormAuditService.cs`、`QaOpenDataStatAuditResultService.cs`、`slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs`、`System/PeriodController.cs`、`Verification/QaOpendataStatAuditSignatureController.cs`、`local-db/reference-schema.sql`、`local-db/catalog-constraints.sql`、`read-only/snapshot.json`。
