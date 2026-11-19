# 隔離持久化基礎

WI-06-0001：依[資料責任及約束](../../../external/as-is-candidates/verification/review/04-data-and-acceptance.md)建立第一階段候選schema與可執行.NET migration。這不是正式切換DDL或已升格模型；目前只套用到使用者授權的 `VerificationMigration` 容器資料庫。

**目前狀態（WI-06-0003）**：本地原型已累積 18 版 migration、25 張 `verification` 表；下方 v1～v6 段落保留各輪當時的設計與測試紀錄，不能把其中的「最新」表數視為目前現況。使用者已指定以 legacy 主表為基礎、增加表完善能力；現有 25 張新表沒有直接沿用舊表，須依[結構差距與轉向方案](../../../external/as-is-candidates/verification/implementation-evidence/WI-06-0003/README.md)重新設計後，才能作正式 schema 驗收。現行資料庫只讀，未在該庫套用此 migration。

## 資料責任與關聯

| 表 | 鍵與責任 | 本輪約束 |
|---|---|---|
| SchemaMigration | Version；migration腳本及實際schema雜湊、套用時間 | WI-06-0001 初版承認依序版本1–6；目前原型已至v18，仍以腳本hash及最新schema雜湊拒絕未知結構或自動接管 |
| VerificationStage | period＋first/second | 固定UTC開放／截止，開放必須早於截止；rowversion；版本4保存成對建立時間／來源revision，既有未知值留null |
| ReportConfig | period＋config；period＋stage＋report唯一 | FK指向同一期階段；OPEN／CLOSED與關閉時間一致；rowversion |
| SchoolVerification | period＋school | 核章要求revision為正整數；rowversion保存校期版本；v5新增可空的目前適用集合／核章證據指標 |
| SchoolApplicabilityRevision／SchoolApplicabilityMember | 校期＋集合版本／check | 完整集合header與成員；保留舊版，FK限定同校期 |
| SchoolSignatureEvidence | 校期＋EvidenceId | 可信核章觀測及提交版本／參照；不存在證據仍為未知 |
| PeriodSchoolRoster／PeriodSchoolRosterRevision／PeriodSchoolRosterMember | 期別＋名單版本／school | v6獨立完整名單及統計代碼；保留未知與明確零校、同期間FK及舊版歷史 |
| ReportCheck | period＋school＋check；另以period＋school＋report唯一 | 第一階段有效作業；PENDING／COMPLETED與目前回報參照一致；rowversion |
| CheckResponseHistory | period＋school＋check＋responseRevision | 資料版本、原始備註、issuer／subject／舊帳號鍵、UTC時間；FK指回同一check |
| AuditEvent | AuditId | 實際操作者、操作、資源、前後rowversion、原因、requestId及UTC時間 |
| IdempotencyRecord | KeyHash | 保存完整主體／操作／目標／requestId及payload hash、回應JSON、建立與到期時間 |

```mermaid
erDiagram
    SchoolVerification ||--o{ ReportCheck : applies
    ReportCheck ||--o{ CheckResponseHistory : history
    CheckResponseHistory o|--o| ReportCheck : current_response
```

兩個FK方向確保目前有效回報不能指到其他校期或表冊；先建立PENDING check，再新增歷史，最後指向該歷史即可於同交易完成。撤回或資料異動可解除目前參照，歷史另外保留。此處描述schema責任；[回報持久化](response-persistence.md)已有實際SQL交易驗證，完整撤回／供數命令另依對應切片。

完成歸屬沒有actor鍵，不因填表人不同增加作業。Second沒有借用此表；其任務粒度尚待X08。期程／ReportConfig已由WI-07-0002追加；來源鍵映射、核章提交／檔案、解鎖、批次結果及通知資料於對應切片補上，不從legacy表名直接複製。

## 技術綁定與未決項

- 新period／school／check／report識別採既有候選name的ASCII、長度63與區分大小寫儲存；ReportId是新目錄識別，不是把舊來源鍵截短後塞入。正式來源鍵映射仍待對帳。
- dataRevision、備註、issuer、舊帳號鍵以Unicode文字保存，不設定任意業務字數上限。操作64及name256為目前已列舉操作與完整resource name的儲存容量，不代表任意輸入可直接寫入；Application仍須精確驗證。
- rowversion是SQL Server產生的8-byte並行版本，不是時間或連續業務序號；回滾亦可能留下序號間隔。HTTP etag轉碼及衝突回應於Repository／API切片驗證。
- UTC欄位使用datetime2(7)及SYSUTCDATETIME，不能用來猜測legacy文字時間的時區。
- 冪等KeyHash預定涵蓋issuer＋subject＋operation＋target＋requestId；完整欄位保留供碰撞／範圍核對。語意payload hash、鎖定、重送結果與到期紀錄處理已有[Repository實作](response-persistence.md)，正式保存期及完整API政策仍待核定。ExpiresAtUtc必填且晚於建立時間，**沒有把24小時提案設定為預設**；測試用一天只是合成fixture。
- FK與CHECK不代表所有業務不變式已完成。歷史／Audit的不可變性仍須Repository只追加與後續最小寫入權限落實；本地migration帳號為db_owner，不能宣稱已有不可竄改稽核。

## 目標防護與migration

`run_sql_tests.py` 沿用既有local-db工具驗證container label、固定image digest、volume、專用network與loopback port，再將私有憑證經子程序環境交給.NET；不輸出或提交憑證。`IsolatedSqlDatabase` 僅接受 `127.0.0.1,14339`、`VerificationMigration`、開發帳號，拒絕其他DB、sa、整合驗證、附加檔案及failover。連線後再次核對DB_NAME、container machine與READ_WRITE，才交給migration。它沒有正式資料庫連線路徑。

