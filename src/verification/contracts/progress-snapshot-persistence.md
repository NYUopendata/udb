# 校級進度證據的 schema v5

WI-07-0013 在授權的 `VerificationMigration` 專用容器增加 [005-school-progress-evidence.sql](../src/IP.Verification.Infrastructure/Migrations/005-school-progress-evidence.sql)。前輪所指出的結構缺口見[可信讀取用例](school-progress-read.md)；本輪只完成資料結構與 migration 驗證，**尚未接合管理命令、SQL 進度 Reader、核章上傳或 HTTP**。

## 適用集合保留每一版

| 結構 | 鍵／責任 |
|---|---|
| SchoolApplicabilityRevision | 期別＋學校＋ApplicabilityRevision；完整集合的 ExpectedReportCount、EstablishedAtUtc、可信 SourceRevision |
| SchoolApplicabilityMember | 期別＋學校＋ApplicabilityRevision＋CheckId；該版集合成員，FK 指向同版 header 及同校期 ReportCheck |
| SchoolVerification.CurrentApplicabilityRevision | 可空的目前集合指標，複合 FK 只能指向同校期的版本 |

舊集合版本與成員保留。移除表冊時建立新的集合版本並切換目前指標，不刪除原 ReportCheck 或回報歷史。改為零適用時，建立 ExpectedReportCount=0 的明確 header 與空成員集合；**目前指標為 null 是未知，不能當作已知零適用**。其他校期的集合不受此表示方式影響。

ApplicabilityRevision 是適用集合的版本，與每次回報也會增加的 RequirementRevision 分開。Reader 須取得目前集合後，以同一校期 RequirementRevision 組裝各表進度事實；不能把成員最後異動版本當成目前核章要求版本。

ExpectedReportCount 與實際成員數必須一致；FK／CHECK 不會自動證明這個跨列條件。後續管理命令必須在同一交易建立完整 header＋members、更新校期要求版本、失效核章／確認解鎖、稽核及切換目前指標；Reader 仍需核對筆數，缺漏則回資料不可用。不能把直接寫一個 count 當作已驗證全校分母。

## 核章觀測證據與未知狀態

SchoolSignatureEvidence 保存期別、學校、EvidenceId、ObservedRequirementRevision、可空的 SubmittedRequirementRevision／SubmissionReference、VerifiedAtUtc 與 SourceRevision。SchoolVerification.CurrentSignatureEvidenceId 以同校期複合 FK 指到所選證據。

| 持久狀態 | 可以表達的事實 |
|---|---|
| 目前證據指標 null | 未取得足夠核章證據；不是未上傳 |
| 已選證據，提交版本及參照皆 null | 可信伺服器來源已查證該觀測要求版本沒有提交 |
| 已選證據，提交版本及參照皆有效 | 可信來源觀測到提交；仍需要求版本相符、所有表完成及可靠附件等條件才能滿足核章 |
| 提交版本小於觀測要求版本 | 留存較舊提交的事實，不滿足目前核章要求 |

提交版本為正且不得大於觀測版本；提交版本與參照必須成對，非空參照不能是全空格。EvidenceId 不得為空 UUID，SourceRevision 必填非空，VerifiedAtUtc 必填，沒有用資料庫現在時間替未知來源補觀測時間。觀測時間是否合理、來源是否可信及附件是否可靠仍由後續用例驗證。

EvidenceId 與 SubmissionReference 都不是下載能力或客戶端提供的完成證明；SourceRevision 也不能由客戶端自報成為權威。此表保存伺服器證據，不是附件本體或完整核章提交模型。沒有真實提交／檔案驗證時不得建立假的有效證據；WI-10／11 仍須提供正式提交、附件保存、撤銷／失效及可靠性驗收。

核章要求版本改變後，舊觀測版本與目前校期不符時不能沿用成當次證據。可信來源需重新查證，或由有足夠事實的命令在同一交易產出新版本證據；Reader 不自行把舊觀測版本改寫成最新版本。歷史證據保留，不覆寫舊提交事實。

## 升版與一致性界線

v1–v4 腳本 bytes／hash 不變。v5 新增三張表及兩個可空指標；沒有回填任何集合、核章或時間。既有校期、表冊、完成結果、回報歷史、rowversion 與先前 migration 紀錄保留。帶資料 v4 升版時，新增指標全部仍為 null，且三張新表為空。

migration 沿用 Serializable＋transaction applock；新增物件、FK 與版本紀錄同交易。CREATE_TABLE 或 ALTER_TABLE 中途故障會回滾本次 DDL，之後可重試。重複套用驗證 schema 與腳本雜湊，不重寫既有版本紀錄。

目前共 11 張表，其中 10 張是業務表。空庫回退會先鎖住並確認全部業務表為空，解除目前指標 FK 後依相依次序刪除；非空時拒絕，不能清空歷史以通過回退。沒有正式資料庫模式或自動啟動 migration。

FK 防止跨校期或懸空指標、刪除仍被目前指標／歷史集合參照的資料；PK 防止重複版本與成員。這不等於 DB 層不可變稽核：本地 db_owner 仍能更新資料，後續 Repository 只追加路徑與正式最小權限必須另驗。

既有低階回報 Repository 尚未加入目前適用集合與核章鎖定守衛，仍未註冊學校回報 HTTP；不能因本次升版就將其公開。適用集合管理、回報、核章上傳及解鎖需要共同校期交易與一致鎖順序，後續按 WI 接合。

## 實際驗證

23 項新增 SQL 案例先因最新版本仍是 v4 失敗，既有 155 項通過；這證明 migration 交付缺失的 RED，不宣稱各新約束已單獨完成 RED。實作後驗證：

- 帶完成與回報歷史的 v4 正常升版，以及 CREATE_TABLE／ALTER_TABLE 故障、回滾、重試；舊資料、rowversion 與 v1–v4 紀錄不變。
- 新集合排除表冊或變成零適用時，原集合成員、表冊與回報歷史保留。
- 未知、查無提交、相符提交、舊版本提交可分開表示；歷史證據保留。
- 17 項資料約束案例：重複成員、跨校、缺版本／懸空指標、禁止刪除目前參照、無效版本／來源／提交參照等。
- 非空拒絕回退；清除本測試 fixture 後空庫回退及重建。既有升版／並行套用／漂移拒絕案例一起回歸。

測試使用合成來源標記與提交參照，沒有真實上傳檔案或正式資料。完整命令、逐案結果及 schema hashes 見 [WI-07-0013](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0013.json)。不能把 SQL 結構通過當作校級進度 API、附件可靠性、業務驗收或獨立複核已通過。
