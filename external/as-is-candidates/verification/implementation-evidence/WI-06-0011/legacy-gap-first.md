# 從既有表出發的檢核資料缺口（審查稿）

> 本稿先說明資料放在哪裡、缺什麼，以及能否在原表加欄。這是 WI-06 的設計審查，不是已核定 DDL，也不是正式資料庫變更。現行庫僅唯讀；新表／欄位若實作，採 UDB 大寫底線命名，表間以 UK 與同交易檢查維持關聯，不建立 FK。

## 一個例子：為何需要「學校 × 表冊」資料

一期有 10 張表冊、150 校。既有 `QA_OPENDATA_STAT_AUDIT_FORM` 每張表冊一列，沒有 150 校各自的適用與檢核狀態。`QA_OPENDATA_STAT_AUDIT_RESULT` 只有回報後才有列，無法表示尚未開始或某校無需檢核。若資料提供者只更動甲、乙兩校的其中一張表冊，必須只讓這兩校該表重新檢核，其他 148 校以及甲、乙的其他表保持原狀。

因此需要可查、可唯一約束的「期別＋學校＋表冊」目前狀態。**優先考慮一張同時承擔適用集合成員與目前檢核狀態的表，不拆成 `SchoolBinding`、`CheckCurrent`、`ApplicabilityMember` 三張表。**另一種作法是擴充 RESULT 並為所有適用學校預建未開始列；但 RESULT 目前是回報明細，已有大量重複及無學校鍵舊列，此作法會改變舊表語意與讀取行為，須先證明相容，現階段不列首選。來源資料異動與管理者改變適用集合是不同事件，兩者的版本及稽核仍須分辨。

## 先看結論：每張新表到底做什麼

| 判斷 | 資料歸屬 | 例子 | 為什麼這樣處理 |
| --- | --- | --- | --- |
| **沿用並評估加欄** | `SYS_B_PERIOD` | 第一、二階段起訖及提早結束時間 | 一期本來就在這張表；沒有理由先建只放期別 ID 與日期的側表。 |
| **沿用並評估加欄** | `QA_OPENDATA_STAT_AUDIT_FORM` | 某張表冊的資料版次、Close 與並行版次 | 表冊設定本來就在這張表；先處理既有兩組重複，才談新的業務 UK。 |
| **沿用並評估加欄** | `QA_OPENDATA_STAT_AUDIT_RESULT` | 學校一次檢核意見、完整備註、操作者與資料版次 | 原表本來記回報；新寫入可依版次留下歷史，舊資料不能自動當新狀態。 |
| **沿用並評估加欄** | `QA_OPENDATA_STAT_AUDIT_SIGNATURE` 與 `SYS_B_FILE` | 當前核章組、上傳版次、檔案摘要、刪檔紀錄 | 原表已有校期核章及附件關係；需先驗證舊站讀寫與單檔刪除語意。 |
| **候選新增一張** | 校 × 表冊的適用與目前狀態 | 甲校第 3 表適用且未開始；乙校第 3 表已完成 | FORM 是每表一列；RESULT 只在回報時有列。這是現有表沒有的資料粒度，不是 ID 對照。 |
| **條件性新增** | 稽核事件、重送回執、通知嘗試 | 誰撤回、同一請求是否已處理、每次派送結果 | 先找既有共用能力。只有缺少同等紀錄與保證時，才各建一張；不能預設全部都要。 |

以上是資料歸屬建議，**尚未核准任何新增表或 ALTER**。候選表的欄位應直接描述業務事實，例如 `IS_APPLICABLE`、`CHECK_STATUS`、`DATA_REVISION`、`CURRENT_RESULT_RPT_SEQ`、`TRX_DATE`；若只有數個 ID、沒有獨立生命週期與業務資料，就不應獨立成表。新欄及新表名稱採 UDB 大寫底線；不建實體 FK，仍須用 UK、交易內查核與併發控制維持一致。

## 既有主表逐張對照