migration使用Serializable交易及transaction-owned sp_getapplock序列化。DDL、metadata fingerprint與版本紀錄同交易；建立中途失敗不留下半套物件。腳本嵌入組件，SQL identifiers來自固定manifest，不接受用戶輸入DDL。

重複套用核對腳本hash與實際schema fingerprint，保留原本套用時間。fingerprint含本schema物件、欄位、索引、FK、CHECK、default與SQL module定義，完整串接SQL FOR JSON多段結果；不包含資料值、object id或變動時間。它是漂移檢查，不是抵抗db_owner改寫紀錄的密碼學稽核。

`RevertEmptyAsync` 先核對版本與結構，再鎖住目前原型的二十四張業務表檢查無資料，才刪除本module二十五表及schema。任一業務資料存在便拒絕，禁止為回退清空資料；有資料時須採保留資料的後續migration或經核定備份恢復。未知／漂移結構不自動修復。此回退能力限隔離原型，不代表舊表增強方案的回退設計已驗收。

## 驗證與執行

從repository根目錄：

```sh
dotnet build src/verification/Verification.slnx --nologo
dotnet test src/verification/Verification.slnx --no-build --nologo
dotnet build src/verification/Verification.Sql.slnx --nologo
python3 src/verification/tools/run_sql_tests.py --results-directory /tmp/verification-sql-results
```

SQL測試使用獨立solution與真實專用SQL Server，沒有skip或in-memory替代；缺環境會失敗，不能算PASS。一般API solution不包含SQL tests，因此只跑一般dotnet test不代表已跑SQL驗證。migration不註冊到API啟動；各API入口後續的實作狀態以對應契約、程式及 goal state 為準，本文件的早期入口清單不作目前完成宣告。

SQL案例包括防止錯誤target、machine不符拒絕、重複套用、空schema回退再套用、兩個並行migration、結構漂移與復原、非空拒絕回退、唯一報表／外鍵／有效狀態／JSON約束，以及建立ReportCheck時注入DDL失敗後整體回滾再重試。DDL故障trigger只在本容器本DB短暫存在，finally移除；中斷恢復須先核對並清除本次具名測試trigger，不能盲目重建環境。

合成constraint資料於測試交易回滾；非空回退案例只清除自己以隨機fixture鍵新增的那一列。WI-06-0001 當輪曾核對十四表、十三張業務表與六筆 migration 紀錄；目前原型表數與版本見頁首及 WI-06-0003 的容器對帳。測試不清除其他資料、不重置容器。

本文件的migration證據涵蓋.NET實際SQL路徑與schema測試。後續[Repository證據](response-persistence.md)已涵蓋回報／歷史／校期版本／稽核／冪等同交易、兩次更新、同etag競爭及中途故障重試；完整HTTP、期程／核章並行、正式授權與獨立複核仍未完成。只能支持AC06／07／14的骨幹子斷言，WI-06維持PARTIAL。

參考：[SQL Server rowversion](https://learn.microsoft.com/en-us/sql/t-sql/data-types/rowversion-transact-sql?view=sql-server-ver15)、[sp_getapplock](https://learn.microsoft.com/en-us/sql/relational-databases/system-stored-procedures/sp-getapplock-transact-sql?view=sql-server-ver17)，查閱日期2026-11-18。版本與交易語意採官方文件，業務約束仍以M／BR／AC為準。

## WI-07-0002 前進升版

版本1腳本保持原始bytes與hash；版本2僅增加VerificationStage／ReportConfig，保留所有既有完成、歷史及版本1紀錄。缺期程的舊校期不會自動獲得開放期間，回報會拒絕ConfigurationMissing。升版前先核對現況與版本1結構hash，成功後新增版本2紀錄；失敗回滾新DDL，原資料不變。最新版本後重複套用不重寫歷史紀錄。詳見[期程與Close](period-and-close.md)。


## WI-07-0008 階段建立 metadata

版本3已保存ReportConfig的DisplayOrder／CreatedAtUtc／CatalogRevision；版本4新增VerificationStage的CreatedAtUtc／CatalogRevision及成對非空、revision非空字串約束（Application另拒絕全空白）。前3版腳本不改，既有階段未知建立歷史不回填；不改既有時間或rowversion。版本3升版與注入ALTER_TABLE失敗／回滾／重試均有實際SQL證據，原紀錄與表冊狀態保留。版本4當時為八表，見[初始期程交易及驗證](initial-stage.md)。正式核章、授權來源與部署驗收尚未完成。

## WI-07-0013 校級進度證據

v5增加版本化完整適用集合與核章觀測證據，舊校期指標保留null，不回填為免檢或無提交。帶資料升版、故障回滾與保留歷史驗證見[校級進度證據schema](progress-snapshot-persistence.md)。當時尚未接合進度SQL Reader；後續Get已接合SQL及HTTP，管理寫入或正式核章檔案仍待完成。v5當時為十一表。

## WI-07-0018 期別學校名單

v6只新增三張名單表，保留v1–v5全部腳本及既有資料，不從回報或校期列推定完整名單。v6當時的schema為十四表；名單根、完整版本或歷史任一存在都拒絕空庫回退。legacy統計代碼來源、候選結構、授權前後完整計數界線及故障回復見[期別學校名單持久化](period-school-roster.md)。SQL List及正式名單建立仍待實作／驗收。
