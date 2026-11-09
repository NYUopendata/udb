# AI 審查儲存契約 v1（W03）

> 2026-11-05：行政1104已依[本批資料修正](administrative1104-data-repair.md)轉為結構化成果與schema version 2。以下保留為舊v1執行器契約，不適用於已修正資料庫；通用執行器升級暫停。

依主文D07–D12、D18–D19及AC09／AC12／AC15。安裝腳本位於 `docker/ulist-import-mssql/06-expertise-review.sql`；由明確選定資料庫的部署步驟執行，CLI run不建表。

## 結構

| 表／欄 | 契約 |
|---|---|
| QC_EXPERTISE_AI_RUN | RUN_ID uniqueidentifier主鍵、RUN_KEY char(64)唯一；範圍／規則／設定JSON及輸入與規則hash不可在續跑時替換；STATUS varchar(24)，開始／結束時間datetimeoffset，操作者nvarchar(12)，SCHEMA_VERSION int。 |
| QC_EXPERTISE_AI_RESULT | RESULT_ID bigint identity主鍵；RUN_ID與QC_RPT_SEQ外鍵，RUN+QC唯一；原文nvarchar(max)、輸入hash、分類／備註狀態、完整結果／選項備註JSON、複核旗標、更新時間與rowversion。 |
| QC_EXPERTISE_AI_ATTEMPT | ATTEMPT_ID bigint identity主鍵、RESULT_ID外鍵；stage／option／attempt唯一，attempt從1開始；Decision選項為空字串，Remarks逐選項。保存request hash、provider ID、狀態、HTTP／錯誤、時間、耗時、usage與費用來源、request/response artifact路徑及hash；未取得資料保持NULL。 |
| QC與QC_LOG新增欄 | IMPORT_BATCH_ID nvarchar(128)、SOURCE_ROW_ID varchar(64)、BASELINE_PERIOD_KEY nvarchar(12)、BASELINE_TEACHER_KEY nvarchar(12)、BASELINE_DATA_SOURCE nvarchar(30)，全部nullable。批次欄與既有BATCH_ID同為Latin1_General_100_BIN2。 |
| QCT與QCT_LOG新增欄 | QC_RPT_SEQ int NULL、AI_RESULT_ID bigint NULL。QCT連QC及AI_RESULT；非空AI來源須有案件且來源同案，LOG不補實體FK。 |

各JSON欄位由ISJSON驗證語法，應用層依版本驗證物件／陣列結構。hash使用char(64)與二進位定序，費用decimal(20,8) NULL，不預設0；usage缺失保留NULL。狀態值及凍結設定內容由後續執行器契約固定，DB不將未知狀態當完成。

所有FK皆NO ACTION，禁止cascade刪除。QCT人工一案多結果保留，不加案件唯一鍵；AI_RESULT另以RESULT_ID+QC_RPT_SEQ唯一鍵供同案FK約束。人工同類防重、A互斥及LOG原子性由W09服務契約驗證，不批次修歷史資料。

查詢索引涵蓋QC批次／待審／ACTIVE、QCT案件／ACTIVE、AI_RESULT作業／狀態、AI_ATTEMPT結果／stage／option／attempt。不得新增OPERATION／ROW_MAP或改既有差異演算法。

## 安裝與回復

- 前置：SQL Server 2016+、DB compatibility 130+，既有QC／QCT及兩張LOG、ULIST_IMPORT_BATCH存在；QC.RPT_SEQ int主鍵及批次鍵型別／定序相容。
- 整份DDL單一交易並取得安裝鎖；不接受外部交易。新物件先建立，新增欄僅NULL，不回填任何歷史列。
- 同版本重入不改資料；遇衝突物件、欄位型別／nullable／identity、索引或FK定義不符即拒絕並回滾，不自動修補不相容結構。停用或不受信任約束不得視為已驗證。
- 既有人工資料與原欄容量保留；HIS_EXPERTISE不擴欄、不截斷。網站舊欄讀寫必須仍可用，真實網站build/test另由W09／W12證明。
- 回滾只退程式、停新RUN，保留所有新增表、欄及證據；不提供DROP或歷史UPDATE腳本。

```mermaid
erDiagram
    ULIST_IMPORT_BATCH ||--o{ QC_TEACHER_EXPERTISE : "已知新案來源"
    QC_TEACHER_EXPERTISE ||--o{ QCT_EXPERTISE_ERROR : "人工多結果"
    QC_TEACHER_EXPERTISE ||--o{ QC_EXPERTISE_AI_RESULT : "同案多次審查"
    QC_EXPERTISE_AI_RUN ||--o{ QC_EXPERTISE_AI_RESULT : "凍結案件集合"
    QC_EXPERTISE_AI_RESULT ||--o{ QC_EXPERTISE_AI_ATTEMPT : "逐次嘗試"
    QC_EXPERTISE_AI_RESULT o|--o{ QCT_EXPERTISE_ERROR : "可空同案來源"
```

圖不替LOG或跨正常／WRONG教師來源補實體FK。正式部署、Windows網站驗收及備份還原演練未完成前，本契約及隔離測試不構成正式切換證據。