| 既有表與已知現況 | 已確認功能缺口 | 優先作法 | 仍須證明的風險 |
| --- | --- | --- | --- |
| `SYS_B_PERIOD`：期別鍵、學年學期、有效旗標；沒有 First／Second 開關窗 | 第一階段學校、第二階段作業小組各有截止；管理者可提前結束；截止後保留未完成 | **優先評估加欄**：兩階段開啟、截止及提前結束時間，並記版本。每張表冊的 Close 仍屬 FORM | 此表為共用期別主檔，須核對其他系統寫入及表責任；若不能擴充，才保留一張階段政策表。不能從學年學期推導時間 |
| `QA_OPENDATA_STAT_AUDIT_FORM`：`PERIOD_KEY`、`SECTION`、`FORM_KEY`、`CHECK_STATUS`；現行 886 列有 2 組有效 `(PERIOD_KEY,SECTION,FORM_KEY)` 重複 | 表冊作業的精確 ID、資料版本、Close 時間與並行版本；同名歧義不能猜哪列正確 | **優先加欄**保存新作業的版本／Close／資料來源；API 資源 ID 可直接採舊 `RPT_SEQ`。既有歧義列隔離審查，資料修正由資料單位提供；新寫入先查重，待舊重複處置後再評估業務 UK | 舊 UK 包含 `CHECK_STATUS`，不足以保證一個期別階段表冊只有一筆；不能在未清理既有資料前硬加新 UK，也不靠另一張全 ID 對照表掩蓋歧義 |
| `QA_OPENDATA_STAT_AUDIT_RESULT`：表冊鍵、學校鍵、狀態、200 字備註及 `TRX_*`；現行 69,230 列皆 `ACTIVE=Y`，893 組表冊鍵＋學校鍵重複，2,208 列學校鍵為 NULL | 新回報要有精確 FORM 列、資料修訂、完整備註、實際 IdentityServer actor、回報版本；撤回須保留舊回報 | **優先評估加欄**於新寫入列，逐次新增 RESULT 而非覆蓋內容；完整備註、精確 FORM `RPT_SEQ`、資料／回報版本、actor 與 request 追蹤可在原列保存。撤回時將目前列失效並以操作稽核記撤回；目前指標存下述「學校×表冊」表 | 既有 69,230 列不能以 `ACTIVE=Y` 當新規則的目前完成，也不能替 NULL 學校猜歸屬；要核對舊站並行寫入、舊 `RESULT_LOG` 及撤回讀取，否則另設不可變歷史表 |
| `QA_OPENDATA_STAT_AUDIT_SIGNATURE`：期別、學校、`HAVE_FILE`；現行 1,251 列中 929 列 `SECTION` 為 NULL | 校期要求版本、目前適用集合版本、目前有效核章組及完成推導；零適用／未上傳學校也需要根狀態 | **優先評估加欄與初始化校期列**，保存要求版本與目前核章組指標；舊 `HAVE_FILE` 只作舊顯示，不可當有效核章判準 | 929 筆舊列沒有階段，不得自動當 First；須核對同校同期新 First 列與舊站查詢相容及歷史；若無法安全共存，才另建校期根狀態表 |
| `SYS_B_FILE`：`DATA_KEY`、檔名、路徑、大小；現行 1,297 筆均能透過 `DATA_KEY` 對到核章鍵 | 同校多次完整核章組、組版次、每檔摘要／必要性、單檔刪除內容後保留摘要與紀錄 | **先評估加通用欄位**：檔案組版次、摘要、必要檔標示、內容刪除時間與儲存狀態；核章主檔指向目前組。舊檔仍保留歷史，未刪內容不清理 | `SYS_B_FILE` 是共用表且 `FILE_PATH` 必填，舊刪除流程會刪實體檔與 FILE 列；若不能安全改成「只刪內容、保留摘要」，才需要專屬核章檔證據／提交表。外部檔案與 SQL 無跨系統原子交易，需待清理對帳 |
| `QA_OPENDATA_STAT_AUDIT_NOTIFY`：學校、期別、催辦類型與累計次數 | 每次派送的 QUEUED／ACCEPTED／FAILED／UNKNOWN、測試帳號及重試對帳 | **需逐次紀錄**；原表保留舊彙總。一張新通知嘗試明細表有必要，因原表現有 UK 是每校期類型一列，不能容納多次嘗試 | `NOTIFY_COUNT` 不能冒充成功寄送數；先核對 k3s notification API 與測試環境，禁止正式寄信 |
| `SBRD_UNIVERSITY_MTL`、`SYS_B_USER` 及既有 `*_LOG` | 學校 UK 可識別學校；舊帳號鍵不能代表 IdentityServer 主體；LOG 是舊異動快照，未必等於新業務事件 | **沿用主表與舊 LOG**；學校 API ID 可由唯一學校鍵規範化，不建 `SchoolBinding`。另需跨操作的實際 actor／request 稽核 | 唯讀查證 196 個學校鍵轉小寫後無碰撞；未來新增鍵仍需驗證。不能因舊 LOG 存在就假設回報、核章、解鎖、刪檔全有完整事件 |

