# 第一階段回報的原子持久化

WI-06-0002，消費[既有候選schema](persistence.md)；本輪沒有改DDL或增加HTTP業務入口。Application的 `IReportRepository` 定義讀取與回報持久化契約，Infrastructure的 `SqlReportRepository` 實作實際隔離SQL交易。它不是完整Respond用例：WI-07-0002已整合固定期程及Close交易防護；授權、核章鎖定與允許重驗範圍仍須在後續Application命令及一致交易界線整合，API目前未註冊此Repository。

## 輸入與回傳

輸入為可信 `VerificationActor`、精確First ReportCheck name、必填etag、dataRevision、原始comment與可選UUIDv4 requestId。actor另行傳入，不從請求body解析。Repository檢查必要身分欄位、name／etag／requestId結構；它不把具備actor物件視為已完成資源授權。

etag目前以SQL rowversion的8 bytes轉成標準Base64並加雙引號。這是儲存綁定，用戶須當不透明字串；無效／缺少／非canonical格式為輸入錯誤，不修剪或容忍變體。備註空字串仍可成功；Unicode、引號及SQL形似文字均作參數值保存，不改寫原文。

| Repository結果 | 意義／後續HTTP映射依既有契約 |
|---|---|
| Committed | 本次交易成功；回傳這次不可變成功receipt |
| Replayed | 保存內相同語意重送；回原receipt，沒有再寫資料 |
| NotFound | 目標校期或表冊不存在；上層須先驗權才可對外映射404 |
| VersionConflict | etag不是目前版本；對應ABORTED |
| DataRevisionConflict | 持目前etag但dataRevision不符；對應FAILED_PRECONDITION |
| ConfigurationMissing／PeriodNotOpen／PeriodClosed／ReportClosed | 缺明確First設定、尚未開放、已截止或指定表冊已Close；新回報不寫入，HTTP接合另驗 |
| RequestIdReused | 保存內同主體／操作／目標／requestId卻不同語意；對應INVALID_ARGUMENT |

receipt保存name、提交後etag、資料版本、回報revision、校期核章要求revision、實際actor、comment及UTC時間。這是儲存結果，不是已核定完整ReportCheck HTTP DTO。較舊receipt被重送時仍回該次結果；讀取目前資源需另用Read，不能把歷史成功當成目前最新狀態。

## 交易順序與一致性

1. 開啟既有受防護的專用SQL連線，開始Serializable交易並啟用XACT_ABORT。
2. 寫入先讀不可變report綁定，於交易中依序保留First期程、表冊設定讀鎖，再取得校期XLOCK及存取該表；重新核對綁定。Close依相同順序取得期程讀鎖及設定XLOCK，與回報序列化。一般讀取於Serializable交易保留校期讀鎖。這讓同校不同表共用核章要求版本，也避免讀者與寫者以相反順序升級校期／表冊鎖。
3. 讀取SQL Server UTC時間。若有requestId，鎖住完整去重鍵對應紀錄；保存內重送先於舊etag判定，仍由上層先完成每次授權。
4. 非重送時讀取目前表冊，再取SQL UTC時間，驗證固定期程及表冊未Close，依序檢查etag及dataRevision；不存在／不符即結束而不提交任何修改。截止時刻及之後拒絕新回報。成功receipt重送仍回原結果，不重新寫入或因此繞過新命令的截止規則。
5. 追加歷史，更新目前有效回報參照與COMPLETED，遞增表冊回報revision及校期要求revision。每張表自己的rowversion改變；同校其他表的完成事實不變，其他校期不受影響。
6. 寫入相同實際actor、request追蹤、前後rowversion與同一UTC時間的AuditEvent，接著保存成功receipt及去重紀錄，最後commit。

歷史與Audit只有追加路徑，沒有本服務覆寫／刪除操作；本地db_owner仍非正式最小權限證據。SQL例外或取消在commit前使交易處置回滾；commit結果不明時不能自行假定失敗而另造requestId。有requestId可於後續重送對帳；無requestId不承諾一般命令無限安全重試。

本輪故障注入不是Repository內建的測試旗標：隔離測試暫時在AuditEvent或IdempotencyRecord建立具名INSERT trigger，使真正寫入在末段失敗，finally移除。實際方法不接受任意SQL callback或故障參數。

## 去重與保存界線

- KeyHash由JSON字串陣列的issuer、canonical subject、固定RespondReportCheck操作、完整target及requestId算SHA-256，避免分隔符碰撞。取得紀錄後仍精確比對完整欄位，不能只靠hash誤回其他範圍結果。
- payload hash涵蓋本次etag、dataRevision與原始comment；不以重送時的新時間改變payload。相同requestId但不同issuer、subject或target是不同去重範圍，不共用成功結果。
- 保存期由Repository建構時的可信設定明確傳入且必須為正；沒有24h預設。測試5分鐘是fixture，不是已核定產品保存期。
- 到期紀錄不再使舊etag通過。實作提案為於同交易移除到期紀錄後重新檢查當前前置條件；若檢查失敗，交易回滾亦保留原到期紀錄。成功的新處理才可替換同鍵紀錄。到期後完整API政策／保存期與清理排程仍未升格，本輪沒有新增背景清理工作。
- 沒有requestId時不建立去重紀錄，但為Audit生成伺服器追蹤ID，仍遵守etag及來源版本；同舊etag第二次提交失敗，不多一筆回報。

## 實際驗證及未涵蓋範圍

執行 `python3 src/verification/tools/run_sql_tests.py --results-directory /tmp/verification-sql-results`。沿用固定container與私有憑證防護；沒有正式或參考庫連線。初始校期及表冊由合成fixture建立，不代表已實作建立期程／表冊用例。

`ReportRepositoryTests` 經真實.NET Repository與SQL Server驗證：兩次追加與歷史保存、稽核及歷史的actor／前後版本／UTC欄位、SQL形似備註原文保存、相同重送、不同payload拒絕、不同主體／issuer／target隔離、同etag競爭、相同請求並行只提交一次、並行讀取校期與表冊版本一致、初次及第二次操作在Audit／去重末段失敗後全回滾重試、來源版本不符、無requestId及到期紀錄仍受etag保護、無效輸入。

fixture清理只針對本輪隨機期別與相應resource prefix，先解除目前回報FK再移除合成資料；不重置資料庫。目前完成後七張業務表應為0、SchemaMigration保持版本1／2兩筆、測試trigger為0、與版本2schema雜湊相符。恢復中斷前先對帳fixture及trigger，不盲目覆蓋未知資料。

尚未執行完整HTTP Respond、真實Identity／grant來源、期程／鎖定／解鎖與核章並行、批次逐筆結果及恢復、實際歷史資料映射、正式最小權限／保留政策與獨立複核。本輪只能支持AC06／07／14的Repository骨幹子斷言，不能將整項AC或WI-06標ACCEPTED。

WI-07-0002追加的Close／回報並行、期間缺失及截止拒絕，見[期程與Close](period-and-close.md)。本文件前述WI-06原輪證據仍限當時版本；追加測試不表示設定建立HTTP、核章鎖定或獨立驗收已完成。