## 真正需要另有紀錄的資料粒度

| 粒度／用途 | 為何原表加欄不夠 | 最少的新表方向 |
| --- | --- | --- |
| **每校每表目前狀態與適用性** | FORM 一列涵蓋多校；RESULT 在未回報、零適用時沒有列，且既有重複／NULL 學校不可直接重算 | 一張 `QA_OPENDATA_STAT_AUDIT_SCHOOL_FORM` 候選，含期別、學校 UK、表冊唯一識別、`IS_APPLICABLE`、`CHECK_STATUS`、`DATA_REVISION`、`CURRENT_RESULT_RPT_SEQ`、世代與 `ROW_VERSION`。移除後重加建立新世代並回未開始；歷史由 RESULT 與稽核保留。物理 `RPT_SEQ` 可識別舊 FORM 列，惟業務 UK 須先處理既有重複 |
| **跨操作稽核** | FORM／RESULT／SIGNATURE／FILE 的 LOG 不共用 IdentityServer issuer／subject、requestId、前後版本 | 一張共用 `QA_OPENDATA_STAT_AUDIT_EVENT` 候選；與成功的主表變更同 SQL 交易。不能存 token、檔案內容 |
| **API 重送回執** | 舊表沒有「同主體＋操作＋目標＋requestId」及 payload 摘要；回執有到期，與永久稽核生命週期不同 | 一張共用 `QA_OPENDATA_STAT_AUDIT_REQUEST_RECEIPT` 候選；也可接既有等價共用服務，接通前不新增同功能的第二套 |
| **通知逐次嘗試** | NOTIFY 只有彙總，不能區分接受後失聯和真正失敗 | 一張 `QA_OPENDATA_STAT_AUDIT_NOTIFY_ATTEMPT` 候選；待通知 WI 接線時實作 |

核章提交組、批次部分成功、管理解鎖、外部來源異動等尚須逐操作盤點：若舊 SIGNATURE／FILE 加欄與 LOG 可完整保存組版次及單檔刪除紀錄，便不加對應新表；若無法滿足已確認的歷史、並行或失敗回復判準，才新增最小一張具明確資料粒度的表。**不以「目前原型已建表」作為必要性理由。**

## 對目前 v5 十張側表的處理

| v5 側表 | 新判斷 |
| --- | --- |
| `SchemaMigration` | 保留升版帳本；不是業務表。 |
| `SchoolBinding` | 以既有學校 UK 取代；不再建全 ID 對照。 |
| `PeriodBinding` | 期別 API ID 候選用舊 `RPT_SEQ`；正式 `IPeriodCatalog` 目前仍未接合，先證明外部名稱及來源穩定性。 |
| `ReportBinding` | 表冊 API ID 候選用舊 FORM `RPT_SEQ`；2 組有效重複另行對帳，不用對照表假裝唯一。 |
| `CheckCurrent` | 收斂為「每校每表」紀錄，與適用性合併，刪掉純為 FK 重複的欄位。 |
| `ResponseHistory` | 先證明 RESULT 新列加欄與共用稽核能否保存完整歷史／撤回；符合才移除，不能直接刪。 |
| `StageWindow` | 優先評估在 `SYS_B_PERIOD` 加欄，視共用主檔責任與相容性決定。 |
| `SchoolState` | 優先評估在 SIGNATURE 加欄，視 929 筆 `SECTION` NULL 的舊列及初始化相容性決定。 |
| `AuditEvent`、`IdempotencyRecord` | 功能粒度保留；改 UDB 命名並移除 FK，或接已存在等價共用基礎設施。 |

## 查證與停止線

- 舊表欄位與 UK：`Docs/ERD/IP_114_PRODUCTION/tables/`、`local-db/reference-schema.sql`、`read-only/snapshot.json`；FILE↔SIGNATURE 關係再以現行庫聚合 SELECT 確認 1,297／1,297 筆可匹配，沒有輸出檔名或逐校值。
- `slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs` 上傳後設 `HAVE_FILE=Y` 並寫 `SYS_B_FILE.DATA_KEY`；`System/SysFileController.cs` 刪檔時刪 FILE 列並可能設 `HAVE_FILE=N`。這是舊流程事實，不作新完成規則。
- 在進行任何 ALTER／DROP 前，先對每個候選加欄核對舊站讀寫、nullable 舊列、UK 衝突、表責任與回退；資料修正由資料單位另行提供，不在遷移中猜補。正式資料庫仍唯讀；此稿沒有套用 DDL，全部正式 API 驗收仍未完成。
